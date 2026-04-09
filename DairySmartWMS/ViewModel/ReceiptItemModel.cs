namespace DairySmartWMS.ViewModel
{
    public class ReceiptItemModel
    {
        public int ProductID { get; set; }
        public string BatchNo { get; set; }
        public DateTime MfgDate { get; set; } = DateTime.Now.AddMonths(-1);
        public DateTime ExpDate { get; set; } = DateTime.Now.AddMonths(5);
        public int QtyReceived { get; set; }
        public string ProductName { get; set; }
        public int ExpectedQty { get; set; }
    }
}
