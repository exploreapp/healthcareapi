using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public CommentController(UserManager<User> userManager, IConfiguration config, ApplicationDbContext context)
        {
            _userManager = userManager;
            _config = config;
            _context = context;
      
        }

        // GET: api/comments
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetComments()
        {
            var comments = await _context.Comments
                .Where(c => c.ParentCommentId == null)
                .Include(c => c.User)
                .Include(c => c.Likes)
                .Include(c => c.Replies)
                    .ThenInclude(r => r.User)
                .Include(c => c.Replies)
                    .ThenInclude(r => r.Likes)
                .ToListAsync();

            var commentDtos = comments.Select(c => MapToDto(c)).ToList();
            return Ok(commentDtos);
        }

        private CommentDto MapToDto(Comment comment)
        {
            return new CommentDto
            {
                CommentId = comment.CommentId,
                UserId = comment.UserId,
                UserName = comment.User.UserName,
                Content = comment.Content,
                Rating = comment.Rating,
                LikesCount = comment.Likes.Count,
                CreatedAt = comment.CreatedAt,
                Replies = comment.Replies.Select(r => MapToDto(r)).ToList()
            };
        }

        // POST: api/comments
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CommentDto>> PostComment(string userId, string content, int? parentId = null, int? rating = null)
        {
            var comment = new Comment
            {
                UserId = userId,
                Content = content,
                ParentCommentId = parentId,
                Rating = parentId == null ? rating : null
            };
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new CommentDto
            {
                CommentId = comment.CommentId,
                UserId = comment.UserId,
                UserName = (await _context.Users.FindAsync(userId))!.UserName,
                Content = comment.Content,
                Rating = comment.Rating,
                LikesCount = 0,
                CreatedAt = comment.CreatedAt,
                Replies = new List<CommentDto>()
            });
        }

        // POST: api/comments/like
        [Authorize]
        [HttpPost("like")]
        public async Task<IActionResult> LikeComment(int commentId, string userId)
        {
            var existing = await _context.CommentLikes.FirstOrDefaultAsync(cl => cl.CommentId == commentId && cl.UserId == userId);
            if (existing != null)
            {
                _context.CommentLikes.Remove(existing); // toggle like
            }
            else
            {
                _context.CommentLikes.Add(new CommentLike { CommentId = commentId, UserId = userId });
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/comments/{id} (edit content and rating)
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> EditComment(int id, string userId, string newContent, int? newRating = null)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound("Comment not found");
            if (comment.UserId != userId) return BadRequest("Not authorized");

            comment.Content = newContent;
            if (comment.ParentCommentId == null && newRating.HasValue)
            {
                if (newRating.Value < 1 || newRating.Value > 5)
                    return BadRequest("Rating must be 1-5");
                comment.Rating = newRating.Value;
            }
            comment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok("Comment updated");
        }

        // DELETE: api/comments/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id, string userId)
        {
            var comment = await _context.Comments
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.CommentId == id);
            if (comment == null) return NotFound("Comment not found");
            if (comment.UserId != userId) return BadRequest("Not authorized");

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return Ok("Comment deleted");
        }


    }
}

