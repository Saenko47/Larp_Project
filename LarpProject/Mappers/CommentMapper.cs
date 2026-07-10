using LarpProject.DTOs;
using LarpProject.Models;
using System.Linq.Expressions;

namespace LarpProject.Mappers
{
    public static class CommentMapper
    {
        public static Expression<Func<Comment, CommentDTO>> ToCommentDTO => comment => new CommentDTO
        {
            Id = comment.Id,
            PersonId = comment.PersonId,
            TextOfComment = comment.TextOfComment,
            Likes = comment.Likes,
            Dislikes = comment.Dislikes,

            PersonName = comment.Person.Nickname

        }; 

    }
}
