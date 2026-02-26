using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class Name
{
    public int Id { get; set; }

    public string? Name1 { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
