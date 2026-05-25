using APBD8.DTOs;
using APBD8.Exceptions;
using APBD8.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD8.Services;

public class DbService(HospitalContext ctx) : IDbService
{
    public async Task<IEnumerable<PatientResponse>> GetPatientsAsync(string? search, CancellationToken cancellationToken)
    {
        var query = ctx.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search));
        }

        return await query.Select(p => new PatientResponse(
            p.Pesel,
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex ? "Male" : "Female",
            p.Admissions.Select(a => new AdmissionResponse(
                a.Id,
                a.AdmissionDate,
                a.DischargeDate,
                new WardResponse(
                    a.Ward.Id,
                    a.Ward.Name,
                    a.Ward.Description
                )
            )),
            p.BedAssignments.Select(ba => new BedAssignmentResponse(
                ba.Id,
                ba.From,
                ba.To,
                new BedResponse(
                    ba.Bed.Id,
                    new BedTypeResponse(
                        ba.Bed.BedType.Id,
                        ba.Bed.BedType.Name,
                        ba.Bed.BedType.Description
                    ),
                    new RoomResponse(
                        ba.Bed.Room.Id,
                        ba.Bed.Room.HasTv,
                        new WardResponse(
                            ba.Bed.Room.Ward.Id,
                            ba.Bed.Room.Ward.Name,
                            ba.Bed.Room.Ward.Description
                        )
                    )
                )
            ))
        )).ToListAsync(cancellationToken);
    }

    public async Task AssignBedAsync(string pesel, CreateBedAssignmentRequest request, CancellationToken cancellationToken)
    {
        var patientExists = await ctx.Patients.AnyAsync(p => p.Pesel == pesel, cancellationToken);
        if (!patientExists)
        {
            throw new NotFoundException($"Pacjent o numerze PESEL {pesel} nie istnieje w bazie danych.");
        }

        var reqTo = request.To ?? DateTime.MaxValue;

        var availableBed = await ctx.Beds
            .Where(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward)
            .Where(b => !b.BedAssignments.Any(ba => 
                ba.From < reqTo && (ba.To == null ? DateTime.MaxValue : ba.To) > request.From))
            .FirstOrDefaultAsync(cancellationToken);

        if (availableBed == null)
        {
            throw new NotFoundException("Brak wolnego łóżka spełniającego podane kryteria w wybranym przedziale czasowym.");
        }

        var newAssignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        };

        ctx.BedAssignments.Add(newAssignment);
        await ctx.SaveChangesAsync(cancellationToken);
    }
}