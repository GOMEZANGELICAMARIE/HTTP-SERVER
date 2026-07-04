using Microsoft.AspNetCore.Mvc;

namespace HTTP_SERVER.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get([FromBody] WeatherForecast forecast)
        {
            return Ok(forecast);
        }
        

        [HttpPost(Name = "GetWeatherForecast")]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            return Ok(new { Date = DateTime.Now, forecast});
        }

        [HttpPut(Name = "GetWeatherForecast")]
        public IActionResult Put([FromBody] WeatherForecast forecast)
        {
            return Ok(forecast);
        }

        [HttpDelete(Name = "GetWeatherForecast")]
        public IActionResult Delete([FromBody] WeatherForecast forecast)
        {
            return Ok(forecast);
        }
    }
}
