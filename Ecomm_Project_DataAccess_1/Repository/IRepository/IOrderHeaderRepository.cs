using Ecomm_Project_1.Models;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Repository.IRepository
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader>
    {
        void Update(OrderHeader orderHeader);
        void UpdateStripePaymentID(int id, string sessionId, string paymentIntentId);
        void UpdateStatus(int id, string orderStatus, string? paymentStatus = null);

        // ✅ FIXED: Strongly-typed filter expression
        OrderHeader Get(Expression<Func<OrderHeader, bool>> filter, string includeProperties = null);

        // (Optional async overload)
        Task<OrderHeader> GetOrderByIdAsync(int id);
        OrderHeader GetOrderWithDetails(int id);
    }
}
