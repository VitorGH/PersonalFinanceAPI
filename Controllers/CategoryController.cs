using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.Repositories.Interfaces;
using PersonalFinanceAPI.DTOs.Category;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.GetUserId();
            var categories = await _categoryRepository.GetAllByUserIdAsync(userId);

            var response = categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            });

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            var userId = User.GetUserId();

            var category = new Category
            {
                Name = dto.Name,
                UserId = userId
            };

            var created = await _categoryRepository.CreateAsync(category);

            return CreatedAtAction(nameof(GetAll), new CategoryResponseDto
            {
                Id = created.Id,
                Name = created.Name
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] CreateCategoryDto dto)
        {
            var userId = User.GetUserId();
            var category = await _categoryRepository.GetByIdAsync(id, userId);

            if (category == null) return NotFound();

            category.Name = dto.Name;
            await _categoryRepository.UpdateAsync(category);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var userId = User.GetUserId();
            var category = await _categoryRepository.GetByIdAsync(id, userId);
            
            if (category == null) return NotFound();

            var hasTransactions = await _categoryRepository.HasTransactionsAsync(id);
            if (hasTransactions) return BadRequest("Não é possível excluir uma categoria que possui transações vinculadas.");

            await _categoryRepository.DeleteAsync(category);
            return NoContent();
        }
    }
}
