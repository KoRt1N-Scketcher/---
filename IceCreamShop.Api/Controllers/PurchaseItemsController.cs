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
    public class PurchaseItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public PurchaseItemsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseItem>>> GetAll([FromQuery] int? purchaseId)
        {
            var query = _dbContext.PurchaseItems
                .Include(pi => pi.IceCream)
                .AsQueryable();

            if (purchaseId.HasValue)
            {
                query = query.Where(pi => pi.PurchaseId == purchaseId.Value);
            }

            return await query.OrderByDescending(pi => pi.PurchaseItemId).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseItem>> GetById(int id)
        {
            var item = await _dbContext.PurchaseItems
                .Include(pi => pi.IceCream)
                .FirstOrDefaultAsync(pi => pi.PurchaseItemId == id);

            if (item == null)
            {
                return NotFound();
            }
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseItem>> Create([FromBody] PurchaseItem item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var purchase = await _dbContext.Purchases.FindAsync(item.PurchaseId);
            if (purchase == null)
            {
                return BadRequest("Указанная покупка не найдена.");
            }

            var iceCream = await _dbContext.IceCreams.FindAsync(item.IceCreamId);
            if (iceCream == null)
            {
                return BadRequest("Указанное мороженое не найдено.");
            }

            if (iceCream.StockQuantity < item.Quantity)
            {
                return BadRequest("Недостаточно товара на складе. Доступно: " + iceCream.StockQuantity);
            }

            item.Purchase = null;
            item.IceCream = null;
            item.UnitPrice = item.UnitPrice > 0 ? item.UnitPrice : iceCream.Price;
            item.LineTotal = item.Quantity * item.UnitPrice;

            iceCream.StockQuantity -= item.Quantity;

            _dbContext.PurchaseItems.Add(item);
            await _dbContext.SaveChangesAsync();

            await RecalculatePurchaseTotalAsync(item.PurchaseId);

            return CreatedAtAction(nameof(GetById), new { id = item.PurchaseItemId }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseItem item)
        {
            if (id != item.PurchaseItemId)
            {
                return BadRequest("Идентификаторы не совпадают.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _dbContext.PurchaseItems.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var oldIceCream = await _dbContext.IceCreams.FindAsync(existing.IceCreamId);
            if (oldIceCream != null)
            {
                oldIceCream.StockQuantity += existing.Quantity;
            }

            var newIceCream = await _dbContext.IceCreams.FindAsync(item.IceCreamId);
            if (newIceCream == null)
            {
                return BadRequest("Указанное мороженое не найдено.");
            }

            if (newIceCream.StockQuantity < item.Quantity)
            {
                return BadRequest("Недостаточно товара на складе. Доступно: " + newIceCream.StockQuantity);
            }

            newIceCream.StockQuantity -= item.Quantity;

            int oldPurchaseId = existing.PurchaseId;
            existing.PurchaseId = item.PurchaseId;
            existing.IceCreamId = item.IceCreamId;
            existing.Quantity = item.Quantity;
            existing.UnitPrice = item.UnitPrice > 0 ? item.UnitPrice : newIceCream.Price;
            existing.LineTotal = existing.Quantity * existing.UnitPrice;

            await _dbContext.SaveChangesAsync();

            await RecalculatePurchaseTotalAsync(oldPurchaseId);
            if (existing.PurchaseId != oldPurchaseId)
            {
                await RecalculatePurchaseTotalAsync(existing.PurchaseId);
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _dbContext.PurchaseItems.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var iceCream = await _dbContext.IceCreams.FindAsync(existing.IceCreamId);
            if (iceCream != null)
            {
                iceCream.StockQuantity += existing.Quantity;
            }

            int purchaseId = existing.PurchaseId;
            _dbContext.PurchaseItems.Remove(existing);
            await _dbContext.SaveChangesAsync();

            await RecalculatePurchaseTotalAsync(purchaseId);

            return NoContent();
        }

        private async Task RecalculatePurchaseTotalAsync(int purchaseId)
        {
            var purchase = await _dbContext.Purchases.FindAsync(purchaseId);
            if (purchase != null)
            {
                var total = await _dbContext.PurchaseItems
                    .Where(pi => pi.PurchaseId == purchaseId)
                    .SumAsync(pi => (decimal?)pi.LineTotal) ?? 0m;

                purchase.TotalAmount = total;
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
