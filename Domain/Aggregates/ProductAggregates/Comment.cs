using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.ProductAggregates
{
    public class Comment : IDbSetEntity 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public string CommentValue { get; set; }
    }
}
