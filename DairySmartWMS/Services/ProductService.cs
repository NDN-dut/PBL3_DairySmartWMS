using DairySmartWMS.Data;
using DairySmartWMS.Models;
using Microsoft.EntityFrameworkCore;

namespace DairySmartWMS.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.OrderBy(p => p.ProductID).ToListAsync();
        }
    }
}