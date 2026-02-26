using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class DataUser
{
    public int Id { get; set; }

    public int? IdRole { get; set; }

    public string? Fio { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public virtual Role? IdRoleNavigation { get; set; }
}
