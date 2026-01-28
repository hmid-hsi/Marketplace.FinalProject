using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums.InfrastructureEnums;
using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.ProductAggregates
{
    public class Product : IDbSetEntity , ITitledEntity , IDescribedEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Title { get; set; }
        public Category CategoryTitle { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public float Rate { get; set; }
    }
}
