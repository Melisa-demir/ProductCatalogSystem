using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductDbContext _context;
        public ProductsController(ProductDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();
            return Ok(products);
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetProduct(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound(new
                {
                    Message = "Product not found" 
                });
            }
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> CreateProduct(Product product)
        {
            if(string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(new
                {
                    Message = "Product name is required"
                });
            }

            if(product.Price<0 || product.Stock<0)
            {
                return BadRequest(new
                {
                    Message = "Price and Stock must be non-negative"
                });
            }
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateProduct(int id, Product updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new
                {
                    Message = "Product not found"
                });
            }

            if (string.IsNullOrWhiteSpace(updatedProduct.Name))
            {
                return BadRequest(new
                { 
                    Message = "Product name is required"
                });
            }
            if (updatedProduct.Price < 0 || updatedProduct.Stock < 0)
            {
                return BadRequest(new
                {
                    Message = "Price and Stock must be non-negative"
                });
            }

            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;   
            product.Stock = updatedProduct.Stock;

            
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new
                {
                    Message = "Product not found"
                });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
