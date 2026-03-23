using DairySmartWMS.Models;

namespace DairySmartWMS.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
    }
}