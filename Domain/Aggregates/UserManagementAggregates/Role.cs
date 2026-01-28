using Domain.Frameworks.Abstracts;
using Microsoft.AspNetCore.Identity;

namespace Domain.Aggregates.UserManagementAggregates
{
    public class Role : IdentityRole, IDbSetEntity
    {

    }
}
