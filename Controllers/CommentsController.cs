using Microsoft.AspNetCore.Mvc;
using WishList_Backend.Models;
using WishList_Backend.Services;

namespace WishList_Backend.Controllers
{
    [ApiController]
    [Route("api/items/{itemId}/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET: api/items/1/comments
        [HttpGet]
        public async Task<ActionResult<List<Comment>>> GetComments(int itemId)
        {
            var comments = await _commentService.GetCommentsByItemIdAsync(itemId);
            return Ok(comments);
        }

        // POST: api/items/1/comments
        [HttpPost]
        public async Task<ActionResult<Comment>> AddComment(int itemId, [FromBody] AddCommentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { message = "Текст комментария не может быть пустым" });

            try
            {
                var comment = await _commentService.AddCommentAsync(itemId, request.Text);
                return CreatedAtAction(nameof(GetComments), new { itemId = itemId }, comment);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/items/1/comments/5
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(int itemId, int commentId)
        {
            var result = await _commentService.DeleteCommentAsync(commentId);
            if (!result) return NotFound(new { message = "Комментарий не найден" });
            return NoContent();
        }
    }

    public class AddCommentRequest
    {
        public string Text { get; set; } = string.Empty;
    }
}