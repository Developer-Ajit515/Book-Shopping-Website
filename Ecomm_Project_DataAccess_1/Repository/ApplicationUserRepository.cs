
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System.Linq.Expressions;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationUserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public ApplicationUser GetUserById(string userId)
        {
            return _context.ApplicationUsers.FirstOrDefault(u => u.Id == userId);
        }

        public void Update(ApplicationUser user)
        {
            var userFromDb = _context.ApplicationUsers.FirstOrDefault(u => u.Id == user.Id);
            if (userFromDb != null)
            {
                userFromDb.Name = user.Name;
                userFromDb.PhoneNumber = user.PhoneNumber;
                // Add other properties as needed

                _context.SaveChanges();
            }
        }

        // Add any other custom methods if needed
    }
}
