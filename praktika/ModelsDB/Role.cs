using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class Role
{
    public int Id { get; set; }

    public string? Role1 { get; set; }

    public virtual ICollection<DataUser> DataUsers { get; set; } = new List<DataUser>();
}
