
using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class OrderDetailsRepository : Repository<OrderDetail>, IOrderDetailsRepository
    {
        private readonly ApplicationDbContext _context;
        public
       OrderDetailsRepository(ApplicationDbContext context) :
       base(context)
        {
            _context = context;
        }
        public void Update(OrderDetail orderDetails)
        {
            _context.OrderDetails.Update(orderDetails);
        }
    }
}