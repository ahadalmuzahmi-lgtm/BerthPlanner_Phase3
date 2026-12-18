using BerthPlannerMVC.Data;
using BerthPlannerMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BerthPlannerMVC.Services;

public class BerthPlannerService
{
    private readonly BerthPlannerContext _context;

    public BerthPlannerService(BerthPlannerContext context)
    {
        _context = context;
    }

    // Search vessels
    public async Task<List<Vessel>> SearchVesselsAsync(string? search)
    {
        return await _context.Vessels
            .Where(v => string.IsNullOrEmpty(search)
                || v.VesselName.Contains(search)
                || v.Imonumber.Contains(search))
            .ToListAsync();
    }

    // Search berths
    public async Task<List<Berth>> SearchBerthsAsync(string? search)
    {
        return await _context.Berths
            .Where(b => string.IsNullOrEmpty(search)
                || b.BerthName.Contains(search))
            .ToListAsync();
    }

    // Get berth requests
    public async Task<List<BerthRequest>> GetRequestsAsync()
    {
        return await _context.BerthRequests
            .Include(r => r.Vessel)
            .Include(r => r.Berth)
            .ToListAsync();
    }

    // Find user for server-side authentication
    public async Task<User?> FindUserAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    // Get request details from database view
    public async Task<List<VwBerthRequestDetail>> GetRequestDetailsAsync()
    {
        return await _context.VwBerthRequestDetails
            .ToListAsync();
    }
    // Add vessel
    public async Task<bool> AddVesselAsync(Vessel vessel)
    {
        if (await _context.Vessels.AnyAsync(
            v => v.Imonumber == vessel.Imonumber))
            return false;

        _context.Vessels.Add(vessel);
        await _context.SaveChangesAsync();
        return true;
    }

    // Update vessel
    public async Task<bool> UpdateVesselAsync(Vessel vessel)
    {
        var existing = await _context.Vessels
            .FirstOrDefaultAsync(v => v.VesselId == vessel.VesselId);

        if (existing == null)
            return false;

        if (await _context.Vessels.AnyAsync(v =>
            v.Imonumber == vessel.Imonumber &&
            v.VesselId != vessel.VesselId))
            return false;

        existing.Imonumber = vessel.Imonumber;
        existing.VesselName = vessel.VesselName;
        existing.Length = vessel.Length;
        existing.Draft = vessel.Draft;
        existing.CargoType = vessel.CargoType;
        existing.AgentName = vessel.AgentName;
        existing.AgentEmail = vessel.AgentEmail;

        await _context.SaveChangesAsync();
        return true;
    }

    // Delete vessel
    public async Task<bool> DeleteVesselAsync(int id)
    {
        var vessel = await _context.Vessels
            .FirstOrDefaultAsync(v => v.VesselId == id);

        if (vessel == null)
            return false;

        if (await _context.BerthRequests
            .AnyAsync(r => r.VesselId == id))
            return false;

        _context.Vessels.Remove(vessel);
        await _context.SaveChangesAsync();
        return true;
    }
    // Get berth by ID
    public async Task<Berth?> GetBerthByIdAsync(int id)
    {
        return await _context.Berths
            .FirstOrDefaultAsync(b => b.BerthId == id);
    }

    // Add berth
    public async Task<bool> AddBerthAsync(Berth berth)
    {
        _context.Berths.Add(berth);
        await _context.SaveChangesAsync();
        return true;
    }

    // Update berth
    public async Task<bool> UpdateBerthAsync(Berth berth)
    {
        var existing = await _context.Berths
            .FirstOrDefaultAsync(b => b.BerthId == berth.BerthId);

        if (existing == null)
            return false;

        existing.BerthName = berth.BerthName;
        existing.MaxLength = berth.MaxLength;
        existing.MaxDepth = berth.MaxDepth;
        existing.Status = berth.Status;

        await _context.SaveChangesAsync();
        return true;
    }

    // Delete berth
    public async Task<bool> DeleteBerthAsync(int id)
    {
        var berth = await _context.Berths
            .FirstOrDefaultAsync(b => b.BerthId == id);

        if (berth == null)
            return false;

        if (await _context.BerthRequests
            .AnyAsync(r => r.BerthId == id))
            return false;

        _context.Berths.Remove(berth);
        await _context.SaveChangesAsync();
        return true;
    }

