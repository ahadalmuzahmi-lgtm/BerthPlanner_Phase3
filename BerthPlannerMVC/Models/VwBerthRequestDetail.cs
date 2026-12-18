using System;
using System.Collections.Generic;

namespace BerthPlannerMVC.Models;

public partial class VwBerthRequestDetail
{
    public int RequestId { get; set; }

    public int VesselId { get; set; }

    public string VesselName { get; set; } = null!;

    public string Imonumber { get; set; } = null!;

    public int CargoType { get; set; }

    public string AgentName { get; set; } = null!;

    public int BerthId { get; set; }

    public string BerthName { get; set; } = null!;

    public DateTime ArrivalTime { get; set; }

    public DateTime DepartureTime { get; set; }

    public DateTime RequestDate { get; set; }

    public int Status { get; set; }

    public string? RequestStatus { get; set; }

    public decimal? DurationHours { get; set; }

    public string? SupervisorNote { get; set; }
}
