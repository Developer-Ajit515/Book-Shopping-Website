// IRefundOtpRepository.cs
using Ecomm_Project_DataAccess_1.Models;
using Ecomm_Project_DataAccess_1.Repository.IRepository;
using System;

public interface IRefundOtpRepository : IRepository<RefundOtp>
{
    RefundOtp GetByPhone(string phone);
    void RemoveByOrder(int orderId);
}
