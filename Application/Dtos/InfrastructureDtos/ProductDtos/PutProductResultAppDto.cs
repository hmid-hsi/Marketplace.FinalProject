using System.ComponentModel.DataAnnotations;
using Domain.Aggregates.ProductAggregates;
using Domain.Enums.InfrastructureEnums;

namespace Application.Dtos.InfrastructureDtos.ProductDtos
{
    public class PutProductResultAppDto
    {
        #region [- Id -]
        [Required]
        public int Id { get; set; }
        #endregion

        #region [- Title -]
        public string Title { get; set; }
        #endregion

        #region [- Category -]
        public Category CategoryTitle { get; set; }
        #endregion

        #region [- UnitPrice -]
        public decimal UnitPrice { get; set; }
        #endregion

        #region [- Description -]
        public string Description { get; set; }
        #endregion

        #region [- Quantity -]
        public int Quantity { get; set; }
        #endregion

        #region [- Rate -]
        public float Rate { get; set; }
        #endregion

        #region [- Comments -]
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        #endregion
    }
}
