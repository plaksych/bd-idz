using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Booking
{
    public int IdBooking { get; set; }

    public int IdManager { get; set; }

    public int IdEquip { get; set; }

    public int IdClient { get; set; }

    public DateOnly? DateRequest { get; set; }

    public string? StatusBooking { get; set; }

    public DateOnly? BookingCloseDate { get; set; }

    public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();

    public virtual Client IdClientNavigation { get; set; } = null!;

    public virtual ClientEquip IdEquipNavigation { get; set; } = null!;

    public virtual Manager IdManagerNavigation { get; set; } = null!;

    public virtual ICollection<ProvidedService> ProvidedServices { get; set; } = new List<ProvidedService>();

    public virtual ICollection<UsedDetail> UsedDetails { get; set; } = new List<UsedDetail>();
}
