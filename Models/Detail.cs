using System;
using System.Collections.Generic;

namespace DatabaseIDZ.Models;

public partial class Detail
{
    public int IdDetail { get; set; }

    public int? AmountDetail { get; set; }

    public string? NameDetail { get; set; }

    public decimal? PriceDetail { get; set; }

    public virtual ICollection<UsedDetail> UsedDetails { get; set; } = new List<UsedDetail>();
}
