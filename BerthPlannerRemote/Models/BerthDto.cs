namespace BerthPlannerRemote.Models;

public class BerthDto
{
    public int BerthId { get; set; }
    public string BerthName { get; set; } = "";
    public double MaxLength { get; set; }
    public double MaxDepth { get; set; }
    public int Status { get; set; }
}
