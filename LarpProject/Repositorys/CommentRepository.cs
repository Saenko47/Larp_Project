using LarpProject.Data;
using LarpProject.DTOs;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Requests.RedactRequest;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;
using LarpProject.Mappers;
using System.Reflection.Metadata.Ecma335;

namespace LarpProject.Repositorys
{
    public class CommentRepository
    {
        private readonly ApplicationDBContext context;

        public CommentRepository(ApplicationDBContext context)
        {
            this.context = context;
        }


        public async Task<List<CommentDTO>> GetComments(int mediaId,PageQuerry pq) 
        {
            return await context.Comments
                .Where(c => c.MediaId == mediaId)
         .Select(CommentMapper.ToCommentDTO) // Передаем Expression напрямую в Select
         .DoPagination(pq)
         .ToListAsync();

        }
        public async Task LeaveComment(CommentCreateRequest req)  
        {
            if (string.IsNullOrEmpty(req.Text)) throw new Exception("Theres no text in comment");

            var newComment = new Comment { MediaId = req.MediaId, PersonId = req.PersonId, TextOfComment = req.Text };

            context.Comments.Add(newComment);

            await context.SaveChangesAsync();
        }

        public async Task RedactComment(RedactCommentRequest req) 
        { 
        if(string.IsNullOrEmpty(req.CommentText)) throw new Exception("Theres no text in comment");

            var linkToComment = await context.Comments.FirstOrDefaultAsync(c => c.Id == req.CommentId);
            if(linkToComment == null) throw new Exception("Theres no such comment");

            linkToComment.TextOfComment = req.CommentText;
            linkToComment.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
        }

        public async Task DeleteComment(int commentId) 
        { 
        var comment = await context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (comment == null) throw new Exception("theres no such comment");
            context.Comments.Remove(comment);

            await context.SaveChangesAsync();
        }

        public async Task LikeComment(int commentId) 
        {
            var comment = await context.Comments.FirstOrDefaultAsync(c => c.Id == commentId) ?? throw new Exception("Theres no such comment");

            comment.Likes++;
            await context.SaveChangesAsync();
        }

        public async Task DislikeComment(int commentId) 
        {
            var comment = await context.Comments.FirstOrDefaultAsync(c => c.Id == commentId) ?? throw new Exception("Theres no such comment");

            comment.Dislikes++;
            await context.SaveChangesAsync();
        }

    }
}
