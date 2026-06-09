using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Manager
{
    public int IdManager { get; set; }

    public string? FnManaged { get; set; }

    public string? NumberManaged { get; set; }

    public DateOnly? BirthManager { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
