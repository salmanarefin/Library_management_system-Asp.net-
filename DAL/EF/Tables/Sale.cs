using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Sale
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime SaleDate { get; set; }
}
