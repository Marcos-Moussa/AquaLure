using AquaLure.Data;
using AquaLure.DTOs;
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
        public async Task<ActionResult> CreateProductAsync(CreateProductDTO dto)
        {
            if (await _db.Products.AnyAsync(p => p.Slug == dto.Slug || p.Code == dto.Code))
            {
                return Conflict("السلج او الكود موجود اوريدي");
            }

            var product = new Product
            {
                Code = dto.Code,
                Slug = dto.Slug,
                Name = dto.Name,
                Brand = dto.Brand,
                Stages = dto.Stages,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductBySlugِ), new { slug = product.Slug }, product);
        }
    }
}
