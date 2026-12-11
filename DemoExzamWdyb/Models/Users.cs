using System;
using System.Collections.Generic;

namespace DemoExzamWdyb.Models;

public partial class Users
{
    public string Login { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Flsnames { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
