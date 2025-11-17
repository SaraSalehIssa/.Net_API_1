using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Migrations;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();
        [HttpGet("")]
        public IActionResult GetAll()
        {
            //var categories = context.Categories.ToList();
            //var categoriesDTO = new List<CreateCategory>();
            //foreach (var category in categories)
            //{
            //    categoriesDTO.Add(new CreateCategory()
            //    {
            //        Name = category.Name,
            //        Description = category.Description,
            //    });
            //}

            //var categoriesDTO = context.Categories.Select(category => new CategoriesDTO()
            //{
            //    Id = category.Id,
            //    Name = category.Name,
            //    Description = category.Description,
            //}).ToList();

            var categories = context.Categories.ToList();
            var categoriesDTO = categories.Adapt<List<CategoriesDTO>>();

            return Ok(new { Categories =  categoriesDTO });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var category = context.Categories.Find(id);
            var categoryDTO = category.Adapt<CategoriesDTO>();

            //var categoryDTO = new CreateCategory()
            //{
            //    Name = category.Name,
            //    Description = category.Description,
            //};

            return Ok(new { categoryDTO });
        }

        [HttpPost("")]
        public IActionResult Create(CreateCategory request)
        {
            //var category = new Category()
            //{
            //    Name = request.Name,
            //    Description = request.Description,
            //};
            var category = request.Adapt<Category>();
            context.Categories.Add(category);
            context.SaveChanges();

            return Ok(new { message = "Succes" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();

            return Ok(new { message = "Succes" });
        }

        [HttpPatch("{id}")]
        public IActionResult Update(CreateCategory request, int id)
        {
            //var category = context.Categories.Find(id);
            //category.Name = request.Name;
            //category.Description = request.Description;
            //context.SaveChanges();

            //return Ok(new { message = "Succes" });

            var category = context.Categories.Find(id);
            //var categoryDTO = new CreateCategory()
            //{
            //    Name = request.Name,
            //    Description = request.Description,
            //};
            var categoryDTO = category.Adapt<CreateCategory>();

            category.Name = request.Name;
            category.Description = request.Description;
            context.SaveChanges();

            return Ok(new { categoryDTO });
        }
    }
}
