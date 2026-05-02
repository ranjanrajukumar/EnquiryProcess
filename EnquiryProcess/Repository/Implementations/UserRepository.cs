using System.Linq;
using EnquiryProcess.Data;
using EnquiryProcess.Models.Entities;
using EnquiryProcess.Repository.Interfaces;

namespace EnquiryProcess.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public User GetUser(string username, string password)
        {
            return _context.Users.FirstOrDefault(x =>
                x.UserName == username &&
                x.Password == password);
        }
    }
}