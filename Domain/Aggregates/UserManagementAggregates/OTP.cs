using Domain.Enums.UserManagementEnums;
using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.UserManagementAggregates
{
    public class Otp : IEntity<Guid>, ICreatedEntity, IDbSetEntity
    //IDbSetEntity
    {
        //Keys
        public Guid Id { get; set; }
        public UserRole MbssUserRole { get; set; }

        //Fields
        public string PinCode { get; set; }
        public string TargetCellphone { get; set; }
        public ActivityType ActivityType { get; set; }
        public TimeOnly ExpirationTime { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public bool IsUsed { get; set; }
        public TimeOnly UsedTime { get; set; }
        public DateOnly UsedDate { get; set; }
        public string? HashedExtraData { get; set; }
        public string? ExtraData { get; set; }
        public DateTime DateCreatedLatin { get; set; }
        public string DateCreatedPersian { get; set; }
    }
}
