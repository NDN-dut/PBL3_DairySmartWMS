using DairySmartWMS.Models;
using DairySmartWMS.ViewModel;

namespace DairySmartWMS.Services
{
    public interface IInboundService
    {
        Task<PoHeader?> GetPoDetailsForReceiptAsync(int poId);
        Task<bool> CreateReceiptTransactionAsync(ReceiptSubmitModel model);
        Task<IEnumerable<PoHeader>> GetPendingPOsAsync();
    }
}
