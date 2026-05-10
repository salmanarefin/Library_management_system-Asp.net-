using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string Isbn { get; set; } = null!;

    public int CategoryId { get; set; }

    public int Quantity { get; set; }

    public int AvailableQuantity { get; set; }
    public decimal Price { get; set; }

    public virtual ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
