using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.InfrastructureDtos.CommentDtos
{
    public class DeleteCommentResultAppDto
    {
        #region [- Id -]
        [Required]
        public int Id { get; set; }
        #endregion
    }
}
