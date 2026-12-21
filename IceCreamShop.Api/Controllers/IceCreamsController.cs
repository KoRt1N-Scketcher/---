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
    public class IceCreamsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public IceCreamsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IceCream>>> GetAll([FromQuery] int? categoryId)
        {
            var query = _dbContext.IceCreams
                .Include(i => i.Category)
                .Include(i => i.Manufacturer)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryId == categoryId.Value);
            }

            return await query.OrderBy(i => i.Name).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IceCream>> GetById(int id)
        {
            var iceCream = await _dbContext.IceCreams
                .Include(i => i.Category)
                .Include(i => i.Manufacturer)
                .FirstOrDefaultAsync(i => i.IceCreamId == id);

            if (iceCream == null)
            {
                return NotFound();
            }
            return iceCream;
        }

        [HttpPost]
        public async Task<ActionResult<IceCream>> Create([FromBody] IceCream iceCream)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            iceCream.Category = null;
            iceCream.Manufacturer = null;

            _dbContext.IceCreams.Add(iceCream);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = iceCream.IceCreamId }, iceCream);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] IceCream iceCream)
        {
            if (id != iceCream.IceCreamId)
            {
                return BadRequest("Идентификаторы не совпадают.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _dbContext.IceCreams.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = iceCream.Name;
            existing.Flavor = iceCream.Flavor;
            existing.CategoryId = iceCream.CategoryId;
            existing.ManufacturerId = iceCream.ManufacturerId;
            existing.WeightGrams = iceCream.WeightGrams;
            existing.Price = iceCream.Price;
            existing.StockQuantity = iceCream.StockQuantity;
            existing.IsActive = iceCream.IsActive;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var iceCream = await _dbContext.IceCreams.FindAsync(id);
            if (iceCream == null)
            {
                return NotFound();
            }

            var usedInPurchases = await _dbContext.PurchaseItems.AnyAsync(pi => pi.IceCreamId == id);
            if (usedInPurchases)
            {
                return Conflict("Нельзя удалить мороженое, которое участвует в оформленных покупках.");
            }

            _dbContext.IceCreams.Remove(iceCream);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
