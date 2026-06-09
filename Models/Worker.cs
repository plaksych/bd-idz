using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Worker
{
    public int IdWorker { get; set; }

    public string FnWorker { get; set; } = null!;

    public string NumberWorker { get; set; } = null!;

    public DateOnly BirthWorker { get; set; }

    public virtual ICollection<ProvidedService> ProvidedServices { get; set; } = new List<ProvidedService>();
}
