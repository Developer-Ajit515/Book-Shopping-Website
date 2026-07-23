
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System.Linq;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class CoverTypeRepository : Repository<CoverType>, ICoverTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public CoverTypeRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(CoverType entity)
        {
            var objFromDb = _context.CoverTypes.FirstOrDefault(c => c.id == entity.id);
            if (objFromDb != null)
            {
                objFromDb.Name = entity.Name;
                // add more properties here if needed
            }
        }
    }
}
