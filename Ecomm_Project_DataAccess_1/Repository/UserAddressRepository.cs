
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository;
using Ecomm_Project_DataAccess_1.Repository.IRepository;

public class UserAddressRepository : Repository<UserAddress>, IUserAddressRepository
{
    private readonly ApplicationDbContext _context;
    public UserAddressRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public IEnumerable<UserAddress> GetAllByUser(string userId)
    {
        throw new NotImplementedException();
    }

}
