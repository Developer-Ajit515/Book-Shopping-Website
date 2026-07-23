namespace Ecomm_MainProject_1.Areas.Admin.Controllers
{
    public interface ISmsService
    {
        void Send(string phoneNumber, string smsMessage);
    }
}