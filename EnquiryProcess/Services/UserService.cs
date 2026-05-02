using EnquiryProcess.Models.Entities;
using EnquiryProcess.Repository.Interfaces;
using EnquiryProcess.Services.Interfaces;

namespace EnquiryProcess.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public User Login(string username, string password)
        {
            return _repo.GetUser(username, password);
        }
    }
}