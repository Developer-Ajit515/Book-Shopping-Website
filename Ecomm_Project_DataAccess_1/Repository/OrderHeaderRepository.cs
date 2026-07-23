using Ecomm_Project_1.Models;
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Repository
{
    public class OrderHeaderRepository : Repository<OrderHeader>, IOrderHeaderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderHeaderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(OrderHeader orderHeader)
        {
            _context.OrderHeaders.Update(orderHeader);
        }

        public void UpdateStatus(int id, string orderStatus, string paymentStatus = null)
        {
            var order = _context.OrderHeaders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                order.OrderStatus = orderStatus;
                if (paymentStatus != null)
                {
                    order.PaymentStatus = paymentStatus;
                }
            }
        }

        public void UpdateStripePaymentID(int id, string sessionId, string paymentIntentId)
        {
            var order = _context.OrderHeaders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                order.SessionId = sessionId;
                order.PaymentIntentId = paymentIntentId;
            }
        }

        public OrderHeader GetOrderById(int id)
        {
            return _context.OrderHeaders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.Id == id);
        }

        public async Task<OrderHeader> GetOrderByIdAsync(int id)
        {
            return await _context.OrderHeaders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        public OrderHeader GetOrderWithDetails(int id)
        {
            return _context.OrderHeaders
                .Include(o => o.ApplicationUser)     // might be null → safe
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.Id == id);
        }




        // ✅ Fixed method
        public OrderHeader Get(Expression<Func<OrderHeader, bool>> filter, string includeProperties = null)
        {
            IQueryable<OrderHeader> query = _context.OrderHeaders;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            return query.FirstOrDefault(filter); // ✅ pass the filter here
        }

    }
}
