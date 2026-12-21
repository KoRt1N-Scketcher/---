using System;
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
    public class PurchasesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public PurchasesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchase>>> GetAll()
        {
            return await _dbContext.Purchases
                .Include(p => p.Customer)
                .Include(p => p.PurchaseItems)
                    .ThenInclude(pi => pi.IceCream)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Purchase>> GetById(int id)
        {
            var purchase = await _dbContext.Purchases
                .Include(p => p.Customer)
                .Include(p => p.PurchaseItems)
                    .ThenInclude(pi => pi.IceCream)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
            {
                return NotFound();
            }
            return purchase;
        }

        [HttpGet("summary")]
        public async Task<ActionResult<object>> GetSummary()
        {
            var totalPurchases = await _dbContext.Purchases.CountAsync();
            var totalRevenue = await _dbContext.Purchases.SumAsync(p => (decimal?)p.TotalAmount) ?? 0m;
            var totalIceCreams = await _dbContext.IceCreams.CountAsync();
            var totalUnitsSold = await _dbContext.PurchaseItems.SumAsync(pi => (int?)pi.Quantity) ?? 0;
            var totalCustomers = await _dbContext.Customers.CountAsync();
            var totalCategories = await _dbContext.Categories.CountAsync();

            return Ok(new
            {
                TotalPurchases = totalPurchases,
                TotalRevenue = totalRevenue,
                TotalIceCreams = totalIceCreams,
                TotalUnitsSold = totalUnitsSold,
                TotalCustomers = totalCustomers,
                TotalCategories = totalCategories
            });
        }

        [HttpPost]
        public async Task<ActionResult<Purchase>> Create([FromBody] Purchase purchase)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (purchase.PurchaseDate == default(DateTime))
            {
                purchase.PurchaseDate = DateTime.Now;
            }

            purchase.Customer = null;
            purchase.PurchaseItems = null;
            purchase.TotalAmount = 0m;

            _dbContext.Purchases.Add(purchase);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = purchase.PurchaseId }, purchase);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Purchase purchase)
        {
            if (id != purchase.PurchaseId)
            {
                return BadRequest("Идентификаторы не совпадают.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _dbContext.Purchases.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.ReceiptNumber = purchase.ReceiptNumber;
            existing.PurchaseDate = purchase.PurchaseDate;
            existing.CustomerId = purchase.CustomerId;
            existing.PaymentMethod = purchase.PaymentMethod;
            existing.Notes = purchase.Notes;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var purchase = await _dbContext.Purchases
                .Include(p => p.PurchaseItems)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
            {
                return NotFound();
            }

            if (purchase.PurchaseItems != null)
            {
                foreach (var item in purchase.PurchaseItems)
                {
                    var iceCream = await _dbContext.IceCreams.FindAsync(item.IceCreamId);
                    if (iceCream != null)
                    {
                        iceCream.StockQuantity += item.Quantity;
                    }
                }
            }

            _dbContext.Purchases.Remove(purchase);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
