using DairySmartWMS.Models;

namespace DairySmartWMS.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            
            // Kiểm tra xem Database đã có Sản phẩm nào chưa
            if (context.Products.Any())
            {
                return;   // Nếu có rồi thì dừng lại, không tạo thêm để tránh trùng lặp
            }

            // 1. Tạo 1 Nhà cung cấp mẫu
            var supplier = new Partner { Name = "Vinamilk Corp", Type = "SUPPLIER", Phone = "19001234", Address = "KCN Sóng Thần" };
            context.Partners.Add(supplier);
            context.SaveChanges(); // Lưu để lấy ID

            // 2. Tạo danh sách 20 Sản phẩm (Đủ các loại nhiệt độ)
            var products = new List<Product>();
            for (int i = 1; i <= 20; i++)
            {
                string storage = i % 3 == 0 ? "FROZEN" : (i % 2 == 0 ? "CHILLED" : "AMBIENT");
                string unit = i % 2 == 0 ? "Thùng" : "Lốc";
                string name = storage == "FROZEN" ? $"Kem hộp {i} lít" : (storage == "CHILLED" ? $"Sữa chua vị {i}" : $"Sữa tiệt trùng loại {i}");

                products.Add(new Product
                {
                    SKU = $"VN-MILK-{i:D4}",
                    ProductName = name,
                    Unit = unit,
                    StorageReq = storage,
                    MinStock = 50
                });
            }
            context.Products.AddRange(products);
            context.SaveChanges();

            // 3. Vòng lặp đẻ ra 1.000 Lô hàng (Batch) và Tồn kho (Stock)
            var random = new Random();
            var batches = new List<Batch>();
            var stocks = new List<Stock>();

            foreach (var product in context.Products.ToList())
            {
                // Mỗi sản phẩm tạo 50 lô hàng khác nhau (20 x 50 = 1000 lô)
                for (int j = 1; j <= 50; j++)
                {
                    // Random Hạn sử dụng: Có lô đã hết hạn (quá khứ), có lô sắp hết, có lô còn dài
                    int randomDays = random.Next(-30, 180);
                    var expDate = DateTime.Now.AddDays(randomDays);

                    var batch = new Batch
                    {
                        ProductID = product.ProductID,
                        BatchNo = $"LOT-{product.ProductID}-{j:D3}",
                        MfgDate = expDate.AddMonths(-6),
                        ExpDate = expDate,
                        SupplierID = supplier.PartnerID
                    };
                    batches.Add(batch);
                }
            }
            context.Batches.AddRange(batches);
            context.SaveChanges(); // Lưu Batch để lấy BatchID

            // 4. Phân bổ tồn kho vào đúng Vị trí theo điều kiện bảo quản
            foreach (var batch in context.Batches.ToList())
            {
                // Tìm lại sản phẩm của lô này để biết nó cần nhiệt độ gì
                var prod = context.Products.Find(batch.ProductID);

                // Quy tắc Map ID vị trí (Đã tạo sẵn ở bước Migration trước)
                int locId = prod.StorageReq == "AMBIENT" ? 1 : (prod.StorageReq == "CHILLED" ? 2 : 3);

                stocks.Add(new Stock
                {
                    BatchID = batch.BatchID,
                    LocID = locId,
                    QtyOnHand = random.Next(10, 500), // Random từ 10 đến 500 hộp/thùng
                    QtyAllocated = 0
                });
            }
            context.Stocks.AddRange(stocks);
            context.SaveChanges();

            // 5. Tạo đơn mua hàng mẫu (Purchase Orders)
            if (!context.PoHeaders.Any())
            {

                var sup = context.Partners.FirstOrDefault(p => p.Type == "SUPPLIER");
                var product1 = context.Products.FirstOrDefault(p => p.SKU == "VN-MILK-0001");
                var product2 = context.Products.FirstOrDefault(p => p.SKU == "VN-MILK-0002");

                var poHeader = new PoHeader
                {
                    PartnerID = sup.PartnerID,
                    OrderDate = DateTime.Now.AddDays(-2),
                    Status = "NEW" // Trạng thái 'NEW' để nhân viên kho có thể chọn nhập
                };
                context.PoHeaders.Add(poHeader);
                context.SaveChanges();

                context.PoDetails.AddRange(
                    new PoDetail { PO_ID = poHeader.PO_ID, ProductID = product1.ProductID, QtyOrdered = 100 },
                    new PoDetail { PO_ID = poHeader.PO_ID, ProductID = product2.ProductID, QtyOrdered = 200 }
                );

                // Tạo thêm một PO khác cho phong phú
                var poHeader2 = new PoHeader
                {
                    PartnerID = sup.PartnerID,
                    OrderDate = DateTime.Now.AddDays(-1),
                    Status = "NEW"
                };
                context.PoHeaders.Add(poHeader2);
                context.SaveChanges();

                context.PoDetails.Add(new PoDetail { PO_ID = poHeader2.PO_ID, ProductID = product1.ProductID, QtyOrdered = 500 });

                context.SaveChanges();
            }
        }
    }
}