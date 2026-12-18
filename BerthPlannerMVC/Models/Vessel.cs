using System;
using System.Collections.Generic;

namespace BerthPlannerMVC.Models;

public partial class Vessel
{
    public int VesselId { get; set; }

    public string Imonumber { get; set; } = null!;

    public string VesselName { get; set; } = null!;

    public double Length { get; set; }

    public double Draft { get; set; }

    public int CargoType { get; set; }

    public string AgentName { get; set; } = null!;

    public string AgentEmail { get; set; } = null!;

    public virtual ICollection<BerthRequest> BerthRequests { get; set; } = new List<BerthRequest>();
}
