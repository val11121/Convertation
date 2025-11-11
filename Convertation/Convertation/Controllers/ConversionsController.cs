using Microsoft.AspNetCore.Mvc;
using Convertation.Models;
using Convertation.Services;

namespace CurrencyConverterApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionsController : ControllerBase
    {
        private readonly IConversionService _service;

        public ConversionsController(IConversionService service)
        {
            _service = service;
        }

        // GET: api/conversions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conversion>>> GetAll()
        {
            var conversions = await _service.GetAllAsync();
            return Ok(conversions);
        }

        // GET: api/conversions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Conversion>> GetById(int id)
        {
            var conversion = await _service.GetByIdAsync(id);
            if (conversion == null)
                return NotFound();

            return Ok(conversion);
        }

        // POST: api/conversions
        [HttpPost]
        public async Task<ActionResult<Conversion>> Post([FromBody] ConversionRequest request)
        {
            try
            {
                var result = await _service.ConvertAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "External exchange rate service is unavailable.");
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing the conversion.");
            }
        }

        [HttpGet("rates")]
        public ActionResult<Dictionary<string, decimal>> GetRates()
        {
            var rates = ConversionService.StaticRates
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            return Ok(new
            {
                BaseCurrency = "RUB",
                Rates = rates,
                UpdatedAt = DateTime.UtcNow,
                Note = "1 единица валюты = X RUB"
            });
        }
    }
}