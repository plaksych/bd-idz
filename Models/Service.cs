using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Service
{
    public int IdService { get; set; }

    public string NameService { get; set; } = null!;

    public decimal PriceService { get; set; }

    public virtual ICollection<ProvidedService> ProvidedServices { get; set; } = new List<ProvidedService>();
}
