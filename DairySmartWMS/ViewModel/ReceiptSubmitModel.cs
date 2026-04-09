namespace DairySmartWMS.ViewModel
{
    public class ReceiptSubmitModel
    {
        public int PO_ID { get; set; }
        public int EmpID { get; set; }

        public List<ReceiptItemModel> Items { get; set; } = new List<ReceiptItemModel>();
        
    }
}








