// RefundOtpRepository.cs
using Ecomm_Project_DataAccess_1.Data;
using Ecomm_Project_DataAccess_1.Models;
using Ecomm_Project_DataAccess_1.Repository;
using Microsoft.EntityFrameworkCore;
using System.Linq;

public class RefundOtpRepository : Repository<RefundOtp>, IRefundOtpRepository
{
    private readonly ApplicationDbContext _db;
    public RefundOtpRepository(ApplicationDbContext db) : base(db)
    {
        _db = db;
    }

    public RefundOtp GetByPhone(string phone)
    {
        return _db.RefundOtps
            .Where(r => r.PhoneNumber == phone && !r.Used)
            .OrderByDescending(r => r.Expiry)
            .FirstOrDefault();
    }

    public void RemoveByOrder(int orderId)
    {
        var items = _db.RefundOtps.Where(r => r.OrderId == orderId).ToList();
        if (items.Any())
        {
            _db.RefundOtps.RemoveRange(items);
        }
    }
}
