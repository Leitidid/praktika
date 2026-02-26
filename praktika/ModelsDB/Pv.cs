using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class Pv
{
    public int Id { get; set; }

    public string? Adress { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
