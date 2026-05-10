using DAL.EF;
using DAL.EF.Tables;

namespace DAL.Repos
{
    public class UserRepo
    {
        private readonly LibraryDbContext db;

        public UserRepo()
        {
            db = new LibraryDbContext();
        }

        public User Authenticate(string username, string password)
        {
            return db.Users.FirstOrDefault(u => u.Email == username && u.Password == password);
        }

        public bool IsEmailExist(string email)
        {
            return db.Users.Any(u => u.Email == email);
        }

        public bool Register(User user)
        {
            db.Users.Add(user);
            return db.SaveChanges() > 0;
        }
    }
}