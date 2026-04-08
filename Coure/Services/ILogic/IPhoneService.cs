using Coure.Models;

namespace Coure.Services.ILogic
{
    public interface IPhoneService
    {
        Task<PhoneResponse?> LookupPhoneNumberAsync(string phoneNumber);
    }
}
