using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.FindingDtos.FindingTypeAppDtos
{
    public class DeleteFindingTypeAppDto
    {
        #region [- Id -]
        [Required]
        public int Id { get; set; }
        #endregion

        #region [- Title -]
        public string Title { get; set; }
        #endregion

    }
}
