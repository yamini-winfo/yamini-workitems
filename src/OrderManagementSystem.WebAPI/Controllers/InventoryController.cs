using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Contracts.Models;
using OrderManagementSystem.Infrastructure.Repositories;

namespace OrderManagementSystem.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IRepository<Inventory> _inventoryRepository;

        public InventoryController(IRepository<Inventory> inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inventories = await _inventoryRepository.GetAllAsync();
            return Ok(inventories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(id);
            if (inventory == null) return NotFound();
            return Ok(inventory);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Inventory inventory)
        {
            await _inventoryRepository.AddAsync(inventory);
            return CreatedAtAction(nameof(Get), new { id = inventory.Id }, inventory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Inventory inventory)
        {
            if (id != inventory.Id) return BadRequest();
            await _inventoryRepository.UpdateAsync(inventory);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _inventoryRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}