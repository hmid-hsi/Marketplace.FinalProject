using Domain.Aggregates.ProductAggregates;
using Domain.Frameworks.Abstracts;
using Microsoft.AspNetCore.Identity;

namespace Domain.Aggregates.UserManagementAggregates
{
    public class User : IdentityUser, ICreatedEntity, ISoftDeletedEntity, IDbSetEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CellPhone { get; set; }
        public bool CellPhoneConfirmed { get; set; }
        public string? Location { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DateSoftDeletedLatin { get; set; } = DateTime.MinValue;
        public string? DateSoftDeletedPersian { get; set; }
        public DateTime DateCreatedLatin { get; set; } = DateTime.MinValue;
        public string? DateCreatedPersian { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}

