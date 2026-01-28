using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.InfrastructureDtos.ProductDtos
{
    public class DeleteProductAppDto
    {
        #region [- Id -]
        [Required]
        public int Id { get; set; }
        #endregion
    }
}
