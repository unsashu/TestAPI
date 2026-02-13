using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers;























}    }        .ToArray();        })            Summary = Summaries[Random.Shared.Next(Summaries.Length)]            TemperatureC = Random.Shared.Next(-20, 55),            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),        {        return Enumerable.Range(1, 5).Select(index => new WeatherForecast    {    public IEnumerable<WeatherForecast> Get()    [HttpGet]    };        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"    {    private static readonly string[] Summaries = new[]{public class WeatherForecastController : ControllerBase[Route("api/[controller]")][ApiController]n