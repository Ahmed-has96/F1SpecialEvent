using Microsoft.AspNetCore.Mvc;//gir klassen attributter som er nødvendig for å lage en kontroller
using F1SpecialEventAPI.Models;//Inneholder data i fra modellen
using F1SpecialEventAPI.Services;
namespace F1SpecialEventAPI.Controllers;

[Route("api/[Controller]")]// Angir rute-URL for API-endepunktene.
[ApiController]
public class DriversController : ControllerBase
{
    private readonly DriverService driverService;
    private readonly ILogger<DriversController> logger;// Logger for å logge hendelser eller feil.

 // Konstruktør som initialiserer databasekonteksten
    public DriversController(ILogger<DriversController> _logger, DriverService _driverService)
    {
        logger = _logger;
        driverService = _driverService;
    }
   
    // HTTP GET-metode for å hente alle sjåfører.
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {   // Asynkront henter alle sjåfører fra databasen.
            var drivers = await driverService.GetAllAsync();
            // Returnerer en return OK med listen over sjåfører.
            return Ok(drivers);
        }
        catch (Exception ex)
        {   // Logger feilmelding ved returnerer en serverfeil
            logger.LogError(ex, "En feil oppstod ved henting av sjåfører.");
            return StatusCode(500);
        }
    } 

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDriver(int id)
    {
        try
        {   
            var driver = await driverService.GetByIdAsync(id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "En feil oppstod ved henting av sjåføren med ID: {DriverId}.", id);
            return StatusCode(500);
        }
    }

    [HttpGet("title/{name}")]
    public async Task<IActionResult> GetDriverByNameAsync(string name)
    {
        try
        {
            var driver = await driverService.GetByNameAsync(name);
            if (driver == null)
            {
                return NotFound("Ingen sjåfør funnet med det navnet.");
            }
            return Ok(driver);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Feil ved henting av sjåfør med navnet {Name}.", name);
            return StatusCode(500, "En serverfeil oppstod.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post(Driver newDriver)
    {
        try
        {
            await driverService.CreateAsync(newDriver);
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "En feil oppstod ved legging til ny sjåfør.");
            return StatusCode(500, "En serverfeil oppstod.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDriver(int id)
    {
        try
        {
            bool deleted = await driverService.DeleteAsync(id); 
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex, 
                "En feil oppstod ved sletting av sjåføren med ID: {DriverId}.", 
                
            id);
            return StatusCode(
                500,
                "en feil oppstod ved sletting av sjåføren med id: {DriverId}."
            );
            
        }           
    }


   [HttpPut]
    public async Task<IActionResult> Put(Driver updatedDriver)
{
    try 
    {
        bool Update = await driverService.UpdateAsync(updatedDriver);
    
        
        if (!Update)
            {
                return NotFound();
            }
            return NoContent();
    }
    catch (Exception ex)
    {
        logger.LogError(
            ex,
            "Feil ved oppdatering av fører med ID: {DriverId}.",
            updatedDriver.Id);

        return StatusCode(500);
    }
}

}