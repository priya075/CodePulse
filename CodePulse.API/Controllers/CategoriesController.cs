using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;

        //private readonly ApplicationDbContext dbContext;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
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

            await categoryRepository.CreateAsync(category);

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
