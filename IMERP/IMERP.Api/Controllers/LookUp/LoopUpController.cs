using IMERP.Application.Interfaces.LookUp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Base;

namespace IMERP.Api.Controllers.LookUp
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoopUpController : BaseController
    {
        private readonly ILookUpService _lookUpService;
        public LoopUpController(ILookUpService lookUpService)
        {
            _lookUpService = lookUpService;
        }

        [HttpPost("countries")]
        public async Task<IActionResult> SeedCountries()
        {
            await _lookUpService.SeedCountriesAsync();
            return Ok("Countries seeded");
        }

        [HttpPost("cities")]
        public async Task<IActionResult> SeedCities()
        {
            await _lookUpService.SeedCitiesAsync();
            return Ok("Cities seeded");
        }
    }
}
