using DairySmartWMS.Data;
using DairySmartWMS.Services;
using DairySmartWMS.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DairySmartWMS.Controllers
{
    public class InBoundController : Controller
    {
        private readonly IInboundService _inboundService;
        private readonly ApplicationDbContext _context;

        public InBoundController(IInboundService inboundService, ApplicationDbContext context)
        {
            _inboundService = inboundService;
            _context = context; // Inject thêm DbContext
        }
        public async Task<IActionResult> Index()
        {
            var pendingPOs = await _inboundService.GetPendingPOsAsync();
            return View(pendingPOs);
        }

        // --- 1. HÀM GET: HIỂN THỊ FORM NHẬP LIỆU ---
        [HttpGet]
        public async Task<IActionResult> Receive(int id)
        {
            // Lấy thông tin Đơn hàng và Chi tiết các sản phẩm bên trong
            var po = await _context.PoHeaders
                .Include(p => p.Partner)
                .Include(p => p.PoDetails).ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(p => p.PO_ID == id);

            if (po == null || po.Status != "NEW") return NotFound("Không tìm thấy đơn hàng hoặc đã nhập rồi.");

            // Nhét dữ liệu vào "Tờ đơn" ViewModel để gửi ra View
            var model = new ReceiptSubmitModel
            {
                PO_ID = po.PO_ID,
                EmpID = 1, // Tạm thời gán cứng nhân viên ID 1 (Admin)
                Items = po.PoDetails.Select(detail => new ReceiptItemModel
                {
                    ProductID = detail.ProductID,
                    ProductName = detail.Product.ProductName,
                    ExpectedQty = detail.QtyOrdered,
                    QtyReceived = detail.QtyOrdered // Gợi ý sẵn số lượng nhận = số lượng đặt
                }).ToList()
            };

            ViewBag.SupplierName = po.Partner.Name; // Truyền tên nhà cung cấp ra ngoài
            return View(model);
        }

        // --- 2. HÀM POST: HỨNG DỮ LIỆU KHI BẤM NÚT "LƯU" ---
        [HttpPost]
        public async Task<IActionResult> Receive(ReceiptSubmitModel model)
        {
            // Gọi Service Transaction siêu xịn của bạn
            bool isSuccess = await _inboundService.CreateReceiptTransactionAsync(model);

            if (isSuccess)
            {
                TempData["Message"] = "Nhập kho thành công! Dữ liệu Lô & Tồn kho đã được cập nhật.";
                return RedirectToAction("Index"); // Quay về trang danh sách
            }

            TempData["Error"] = "Có lỗi xảy ra trong quá trình nhập kho.";
            return View(model); // Nếu lỗi thì ở lại trang cũ
        }


    }
}
