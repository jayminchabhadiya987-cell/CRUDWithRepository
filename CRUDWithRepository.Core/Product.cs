using System;
using System.Collections.Generic;

namespace CRUDWithRepository.Core.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? ProductName { get; set; }

    public decimal? Price { get; set; }

    public int? Qty { get; set; }

    public int? DepartmentId { get; set; }
   // public string? DepartmentName { get; set; } = string.Empty;
}
