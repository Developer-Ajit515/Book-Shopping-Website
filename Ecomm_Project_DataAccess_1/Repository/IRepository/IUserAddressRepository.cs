using Ecomm_Project_1.Models;

namespace Ecomm_Project_DataAccess_1.Repository.IRepository
{
    public interface IUserAddressRepository : IRepository<UserAddress>
    {
        IEnumerable<UserAddress> GetAllByUser(string userId);
    }
}
