namespace Application.Dtos.FindingDtos.FindingTypeAppDtos
{
    public class PutFindingTypeResultAppDto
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
