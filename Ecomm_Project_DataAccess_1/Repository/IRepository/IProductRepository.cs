using Ecomm_Project_1.Models;

namespace Ecomm_Project_DataAccess_1.Repository.IRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        Product Get(int id, string includeProperties);


        // If you need a custom Get with includes (optional)

        IEnumerable<Product> FilterProducts(string category,
                                    decimal? maxPrice,
                                    int? minRating);


        // ✅ Strongly-typed Remove
        void Remove(Product product);

        // ✅ Update existing product
        void Update(Product product);
    }
}
