using Coure.Services.ILogic;
using Microsoft.AspNetCore.Mvc;

namespace Coure.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PhoneController : ControllerBase
    {
        private readonly IPhoneService _phoneService;

        public PhoneController(IPhoneService phoneService)
        {
            _phoneService = phoneService;
        }

        /// <summary>
        /// Looks up country and operator information for a given phone number.
        /// </summary>
        /// <param name="number">Full international phone number (e.g. 2348033432323)</param>
        [HttpGet("lookup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Lookup([FromQuery] string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return BadRequest("Phone number is required.");

            if (!number.TrimStart('+').All(char.IsDigit))
                return BadRequest("Phone number must contain digits only.");

            var result = await _phoneService.LookupPhoneNumberAsync(number);

            if (result is null)
                return NotFound($"No country found matching the prefix of '{number}'.");

            return Ok(result);
        }
    }
}
