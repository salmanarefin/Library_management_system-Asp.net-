using DAL.EF;
using DAL.EF.Tables;

namespace DAL.Repos
{
    public class SaleRepo
    {
        private readonly LibraryDbContext db;

        public SaleRepo()
        {
            db = new LibraryDbContext();
        }

        public bool Buy(int userId, int bookId)
        {
            var book = db.Books.FirstOrDefault(x => x.Id == bookId);

            if (book == null || book.AvailableQuantity <= 0)
            {
                return false;
            }

            book.AvailableQuantity--;

            var sale = new Sale
            {
                UserId = userId,
                BookId = bookId,
                Quantity = 1,
                TotalPrice = book.Price,
                SaleDate = DateTime.Now
            };

            db.Sales.Add(sale);

            return db.SaveChanges() > 0;
        }
        public List<Sale> Get()
        {
            return db.Sales.ToList();
        }
        public object HighestSelling()
        {
            var data = db.Sales
                .GroupBy(x => x.BookId)
                .Select(g => new
                {
                    BookId = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .ToList();

            return data;
        }
    }
}