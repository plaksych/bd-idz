using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Bill
{
    public int IdBill { get; set; }

    public int IdBooking { get; set; }

    public decimal PayBill { get; set; }

    public DateOnly DateBill { get; set; }

    public virtual Booking IdBookingNavigation { get; set; } = null!;
}
