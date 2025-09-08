using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using ShopForHome.Api.Services;
using System.Globalization;

namespace ShopForHome.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IProductService _svc;

        public ProductsController(AppDbContext db, IProductService svc)
        {
            _db = db;
            _svc = svc;
        }

        // GET: api/products
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get(
            [FromQuery] int? categoryId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] decimal? minRating)
        {
            // Use DbSet directly with Include to avoid type issues
            var query = _db.Products.Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (minRating.HasValue)
                query = query.Where(p => p.Rating >= minRating.Value);

            var products = await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductDtos
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Rating = p.Rating,
                    Stock = p.Stock,
                    CategoryName = p.Category.Name,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();

            return Ok(products);
        }


        // GET: api/products/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOne(int id)
        {
            var p = await _db.Products.Include(p => p.Category)
                .Where(p => p.Id == id)
                .Select(p => new ProductDtos
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Rating = p.Rating,
                    Stock = p.Stock,
                    CategoryName = p.Category.Name,
                    ImageUrl = p.ImageUrl
                }).FirstOrDefaultAsync();

            return p == null ? NotFound() : Ok(p);
        }

        // POST: api/products
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Rating = dto.Rating,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                ImageUrl = dto.ImageUrl
            };

            await _svc.CreateAsync(product);

            var result = new ProductDtos
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Rating = product.Rating,
                Stock = product.Stock,
                CategoryName = (await _db.Categories.FindAsync(product.CategoryId))!.Name,
                ImageUrl = product.ImageUrl
            };

            return CreatedAtAction(nameof(GetOne), new { id = product.Id }, result);
        }

        // PUT: api/products/update/5
        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            var updated = await _svc.UpdateAsync(id, new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Rating = dto.Rating,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                ImageUrl = dto.ImageUrl
            });

            if (updated == null) return NotFound();

            var result = new ProductDtos
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                Price = updated.Price,
                Rating = updated.Rating,
                Stock = updated.Stock,
                CategoryName = (await _db.Categories.FindAsync(updated.CategoryId))!.Name,
                ImageUrl = updated.ImageUrl
            };

            return Ok(result);
        }
        
        // PATCH: api/products/update/5
        [HttpPatch("update/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Patch(int id, [FromBody] ProductPatchDtos dto)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (dto.Name != null) product.Name = dto.Name;
            if (dto.Description != null) product.Description = dto.Description;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.Rating.HasValue) product.Rating = dto.Rating.Value;
            if (dto.Stock.HasValue) product.Stock = dto.Stock.Value;

            if (dto.CategoryId.HasValue)
            {
                var category = await _db.Categories.FindAsync(dto.CategoryId.Value);
                if (category == null)
                    return BadRequest($"Category with Id {dto.CategoryId.Value} does not exist.");

                product.CategoryId = dto.CategoryId.Value;
            }

            if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;

            await _db.SaveChangesAsync();

            var result = new ProductDtos
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Rating = product.Rating,
                Stock = product.Stock,
                CategoryName = (await _db.Categories.FindAsync(product.CategoryId))!.Name,
                ImageUrl = product.ImageUrl
            };

            return Ok(result);
        }


        // DELETE: api/products/5
        [HttpDelete("delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        // POST: api/products/bulk-upload
        [HttpPost("bulk-upload")]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> BulkUpload([FromForm] DTOs.BulkUploadRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest(new { error = "CSV file required." });

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true
            };

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, config);

            var records = csv.GetRecords<dynamic>();
            int count = 0;

            foreach (var r in records)
            {
                string name = r.Name;
                string desc = r.Description;
                decimal price = decimal.Parse(r.Price);
                decimal rating = decimal.Parse(r.Rating);
                int stock = int.Parse(r.Stock);
                int categoryId = int.Parse(r.CategoryId);
                string img = r.ImageUrl;

                _db.Products.Add(new Product
                {
                    Name = name,
                    Description = desc,
                    Price = price,
                    Rating = rating,
                    Stock = stock,
                    CategoryId = categoryId,
                    ImageUrl = img
                });
                count++;
            }

            await _db.SaveChangesAsync();
            return Ok(new { uploaded = count });
        }
    }
}
