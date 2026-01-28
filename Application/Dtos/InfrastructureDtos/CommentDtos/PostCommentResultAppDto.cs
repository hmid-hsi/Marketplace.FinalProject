namespace Application.Dtos.InfrastructureDtos.CommentDtos
{
    public class PostCommentResultAppDto
    {
        #region [ - Id - ]
        public int Id { get; set; }
        #endregion

        #region [ - ProductId - ]
        public int ProductId { get; set; }
        #endregion

        #region [ - CommentValue - ]
        public string CommentValue { get; set; }
        #endregion

    }
}
