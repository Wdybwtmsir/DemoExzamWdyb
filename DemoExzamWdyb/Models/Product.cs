using System;
using System.Collections.Generic;

namespace DemoExzamWdyb.Models;

public partial class Product
{
    public string Articl { get; set; } = null!;

    public string Productname { get; set; } = null!;

    public string Edinicaizm { get; set; } = null!;

    public double Price { get; set; }

    public string Fabric { get; set; } = null!;

    public string Category { get; set; } = null!;

    public int? Sale { get; set; }

    public int? Quantity { get; set; }

    public string Decription { get; set; } = null!;

    public string? Img { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
