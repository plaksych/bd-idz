using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class ClientEquip
{
    public int IdEquip { get; set; }

    public int IdClient { get; set; }

    public string NameEquip { get; set; } = null!;

    public string SnEquip { get; set; } = null!;

    public string DescriptionEquip { get; set; } = null!;

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual Client IdClientNavigation { get; set; } = null!;
}
