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

        [HttpGet]
        public async Task<ActionResult<List<ListItem>>> GetAll()
        {
            var items = await _service.GetAllItemsAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ListItem>> GetById(int id)
        {
            var item = await _service.GetItemByIdAsync(id);
            if (item == null) return NotFound(new { message = "Желание не найдено" });
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ListItem>> Create([FromBody] CreateItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Description))
                return BadRequest(new { message = "Описание не может быть пустым" });

            var createdItem = await _service.CreateItemAsync(request.Description);
            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ListItem>> Update(int id, [FromBody] UpdateItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Description))
                return BadRequest(new { message = "Описание не может быть пустым" });

            var updatedItem = await _service.UpdateItemAsync(id, request.Description);
            if (updatedItem == null) return NotFound(new { message = "Желание не найдено" });

            return Ok(updatedItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteItemAsync(id);
            if (!result) return NotFound(new { message = "Желание не найдено" });
            return NoContent();
        }
    }

    public class CreateItemRequest
    {
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateItemRequest
    {
        public string Description { get; set; } = string.Empty;
    }
}