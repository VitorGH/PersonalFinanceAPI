using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PersonalFinanceAPI.Repositories.Interfaces;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.DTOs.Transaction;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICategoryRepository _categoryRepository;

        public TransactionController(ITransactionRepository transactionRepository, ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.GetUserId();
            var transactions = await _transactionRepository.GetAllByUserIdAsync(userId);

            var response = transactions.Select(t => new TransactionResponseDto
            {
                Id = t.Id,
                Description = t.Description,
                Amount = t.Amount,
                Date = t.Date,
                Type = t.Type.ToString(),
                CategoryName = t.Category.Name
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var userId = User.GetUserId();
            var transaction = await _transactionRepository.GetByIdAsync(id, userId);

            if (transaction == null) return NotFound();

            var response = new TransactionResponseDto
            {
                Id = transaction.Id,
                Description = transaction.Description,
                Amount = transaction.Amount,
                Date = transaction.Date,
                Type = transaction.Type.ToString(),
                CategoryName = transaction.Category.Name
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
        {
            var userId = User.GetUserId();

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, userId);
            if (category == null) return BadRequest("Categoria não encontrada.");

            if (dto.Amount <= 0) return BadRequest("O valor deve ser maior que zero.");

            var transaction = new Transaction
            {
                Description = dto.Description,
                Amount = dto.Amount,
                Date = dto.Date,
                Type = dto.Type,
                CategoryId = dto.CategoryId,
                UserId = userId
            };

            var created = await _transactionRepository.CreateAsync(transaction);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, new TransactionResponseDto
            {
                Id = created.Id,
                Description = created.Description,
                Amount = created.Amount,
                Date = created.Date,
                Type = created.Type.ToString(),
                CategoryName = category.Name
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateTransactionDto dto)
        {
            var userId = User.GetUserId();
            var transaction = await _transactionRepository.GetByIdAsync(id, userId);

            if (transaction == null) return NotFound();

            if (!dto.HasAnyValue())
                return BadRequest("Nenhum campo for fornecido para atualização.");

            if (dto.Amount.HasValue && dto.Amount.Value <= 0)
                return BadRequest("O valor deve ser mairo que zero.");

            if (dto.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(dto.CategoryId.Value, userId);
                if (category == null) return BadRequest("Categoria não encontrada.");
                transaction.CategoryId = category.Id;
            }

            if (dto.Description != null)
                transaction.Description = dto.Description;

            if (dto.Amount.HasValue)
                transaction.Amount = dto.Amount.Value;

            if (dto.Date.HasValue)
                transaction.Date = dto.Date.Value;

            if (dto.Type.HasValue)
                transaction.Type = dto.Type.Value;

            await _transactionRepository.UpdateAsync(transaction);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var userId = User.GetUserId();
            var transaction = await _transactionRepository.GetByIdAsync(id, userId);

            if (transaction == null) return NotFound();

            await _transactionRepository.DeleteAsync(transaction);
            return NoContent();
        }
    }
}
