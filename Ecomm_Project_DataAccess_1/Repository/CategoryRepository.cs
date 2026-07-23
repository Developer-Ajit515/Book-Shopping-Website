
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System.Linq;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(Category category)
        {
            var categoryFromDb = _context.Categories.FirstOrDefault(c => c.Id == category.Id);
            if (categoryFromDb != null)
            {
                categoryFromDb.Name = category.Name;
                
                categoryFromDb.UpdatedAt = DateTime.Now; // Optional: if you have this property

                // If you are using tracking, this is sufficient. SaveChanges should be called by UnitOfWork or DbContext.
            }
        }
    }
}
