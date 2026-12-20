using BerthPlannerMVC.Models;
using BerthPlannerMVC.Services;
using BerthPlannerMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BerthPlannerMVC.Controllers;

[Route("api/[controller]")]                                  //the link will be api/berthrequests
[ApiController]
public class BerthRequestsController : ControllerBase
{
    private BerthPlannerService serviceObj;                  // same service that mvc use

    public BerthRequestsController(BerthPlannerService service) {
        serviceObj = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VwBerthRequestDetail>>> GetBerthRequests(string? search)
    {
        List<VwBerthRequestDetail> all = await serviceObj.GetRequestDetailsAsync();      //get all requests first

        if (string.IsNullOrEmpty(search))                    //user didnt search
        {
            return Ok(all);
        }

        List<VwBerthRequestDetail> result =new List<VwBerthRequestDetail>();
        foreach (VwBerthRequestDetail r in all)              //check them one by one
        {
            if(r.VesselName.ToLower().Contains(search.ToLower()) || r.BerthName.ToLower().Contains(search.ToLower()) || r.Imonumber.Contains(search) )
            {
                result.Add(r);                               // its a match
            }
        }
        return Ok(result);   // only the matched ones
    }

    [HttpGet("berths")]
    public async Task<ActionResult<IEnumerable<Berth>>> GetBerths()      //list of berths for the user to choose
    {
        List<Berth> berths = await serviceObj.SearchBerthsAsync(null);
        return Ok(berths) ;    //all berths
    }

    [HttpGet("{id}")]    //only one request
    public async Task<ActionResult<VwBerthRequestDetail>> GetBerthRequest(int id)
    {
        List<VwBerthRequestDetail> all = await serviceObj.GetRequestDetailsAsync();
        VwBerthRequestDetail? r = all.Where(x => x.RequestId == id).SingleOrDefault();
        if(r ==null)                                         //no request with this id
        {
            return NotFound();
        }
        return r;
    }

    [HttpPost]
    public async Task<ActionResult<VwBerthRequestDetail>> PostBerthRequest([FromBody] RequestViewModel value)
    {
        BerthRequest r = new BerthRequest();        //the new request
        r.VesselId = value.VesselId;
        r.BerthId =value.BerthId;
        r.ArrivalTime = value.ArrivalTime;
        r.DepartureTime= value.DepartureTime;

        string? error = await serviceObj.AddRequestAsync(r);     //it checks the time and the size too
        if (error != null )                                  //null means its added
        {
            return BadRequest(error);
        }

        List<VwBerthRequestDetail> all = await serviceObj.GetRequestDetailsAsync();
        VwBerthRequestDetail added = all.Where(x => x.VesselId == value.VesselId && x.BerthId == value.BerthId)
            .OrderByDescending(x => x.RequestId).First();    //biggest id is the one we just add
        return CreatedAtAction(nameof(GetBerthRequest), new { id = added.RequestId }, added);
    }

    [HttpPut("{id}")]         //update request
    public async Task<IActionResult> PutBerthRequest(int id, [FromBody] RequestViewModel value)
    {
        if(id != value.RequestId){                           //has to be the same id
            return BadRequest("the id is not the same!");
        }
        if (await serviceObj.GetRequestByIdAsync(id) ==null)
        {
            return NotFound();
        }

        BerthRequest r =new BerthRequest() ;
        r.RequestId = id;
        r.VesselId = value.VesselId;
        r.BerthId = value.BerthId;
        r.ArrivalTime =value.ArrivalTime;
        r.DepartureTime = value.DepartureTime;

        string? error = await serviceObj.UpdateRequestAsync(r);      //only works if its pending
        if(error !=null)
        {
            return BadRequest(error);
        }
        return NoContent();                                  //done
    }

    [HttpDelete("{id}")]   //delete by id
    public async Task<IActionResult> DeleteBerthRequest(int id)
    {
        if(await serviceObj.GetRequestByIdAsync(id) == null)
        {
            return NotFound() ; }

        bool deleted = await serviceObj.DeleteRequestAsync(id);
        if (deleted ==false)                                 // approved or rejected cant be deleted
        {
            return Conflict("only pending requests can be deleted!");
        }
        return NoContent();
    }
}
