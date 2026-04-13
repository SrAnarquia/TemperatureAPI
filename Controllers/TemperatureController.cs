using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using TemperatureApi.Models;
using System.Linq;

namespace TemperatureApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemperatureController : ControllerBase
    {
        private readonly ApiRobotContext _context;

        public TemperatureController(ApiRobotContext context)
        {
            _context = context;

        }

        // Get: api/<ValuesController>
        public class SerieTrend
        {
            public decimal? Value { get; set; }
            public DateTime? Date { get; set; }
        }

        [HttpGet("trend")]
        public IActionResult GetTrend()
        {
            var serie = _context.Temperatures
                .OrderByDescending(values => values.CreationDate) // ordenar por fecha real
                .Take(10) // tomar los últimos 10
                .Select(values => new SerieTrend
                {
                    Value = values.Value,
                    Date = values.CreationDate
                })
                .ToList();

            return Ok(serie);
        }


        // GET: api/<ValuesController>
        [HttpGet("latest")]
        public IActionResult GetLatest()
        {
            var value = _context.Temperatures
                .OrderByDescending(t => t.CreationDate)
                .Select(t => t.Value)
                .FirstOrDefault();

            return Ok(value);
        }

        // POST api/<ValuesController>
        [HttpPost]
        [Consumes("text/plain")]
        public async Task<IActionResult> Post()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var body = (await reader.ReadToEndAsync()).Trim();

                if (string.IsNullOrWhiteSpace(body))
                    return BadRequest("Body vacío");

                var parts = body.Split('|', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                    return BadRequest("Formato inválido");

                string sessionId = parts[0].Trim();
                string tempString = parts[1].Trim();

                if (!decimal.TryParse(tempString,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out var value))
                {
                    return BadRequest("Temperatura inválida: " + tempString);
                }

                var entity = new Temperature
                {
                    Value = value,
                    IdSesion = sessionId,
                    CreationDate = DateTime.Now
                };

                _context.Temperatures.Add(entity);
                await _context.SaveChangesAsync();

                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }



        /*[HttpPost]
        [Consumes("text/plain")]
        public async Task<IActionResult> Post()
        {
            try
            {
                using (var reader = new StreamReader(Request.Body))
                {
                    var body = await reader.ReadToEndAsync();

                    if (string.IsNullOrWhiteSpace(body))
                        return BadRequest("Body vacío");

                    if (!decimal.TryParse(body, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var value))
                    {
                        return BadRequest("Formato inválido");
                    }

                    var entity = new Temperature
                    {
                        Value = value,
                        IdSesion = Guid.NewGuid().ToString(),
                        CreationDate = DateTime.Now
                    };

                    _context.Temperatures.Add(entity);
                    await _context.SaveChangesAsync();

                    return Ok(entity);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }
       */


    }

    public class SerieTrend 
    {
       public decimal? Value { get; set; }
        
       public DateTime? Date { get; set; }

    }
}
