using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListingApi.Data;
using HotelListingApi.DTOs.Country;
using System.Diagnostics.CodeAnalysis;
using HotelListingApi.DTOs.Hotel;
using System.Linq;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(HotelListingDbContext context) : ControllerBase
{
    // GET: api/Countries
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Country>>> GetCountries()
    {
        var countries = await context.Countries
            .Select(h => new GetCountriesDto(
                h.CountryId,
                h.Name,
                h.ShortName))
            .ToListAsync();
        return Ok(countries);
    }

    // GET api/Countries/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetCountryDto>> GetCountry(int id)
    {
        var country = await context.Countries
            .Where(h => h.CountryId == id)
            .Select(h => new GetCountryDto(
                h.CountryId,
                h.Name,
                h.ShortName,
                h.Hotels.Select(c => new GetHotelSlimDto(
                    c.Id,
                    c.Name,
                    c.Address,
                    c.Rating
                )).ToList()
            ))
            .FirstOrDefaultAsync();

        if (country == null)
        {
            return NotFound();
        }

        return country;
    }

    // PUT api/Countries/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCountry(int id, UpdateCountryDto countryDto)
    {
        if (id != countryDto.Id)
        {
            return BadRequest();
        }

        var country = await context.Countries.FindAsync(id);
        if (country == null)
        {
            return NotFound();
        }

        country.Name = countryDto.Name;
        country.ShortName = countryDto.ShortName;

        context.Entry(country).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await CountryExistsAsync(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    private async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries.AnyAsync(e => e.CountryId == id);
    }

    // POST api/Countries
    [HttpPost]
    public async Task<ActionResult<Country>> Post(CreateCountryDto countryDto)
    {
        var country = new Country 
        { 
            Name = countryDto.Name,
            ShortName = countryDto.ShortName
        };
        context.Countries.Add(country);
        await context.SaveChangesAsync();

        var resultDto = new GetCountryDto(
            country.CountryId,
            country.Name,
            country.ShortName,
            []
        );

        return CreatedAtAction("GetCountry", new { id = country.CountryId }, country);
    }

    // DELETE api/Countries/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var country = await context.Countries.FindAsync(id);

        if (country == null)
        {
            return NotFound();
        }

        context.Countries.Remove(country);
        await context.SaveChangesAsync();  

        return NoContent();
    }
}
