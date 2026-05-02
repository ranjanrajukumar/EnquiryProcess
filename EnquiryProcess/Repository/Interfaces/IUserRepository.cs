using EnquiryProcess.Models.Entities;

namespace EnquiryProcess.Repository.Interfaces
{
    public interface IUserRepository
    {
        User GetUser(string username, string password);
    }
}