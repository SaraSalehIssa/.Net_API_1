using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Migrations;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();
        [HttpGet("")]
        public IActionResult GetAll()
        {
            //var products = context.Products.ToList();
            //return Ok(new { products });

            //var productsDTO = context.Products.Select(product => new ProductsDTO()
            //{
            //    Name = product.Name,
            //    Description = product.Description,
            //    Price = product.Price
            //}).ToList();

            var products = context.Products.ToList();
            var productsDTO = products.Adapt<List<CategoriesDTO>>();

            return Ok(new { Categories = productsDTO });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            //var product = context.Products.Find(id);
            //return Ok(new { product });

            var product = context.Products.Find(id);
            //var productDTO = new CreateProduct()
            //{
            //    Name = product.Name,
            //    Description = product.Description,
            //    Price = product.Price,
            //};
            var productDTO = product.Adapt<ProductsDTO>();

            return Ok(new { productDTO });
        }

        [HttpPost("")]
        public IActionResult Create(CreateProduct request)
        {
            try
            {
                //var product = new Product()
                //{
                //    Name = request.Name,
                //    Description = request.Description,
                //    Price = request.Price,
                //};
                var product = request.Adapt<Product>();

                context.Products.Add(product);
                context.SaveChanges();

                return Ok(new { message = "Succes" });
            } catch (Exception ex)
            {
                return BadRequest(ex.InnerException.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = context.Products.Find(id);
            context.Products.Remove(product);
            context.SaveChanges();

            return Ok(new { message = "Succes" });
        }

        [HttpPatch("{id}")]
        public IActionResult Update(CreateProduct request, int id)
        {
            //var product = context.Products.Find(id);
            //product.Name = request.Name;
            //product.Description = request.Description;
            //product.Price = request.Price;
            //context.SaveChanges();

            //return Ok(new { message = "Succes" });

            var product = context.Products.Find(id);
            //var productDTO = new CreateProduct()
            //{
            //    Name = request.Name,
            //    Description = request.Description,
            //    Price = request.Price,
            //};
            var productDTO = product.Adapt<CreateProduct>();

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            context.SaveChanges();

            return Ok(new { productDTO });
        }
    }
}
