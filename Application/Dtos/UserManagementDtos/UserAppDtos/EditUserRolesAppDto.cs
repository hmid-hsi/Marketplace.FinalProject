using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.UserManagementDtos.UserAppDtos
{
    public class EditUserRolesAppDto
    {
        #region [- UserId -]
        [Required]
        public string UserId { get; set; }
        #endregion

        #region [- Roles -]
        [Required]
        public IList<string> UserRoles { get; set; }

        #endregion
    }
}
