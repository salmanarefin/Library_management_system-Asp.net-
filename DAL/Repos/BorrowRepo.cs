using DAL.EF;
using DAL.EF.Tables;

namespace DAL.Repos
{
    public class BorrowRepo
    {
        private readonly LibraryDbContext db;

        public BorrowRepo()
        {
            db = new LibraryDbContext();
        }

        public bool Create(BorrowRecord obj)
        {
            var book = db.Books.FirstOrDefault(x => x.Id == obj.BookId);

            if (book == null || book.AvailableQuantity <= 0)
            {
                return false;
            }

            book.AvailableQuantity = book.AvailableQuantity - 1;

            db.BorrowRecords.Add(obj);

            return db.SaveChanges() > 0;
        }

        public List<BorrowRecord> Get()
        {
            return db.BorrowRecords.ToList();
        }

        public BorrowRecord Get(int id)
        {
            return db.BorrowRecords.FirstOrDefault(x => x.Id == id);
        }

        public bool ReturnBook(int id)
        {
            var record = Get(id);

            if (record == null)
            {
                return false;
            }

            record.ReturnDate = DateTime.Now;
            record.Status = "Returned";

            var book = db.Books.FirstOrDefault(x => x.Id == record.BookId);

            if (book != null)
            {
                book.AvailableQuantity = book.AvailableQuantity + 1;
            }

            return db.SaveChanges() > 0;
        }
    }
}