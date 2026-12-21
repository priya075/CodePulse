using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CategoriesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //Post
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestDto requset)
        {
            //Map DTO to domain model
            var category = new Category
            {
                stName = requset.stName,
                stUrlHandle = requset.stUrlHandle
            };

            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();

            //map Domain model to DTO

            var response = new CategoryDTO
            {
                id = category.id,
                stName = category.stName,
                stUrlHandle = category.stUrlHandle
            };

            return Ok(response);
        }
    }
}
