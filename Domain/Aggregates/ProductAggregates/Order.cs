using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.ProductAggregates
{
    public class Order : IDbSetEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
