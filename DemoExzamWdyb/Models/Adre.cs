using System;
using System.Collections.Generic;

namespace DemoExzamWdyb.Models;

public partial class Adre
{
    public int Idadress { get; set; }

    public string Adress { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
