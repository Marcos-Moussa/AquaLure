using AquaLure.Data;
using AquaLure.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AquaLure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAllProcuctsِAsync()
        {
            return Ok(await _db.Products.ToListAsync());
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> GetProductBySlugِ(string slug)
        {
            var product = await _db.Products.FirstOrDefaultAsync(P => P.Slug == slug);

            if(product == null)
            {
                return NotFound("مفيش فلتر بالسلج ده");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult> CreateProductAsync(Product product)
        {
            if (await _db.Products.AnyAsync(p => p.Slug == product.Slug || p.Code == product.Code))
            {
                return Conflict("السلج او الكود موجود اوريدي");
            }

            product.Id = 0;
            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductBySlugِ), new { slug = product.Slug }, product);
        }
    }
}
