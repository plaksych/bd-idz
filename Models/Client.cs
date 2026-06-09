using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Client
{
    public string FnClient { get; set; } = null!;

    public string NumberClient { get; set; } = null!;

    public int IdClient { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<ClientEquip> ClientEquips { get; set; } = new List<ClientEquip>();
}
