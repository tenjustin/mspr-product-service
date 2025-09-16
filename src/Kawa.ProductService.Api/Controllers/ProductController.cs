using Kawa.ProductService.Api.Database;
using Kawa.ProductService.Api.Models;
using Kawa.ProductService.Api.Services;
using Kawa.ProductService.ServiceDefaults.Database.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kawa.ProductService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly CatalogueDbContext _context;
        private readonly IMessageBrokerService _messageBrokerService;

        public ProductController(CatalogueDbContext context, IMessageBrokerService messageBrokerService)
        {
            _context = context;
            _messageBrokerService = messageBrokerService;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(Guid id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Product is null.");
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            // Publish a message to RabbitMQ
            var productMessage = new ProductMessage
            {
                Action = "ProductCreated",
                Content = $"Product with ID {product.Id} created."
            };
            _messageBrokerService.PublishMessage("kawa-exchange", "kawa-product", productMessage);

            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(Guid id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            // Publish a message to RabbitMQ
            var productMessage = new ProductMessage
            {
                Action = "ProductDeleted",
                Content = $"Product with ID {id} deleted."
            };
            _messageBrokerService.PublishMessage("kawa-exchange", "kawa-product", productMessage);

            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(Guid id, [FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Product is null.");
            }

            var existingProduct = _context.Products.Find(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Nom = product.Nom;
            existingProduct.Description = product.Description;
            existingProduct.Prix = product.Prix;
            existingProduct.Stock = product.Stock;
            existingProduct.Couleur = product.Couleur;

            _context.SaveChanges();

            // Publish a message to RabbitMQ
            var productMessage = new ProductMessage
            {
                Action = "ProductUpdated",
                Content = $"Product with ID {id} updated."
            };
            _messageBrokerService.PublishMessage("kawa-exchange", "kawa-product", productMessage);

            return NoContent();
        }
    }
}
