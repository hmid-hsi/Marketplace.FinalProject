namespace Application.Dtos.FindingDtos.FindingTypeAppDtos
{
    public class PostFindingTypeResultAppDto
    {
        #region [- Title -]
        public string Title { get; set; }
        #endregion

        #region [- ParentId -]
        public int? ParentId { get; set; }
        #endregion

        #region [- Description -]
        public string Description { get; set; }
        #endregion
    }
}
