using System;
using System.Collections.Generic;

namespace praktika.ModelsDB;

public partial class Product
{
    public int Id { get; set; }

    public string? Article { get; set; }

    public int? IdName { get; set; }

    public int? Price { get; set; }

    public int? MaxDiscount { get; set; }

    public int? IdManufacturer { get; set; }

    public int? IdProvider { get; set; }

    public int? IdType { get; set; }

    public int? Discount { get; set; }

    public int? Count { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Manufacturer? IdManufacturerNavigation { get; set; }

    public virtual Name? IdNameNavigation { get; set; }

    public virtual Provider? IdProviderNavigation { get; set; }

    public virtual Type? IdTypeNavigation { get; set; }
}
