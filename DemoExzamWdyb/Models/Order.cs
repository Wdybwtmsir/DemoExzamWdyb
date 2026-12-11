using System;
using System.Collections.Generic;

namespace DemoExzamWdyb.Models;

public partial class Order
{
    public int Id { get; set; }

    public int Number { get; set; }

    public string Articl { get; set; } = null!;

    public DateOnly Dateorder { get; set; }

    public DateOnly Datedelever { get; set; }

    public int Idadress { get; set; }

    public string Login { get; set; } = null!;

    public int Cod { get; set; }

    public string Status { get; set; } = null!;

    public int Quantity { get; set; }

    public virtual Product ArticlNavigation { get; set; } = null!;

    public virtual Adre IdadressNavigation { get; set; } = null!;

    public virtual Users LoginNavigation { get; set; } = null!;
}
