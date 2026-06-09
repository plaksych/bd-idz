using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class UsedDetail
{
    public int IdUsedDetail { get; set; }

    public int? IdDetail { get; set; }

    public int? IdBooking { get; set; }

    public int AmountUsedDetail { get; set; }

    public virtual Booking? IdBookingNavigation { get; set; }

    public virtual Detail? IdDetailNavigation { get; set; }
}
