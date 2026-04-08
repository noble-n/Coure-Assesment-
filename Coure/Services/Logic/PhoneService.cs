using Coure.Data;
using Coure.Models;
using Coure.Services.ILogic;
using Microsoft.EntityFrameworkCore;

namespace Coure.Services.Logic
{
    public class PhoneService : IPhoneService
    {
        private readonly AppDbContext _context;

        public PhoneService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PhoneResponse?> LookupPhoneNumberAsync(string phoneNumber)
        {
            var sanitized = phoneNumber.Trim().TrimStart('+').Replace(" ", "").Replace("-", "");

            var countries = await _context.Countries
                .Include(c => c.CountryDetails)
                .ToListAsync();

            var matched = countries
                .Where(c => sanitized.StartsWith(c.CountryCode))
                .OrderByDescending(c => c.CountryCode.Length)
                .FirstOrDefault();

            if (matched is null)
                return null;

            return new PhoneResponse
            {
                Number = sanitized,
                Country = new CountryDto
                {
                    CountryCode = matched.CountryCode,
                    Name = matched.Name,
                    CountryIso = matched.CountryIso,
                    CountryDetails = matched.CountryDetails
                        .Select(cd => new CountryDetailDto
                        {
                            Operator = cd.Operator,
                            OperatorCode = cd.OperatorCode
                        })
                        .ToList()
                }
            };
        }
    }
}
