using ElevateMarketing.API.DTOs;

namespace ElevateMarketing.API.Services;

public interface IContactService
{
    Task<ContactResponse> SubmitMessageAsync(ContactRequest request);
}