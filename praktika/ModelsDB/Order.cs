using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class Order
{
    public int Id { get; set; }

    public string? Article { get; set; }

    public DateOnly? Date { get; set; }

    public DateOnly? DateCome { get; set; }

    public int? IdPv { get; set; }

    public string? Fio { get; set; }

    public int? Code { get; set; }

    public int? IdStatus { get; set; }

    public virtual Pv? IdPvNavigation { get; set; }

    public virtual Status? IdStatusNavigation { get; set; }
}
