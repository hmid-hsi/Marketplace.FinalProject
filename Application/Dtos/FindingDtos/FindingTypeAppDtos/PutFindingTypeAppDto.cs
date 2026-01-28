using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.FindingDtos.FindingTypeAppDtos
{
    public class PutFindingTypeAppDto
    {
        #region [- Id -]
        [Required]
        public int Id { get; set; }
        #endregion

        #region [- Title -]
        [Required]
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
