using DAL.EF;
using DAL.EF.Tables;

namespace DAL.Repos
{
    public class BookRepo : IRepo<Book, int>
    {
        private readonly LibraryDbContext db;

        public BookRepo()
        {
            db = new LibraryDbContext();
        }

        public bool Create(Book obj)
        {
            db.Books.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var borrowed = db.BorrowRecords.Any(x => x.BookId == id);

            if (borrowed)
            {
                return false;
            }

            var exbook = Get(id);

            if (exbook == null)
            {
                return false;
            }

            db.Books.Remove(exbook);

            return db.SaveChanges() > 0;
        }

        public List<Book> Get()
        {
            return db.Books.ToList();
        }

        public Book Get(int id)
        {
            return db.Books.FirstOrDefault(x => x.Id == id);
        }

        public bool Update(Book obj)
        {
            var exbook = Get(obj.Id);

            if (exbook == null)
            {
                return false;
            }
            exbook.Price = obj.Price;

            exbook.Title = obj.Title;
            exbook.Author = obj.Author;
            exbook.Isbn = obj.Isbn;
            exbook.CategoryId = obj.CategoryId;
            exbook.Quantity = obj.Quantity;
            exbook.AvailableQuantity = obj.AvailableQuantity;

            return db.SaveChanges() > 0;
        }
    }
}