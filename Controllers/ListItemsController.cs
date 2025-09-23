using Microsoft.AspNetCore.Mvc;
using WishList_Backend.Models;
using WishList_Backend.Services;

namespace WishList_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListItemsController : ControllerBase
    {
        private readonly IListItemService _service;

        public ListItemsController(IListItemService service)
        {
            _service = service;
        }

        // GET: api/listitems - получить все желания
        [HttpGet]
        public async Task<ActionResult<List<ListItem>>> GetAll()
        {
            var items = await _service.GetAllItemsAsync();
            return Ok(items);
        }

        // GET: api/listitems/5 - получить желание по ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ListItem>> GetById(int id)
        {
            var item = await _service.GetItemByIdAsync(id);
            if (item == null) return NotFound(new { message = "Желание не найдено" });
            return Ok(item);
        }

        // POST: api/listitems - добавить новое желание
        [HttpPost]
        public async Task<ActionResult<ListItem>> Create([FromBody] CreateItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Description))
                return BadRequest(new { message = "Описание не может быть пустым" });

            var createdItem = await _service.CreateItemAsync(request.Description);
            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }

        // DELETE: api/listitems/5 - удалить желание
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteItemAsync(id);
            if (!result) return NotFound(new { message = "Желание не найдено" });
            return NoContent();
        }
    }

    // DTO для создания желания
    public class CreateItemRequest
    {
        public string Description { get; set; } = string.Empty;
    }
}