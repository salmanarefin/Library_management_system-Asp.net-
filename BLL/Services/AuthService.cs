using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;

namespace BLL.Services
{
    public class AuthService
    {
        public static User Authenticate(string username, string password)
        {
            var repo = new UserRepo();
            return repo.Authenticate(username, password);
        }

        public static bool IsEmailExist(string email)
        {
            var repo = new UserRepo();
            return repo.IsEmailExist(email);
        }

        public static bool Register(RegisterDTO dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Role = "Student"
            };

            var repo = new UserRepo();
            return repo.Register(user);
        }
    }
}