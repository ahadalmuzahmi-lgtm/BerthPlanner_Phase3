using System;
using System.Collections.Generic;

namespace BerthPlannerMVC.Models;

public partial class BerthRequest
{
    public int RequestId { get; set; }

    public int VesselId { get; set; }

    public int BerthId { get; set; }

    public DateTime ArrivalTime { get; set; }

    public DateTime DepartureTime { get; set; }

    public DateTime RequestDate { get; set; }

    public int Status { get; set; }

    public string? SupervisorNote { get; set; }

    public virtual Berth Berth { get; set; } = null!;

    public virtual Vessel Vessel { get; set; } = null!;
}
