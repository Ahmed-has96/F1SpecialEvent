using F1SpecialEventAPI.Context;
using F1SpecialEventAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace F1SpecialEventAPI.Services;
public class DriverService
{
    private readonly DriverContext driverContext;

    public DriverService(DriverContext driverContext)
    {
        this.driverContext = driverContext;
    }

    public async Task<List<Driver>> GetAllAsync()
    {
        return await driverContext.Drivers.ToListAsync();
    }

    
    public async Task <Driver?> GetByIdAsync(int id)
    {
        return await driverContext.Drivers.FindAsync(id);
    }

    public async Task<Driver?> GetByNameAsync(string name)
    {
       return await driverContext.Drivers.FirstOrDefaultAsync(driver => driver.Name == name);

    }

    public async Task CreateAsync(Driver newDriver)
    {
        driverContext.Drivers.Add(newDriver);
        await driverContext.SaveChangesAsync();
    }

       public async Task<bool> DeleteAsync(int id)
    {
        var driver = await driverContext.Drivers.FindAsync(id);

        if(driver == null)

        {
            return false;
        }
        driverContext.Drivers.Remove(driver);
        await driverContext.SaveChangesAsync();
        
        return true;
    } 



    public async Task<bool> UpdateAsync(Driver UpdateDriver)
    {
        var driver = await driverContext.Drivers
        .FindAsync(UpdateDriver.Id);

        if (driver == null)
        {
            return false;  
        }
        driver.Name = UpdateDriver.Name;
        driver.Age = UpdateDriver.Age;
        driver.Nationality = UpdateDriver.Nationality;
        driver.Image = UpdateDriver.Image;

         await driverContext.SaveChangesAsync();

         return true;
    }


}
