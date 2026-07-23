using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // ✅ Remove product by entity
        public new void Remove(Product product)
        {
            if (product != null)
            {
                _context.Products.Remove(product);
            }
        }

        // ✅ Remove product by ID
        public void Remove(int id)
        {
            var productFromDb = _context.Products.FirstOrDefault(p => p.Id == id);
            if (productFromDb != null)
            {
                Remove(productFromDb);
            }
        }

        // ✅ Update product
        public void Update(Product product)
        {
            var productFromDb = _context.Products.FirstOrDefault(p => p.Id == product.Id);
            if (productFromDb != null)
            {
                productFromDb.Title = product.Title;
                productFromDb.Description = product.Description;
                productFromDb.Author = product.Author;
                productFromDb.ISBN = product.ISBN;
                productFromDb.ListPrice = product.ListPrice;
                productFromDb.Price = product.Price;
                productFromDb.Price50 = product.Price50;
                productFromDb.Price100 = product.Price100;
                productFromDb.CategoryId = product.CategoryId;
                productFromDb.CoverTypeId = product.CoverTypeId;

                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    productFromDb.ImageUrl = product.ImageUrl;
                }
            }
        }

        // ✅ Get product by ID with optional includes
        public Product GetProduct(int id, string includeProperties = null)
        {
            IQueryable<Product> query = _context.Products;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            return query.FirstOrDefault(p => p.Id == id);
        }

        // ✅ Type-safe GetFirstOrDefault
        public Product GetFirstOrDefault(System.Linq.Expressions.Expression<Func<Product, bool>> filter, string includeProperties = null)
        {
            IQueryable<Product> query = _context.Products;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            return query.FirstOrDefault();
        }

        public IEnumerable<Product> FilterProducts(string category, decimal? maxPrice, int? minRating)
        {
            var categoryParam =
        new SqlParameter("@Category",
        (object?)category ?? DBNull.Value);

            var priceParam =
                new SqlParameter("@MaxPrice",
                (object?)maxPrice ?? DBNull.Value);

            var ratingParam =
                new SqlParameter("@MinRating",
                (object?)minRating ?? DBNull.Value);

            return _context.Products
                .FromSqlRaw(
                    "EXEC SP_FilterProducts @Category, @MaxPrice, @MinRating",
                    categoryParam,
                    priceParam,
                    ratingParam
                )
                .Include(p => p.Category)
                .Include(p => p.CoverType)
                .ToList();
        }
    }
}
