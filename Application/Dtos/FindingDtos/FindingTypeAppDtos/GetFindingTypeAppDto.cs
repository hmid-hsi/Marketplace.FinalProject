namespace Application.Dtos.FindingDtos.FindingTypeAppDtos
{
    public class GetFindingTypeAppDto
    {
        #region [- Id -]
        public int Id { get; set; }
        #endregion

        #region [- Title -]
        public string Title { get; set; }
        #endregion

        #region [- ParentId -]
        public int? ParentId { get; set; }
        #endregion

        #region [- Path -]
        public string Path { get; set; }
        #endregion

        #region [- Description -]
        public string Description { get; set; }
        #endregion
    }
}
