using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.EmergencyContact;
using FaintAlertAPI.Results;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Services;

/// <summary>
/// CRUD for the emergency contact; each user has at most one (unique index on UserId).
/// </summary>
public sealed class EmergencyContactService(FaintAlertDbContext context)
{
    private static readonly Error NotFound = Error.NotFound("Emergency contact not found.");

    public async Task<Result<GetEmergencyContactDto>> GetAsync(Guid userId, CancellationToken ct)
    {
        var contact = await context.EmergencyContacts
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .Select(item => new GetEmergencyContactDto(item.Id, item.Name, item.Email, item.Phone))
            .SingleOrDefaultAsync(ct);

        return contact is null
            ? Result<GetEmergencyContactDto>.Failure(NotFound)
            : Result<GetEmergencyContactDto>.Success(contact);
    }

    public async Task<Result<GetEmergencyContactDto>> UpsertAsync(
        Guid userId, EmergencyContactRequestDto dto, CancellationToken ct)
    {
        var contact = await context.EmergencyContacts
            .SingleOrDefaultAsync(item => item.UserId == userId, ct);

        var name = dto.Name.Trim();
        var email = dto.Email.Trim();
        var phone = dto.Phone.Trim();

        if (contact is null)
        {
            contact = new EmergencyContact { UserId = userId, Name = name, Email = email, Phone = phone };
            context.EmergencyContacts.Add(contact);
        }
        else
        {
            contact.Name = name;
            contact.Email = email;
            contact.Phone = phone;
        }

        await context.SaveChangesAsync(ct);

        return Result<GetEmergencyContactDto>.Success(
            new GetEmergencyContactDto(contact.Id, contact.Name, contact.Email, contact.Phone));
    }

    public async Task<Result> DeleteAsync(Guid userId, CancellationToken ct)
    {
        var deleted = await context.EmergencyContacts
            .Where(item => item.UserId == userId)
            .ExecuteDeleteAsync(ct);

        return deleted == 0 ? Result.Failure(NotFound) : Result.Success();
    }
}
