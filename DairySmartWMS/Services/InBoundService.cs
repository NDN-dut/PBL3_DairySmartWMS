using DairySmartWMS.Data;
using DairySmartWMS.Models;
using DairySmartWMS.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace DairySmartWMS.Services
{
    public class InBoundService : IInboundService
    {
        private readonly ApplicationDbContext _context;

        public InBoundService(ApplicationDbContext context)
        {
            _context = context;
        }
        // dấu ? dùng để phòng trường hợp ko có kết quả trả về
        public async Task<PoHeader?> GetPoDetailsForReceiptAsync(int poId)
        {
            return await _context.PoHeaders
                .Include(p => p.Partner)
                .Include(p => p.PoDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(p => p.PO_ID == poId);

        }

        // kiểm tra các thông tin trả về stock
        public async Task<bool> CreateReceiptTransactionAsync(ReceiptSubmitModel model)
        {
            // Kích hoạt "Quy tắc thép": Tạo một Transaction an toàn
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // ==========================================
                // TRẠM 1: CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG (PO)
                // ==========================================
                var po = await _context.PoHeaders.FindAsync(model.PO_ID);
                if (po == null) return false;

                po.Status = "RECEIVED"; // Xe tải đã giao xong, đổi thành "Đã nhận"

                // ==========================================
                // TRẠM 2: LẬP PHIẾU NHẬP KHO (RECEIPT)
                // ==========================================
                var receipt = new Receipt
                {
                    PO_ID = model.PO_ID,
                    EmpID = model.EmpID,
                    ReceiptDate = DateTime.Now,
                    QC_Result = "PASS"
                };
                _context.Receipts.Add(receipt);
                await _context.SaveChangesAsync(); // Lưu nháp để Database cấp phát số ReceiptID

                // ==========================================
                // XỬ LÝ TỪNG LOẠI SỮA (Vòng lặp)
                // ==========================================
                foreach (var item in model.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductID);

                    // ------------------------------------------
                    // TRẠM 3: GHI NHẬN LÔ VÀ HẠN DÙNG (BATCH)
                    // ------------------------------------------
                    var batch = new Batch
                    {
                        ProductID = item.ProductID,
                        BatchNo = item.BatchNo,
                        MfgDate = item.MfgDate,
                        ExpDate = item.ExpDate, // Cột "sinh tử" để chạy thuật toán FEFO sau này
                        SupplierID = po.PartnerID
                    };
                    _context.Batches.Add(batch);
                    await _context.SaveChangesAsync(); // Lưu nháp để lấy số BatchID

                    // ------------------------------------------
                    // TRẠM 4: CHỈ ĐỊNH VỊ TRÍ & CỘNG TỒN KHO (STOCK)
                    // ------------------------------------------
                    // Logic "Thông minh": Tự động xếp chỗ dựa vào nhiệt độ bảo quản
                    int locId = 1; // Mặc định: Kệ thường (AMBIENT)
                    if (product.StorageReq == "CHILLED") locId = 2; // Kệ mát (2-8°C)
                    else if (product.StorageReq == "FROZEN") locId = 3; // Kệ đông (-18°C)

                    var stock = new Stock
                    {
                        LocID = locId,
                        BatchID = batch.BatchID,
                        QtyOnHand = item.QtyReceived, // Cộng dồn số lượng thực tế nhân viên đếm được
                        QtyAllocated = 0
                    };
                    _context.Stocks.Add(stock);
                }

                // ==========================================
                // CHỐT SỔ (COMMIT TRANSACTION)
                // ==========================================
                await _context.SaveChangesAsync(); // Đẩy toàn bộ thay đổi vào Database
                await transaction.CommitAsync();   // Ký xác nhận thành công tất cả

                return true;
            }
            catch (Exception ex)
            {
                // Rớt mạng, cúp điện, hoặc lỗi dữ liệu? 
                // Lập tức vứt bỏ mọi thứ vừa làm ở trên, trả kho về nguyên vẹn!
                await transaction.RollbackAsync();
                return false;
            }
        }


        public async Task<IEnumerable<PoHeader>> GetPendingPOsAsync()
        {
            return await _context.PoHeaders
                .Include(po => po.Partner)
                .Where(po => po.Status == "NEW")
                .ToListAsync();
        }
    }
}
