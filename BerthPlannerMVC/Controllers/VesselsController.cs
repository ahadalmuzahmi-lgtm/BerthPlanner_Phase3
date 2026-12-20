using BerthPlannerMVC.Models;
using BerthPlannerMVC.Services;
using BerthPlannerMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BerthPlannerMVC.Controllers;

[Route("api/[controller]")]                                      //the link will be api/vessels
[ApiController]
public class VesselsController : ControllerBase                  //no views here only data
{
    private BerthPlannerService serviceObj;                      //to use the database methods

    public VesselsController(BerthPlannerService service) {
        serviceObj = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vessel>>> GetVessels(string? search)     //search can be empty
    {
        List<Vessel> vessels = await serviceObj.SearchVesselsAsync(search);
        return Ok(vessels) ;                                       //send the list as json
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Vessel>> GetVessel(int id)
    {
        Vessel? v = await serviceObj.GetVesselByIdAsync(id);
        if(v ==null)                                                  //theres no vessel with this id
        {
            return NotFound();
        }
        return v;
    }

    [HttpPost]
    public async Task<ActionResult<Vessel>> PostVessel([FromBody] VesselViewModel value)    //add new vessel
    {
        Vessel v =new Vessel();                                    //fill it from the body
        v.Imonumber = value.Imonumber.Trim();
        v.VesselName =value.VesselName.Trim();
        v.Length = value.Length;
        v.Draft= value.Draft;
        v.CargoType = value.CargoType ;
        v.AgentName = value.AgentName.Trim();
        v.AgentEmail = value.AgentEmail.Trim();

        bool added = await serviceObj.AddVesselAsync(v);         //false if the imo is already used
        if (added ==false){
            return Conflict("this IMO number already exists!");
        }
        return CreatedAtAction(nameof(GetVessel), new { id = v.VesselId }, v);       // return the new vessel with its id
    }

    [HttpPut("{id}")]                                  //update vessel
    public async Task<IActionResult> PutVessel(int id, [FromBody] VesselViewModel value)
    {
        if(id != value.VesselId)                                 //id in the url and the body has to be same
        {
            return BadRequest("the id is not the same!");
        }
        if (await serviceObj.GetVesselByIdAsync(id) == null )
        {
            return NotFound();
        }

        Vessel v = new Vessel() ;                                // put the new info in it
        v.VesselId = id;
        v.Imonumber = value.Imonumber.Trim();
        v.VesselName = value.VesselName.Trim();
        v.Length =value.Length;
        v.Draft = value.Draft;
        v.CargoType = value.CargoType;
        v.AgentName = value.AgentName.Trim() ;
        v.AgentEmail = value.AgentEmail.Trim();

        bool updated = await serviceObj.UpdateVesselAsync(v);      // save the changes
        if(updated == false)                                     //other vessel have the same imo
        {
            return Conflict("another vessel use this IMO number!");
        }
        return NoContent();                                      //updated, nothing to return
    }

    [HttpDelete("{id}")]     //delete vessel
    public async Task<IActionResult> DeleteVessel(int id)
    {
        if (await serviceObj.GetVesselByIdAsync(id) ==null)
        {
            return NotFound(); }

        bool deleted = await serviceObj.DeleteVesselAsync(id);   //wont delete if it has requests
        if(deleted ==false)
        {
            return Conflict("cannot delete, the vessel has berth requests!");
        }
        return NoContent() ;
    }
}
