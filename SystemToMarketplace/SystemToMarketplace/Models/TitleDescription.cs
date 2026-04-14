using System;
using System.Collections.Generic;

namespace SystemToMarketplace.Models;

public partial class TitleDescription
{
    public int DescriptionId { get; set; }

    public string TitleDescription1 { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