    // Get vessel by ID
    public async Task<Vessel?> GetVesselByIdAsync(int id)
    {
        return await _context.Vessels
            .FirstOrDefaultAsync(v => v.VesselId == id);
    }
    // Validate booking
    public async Task<string?> ValidateRequestAsync(
        BerthRequest request)
    {
        var vessel = await GetVesselByIdAsync(request.VesselId);
        var berth = await GetBerthByIdAsync(request.BerthId);

        if (vessel == null || berth == null)
            return "Vessel or berth not found.";

        if (request.ArrivalTime <= DateTime.Now ||
            request.DepartureTime <= request.ArrivalTime)
            return "Invalid booking dates.";

        if (berth.Status != 0)
            return "Berth is not available.";

        if (vessel.Length > berth.MaxLength ||
            vessel.Draft > berth.MaxDepth)
            return "Vessel does not fit the berth.";

        bool conflict = await _context.BerthRequests.AnyAsync(r =>
            r.RequestId != request.RequestId &&
            r.BerthId == request.BerthId &&
            r.Status == 1 &&
            r.DepartureTime > request.ArrivalTime.AddHours(-2) &&
            r.ArrivalTime < request.DepartureTime.AddHours(2));

        if (conflict)
            return "Scheduling conflict detected.";

        return null;
    }

    // Get request by ID
    public async Task<BerthRequest?> GetRequestByIdAsync(int id)
    {
        return await _context.BerthRequests
            .FirstOrDefaultAsync(r => r.RequestId == id);
    }

    // Add request
    public async Task<string?> AddRequestAsync(BerthRequest request)
    {
        var newRequest = new BerthRequest
        {
            VesselId = request.VesselId,
            BerthId = request.BerthId,
            ArrivalTime = request.ArrivalTime,
            DepartureTime = request.DepartureTime,
            RequestDate = DateTime.Now,
            Status = 0
        };

        var error = await ValidateRequestAsync(newRequest);

        if (error != null)
            return error;

        _context.BerthRequests.Add(newRequest);
        await _context.SaveChangesAsync();

        return null;
    }

    // Update pending request
    public async Task<string?> UpdateRequestAsync(BerthRequest request)
    {
        var existing = await GetRequestByIdAsync(request.RequestId);

        if (existing == null || existing.Status != 0)
            return "Only pending requests can be updated.";

        var error = await ValidateRequestAsync(request);

        if (error != null)
            return error;

        existing.VesselId = request.VesselId;
        existing.BerthId = request.BerthId;
        existing.ArrivalTime = request.ArrivalTime;
        existing.DepartureTime = request.DepartureTime;

        await _context.SaveChangesAsync();
        return null;
    }

    // Approve or reject request
    public async Task<string?> ChangeRequestStatusAsync(
        int id, int status, string? note)
    {
        var request = await GetRequestByIdAsync(id);

        if (request == null || request.Status != 0)
            return "Only pending requests can be processed.";

        if (status != 1 && status != 2)
            return "Invalid status.";

        note = note?.Trim();

        if (note != null && note.Length > 500)
            return "Note is too long.";

        if (status == 2 && (note == null || note.Length < 5))
            return "Please enter a rejection reason.";

        if (status == 1)
        {
            var error = await ValidateRequestAsync(request);

            if (error != null)
                return error;
        }

        request.Status = status;
        request.SupervisorNote = note;

        await _context.SaveChangesAsync();
        return null;
    }

    // Delete pending request
    public async Task<bool> DeleteRequestAsync(int id)
    {
        var request = await GetRequestByIdAsync(id);

        if (request == null || request.Status != 0)
            return false;

        _context.BerthRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }
    // Find alternative berths
    public async Task<List<Berth>> GetAlternativeBerthsAsync(
        BerthRequest request)
    {
        var vessel = await GetVesselByIdAsync(request.VesselId);

        if (vessel == null)
            return new List<Berth>();

        return await _context.Berths
            .Where(b => b.BerthId != request.BerthId &&
                b.Status == 0 &&
                b.MaxLength >= vessel.Length &&
                b.MaxDepth >= vessel.Draft &&
                !_context.BerthRequests.Any(r =>
                    r.BerthId == b.BerthId &&
                    r.Status == 1 &&
                    r.RequestId != request.RequestId &&
                    r.DepartureTime > request.ArrivalTime.AddHours(-2) &&
                    r.ArrivalTime < request.DepartureTime.AddHours(2)))
            .ToListAsync();
    }

    // Find next available time
    public async Task<DateTime?> GetNextAvailableTimeAsync(
        BerthRequest request)
    {
        var bookings = await _context.BerthRequests
            .Where(r => r.BerthId == request.BerthId &&
                r.Status == 1 &&
                r.RequestId != request.RequestId)
            .OrderBy(r => r.ArrivalTime)
            .ToListAsync();

        var duration = request.DepartureTime - request.ArrivalTime;
        var candidate = request.ArrivalTime;

        if (duration <= TimeSpan.Zero)
            return null;

        foreach (var booking in bookings)
        {
            if (candidate < booking.DepartureTime.AddHours(2) &&
                booking.ArrivalTime < candidate.Add(duration).AddHours(2))
            {
                candidate = booking.DepartureTime.AddHours(2);
            }
        }

        return candidate > request.ArrivalTime ? candidate : null;
    }
}