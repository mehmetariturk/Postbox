using Postbox.Entities;

namespace Postbox.Services.Abstract
{
    public interface IEmailService
    {
        Task SendValidationCodeAsync(AppUser appUser);
    }
}
