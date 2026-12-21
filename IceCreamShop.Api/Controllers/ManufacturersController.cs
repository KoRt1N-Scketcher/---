using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamShop.Api.Data;
using IceCreamShop.Api.Models;

namespace IceCreamShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufacturersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public ManufacturersController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manufacturer>>> GetAll()
        {
            return await _dbContext.Manufacturers
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Manufacturer>> GetById(int id)
        {
            var manufacturer = await _dbContext.Manufacturers.FindAsync(id);
            if (manufacturer == null)
            {
                return NotFound();
            }
            return manufacturer;
        }

        [HttpPost]
        public async Task<ActionResult<Manufacturer>> Create([FromBody] Manufacturer manufacturer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = manufacturer.ManufacturerId }, manufacturer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Manufacturer manufacturer)
        {
            if (id != manufacturer.ManufacturerId)
            {
                return BadRequest("Идентификаторы не совпадают.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _dbContext.Manufacturers.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = manufacturer.Name;
            existing.Country = manufacturer.Country;
            existing.Phone = manufacturer.Phone;
            existing.Email = manufacturer.Email;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var manufacturer = await _dbContext.Manufacturers.FindAsync(id);
            if (manufacturer == null)
            {
                return NotFound();
            }

            var hasProducts = await _dbContext.IceCreams.AnyAsync(i => i.ManufacturerId == id);
            if (hasProducts)
            {
                return Conflict("Нельзя удалить производителя, пока с ним связаны товары.");
            }

            _dbContext.Manufacturers.Remove(manufacturer);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
