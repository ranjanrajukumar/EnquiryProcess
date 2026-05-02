using EnquiryProcess.Models.Entities;

namespace EnquiryProcess.Services.Interfaces
{
    public interface IUserService
    {
        User Login(string username, string password);
    }
}