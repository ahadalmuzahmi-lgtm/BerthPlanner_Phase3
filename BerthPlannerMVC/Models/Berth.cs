using System;
using System.Collections.Generic;

namespace BerthPlannerMVC.Models;

public partial class Berth
{
    public int BerthId { get; set; }

    public string BerthName { get; set; } = null!;

    public double MaxLength { get; set; }

    public double MaxDepth { get; set; }

    public int Status { get; set; }

    public virtual ICollection<BerthRequest> BerthRequests { get; set; } = new List<BerthRequest>();
}
