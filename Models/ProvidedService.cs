using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class ProvidedService
{
    public int AmountServiceProvided { get; set; }

    public int IdProvidedService { get; set; }

    public int IdWorker { get; set; }

    public int IdService { get; set; }

    public int? IdBooking { get; set; }

    public virtual Booking? IdBookingNavigation { get; set; }

    public virtual Service IdServiceNavigation { get; set; } = null!;

    public virtual Worker IdWorkerNavigation { get; set; } = null!;
}
