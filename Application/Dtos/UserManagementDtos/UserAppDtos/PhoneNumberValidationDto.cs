using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.UserManagementDtos.UserAppDtos
{
    public class PhoneNumberValidationDto
    {
        #region [- User -]
        public IdentityUser User { get; set; }
        #endregion

        #region [- PhoneNumber -]
        [Required]
        public string PhoneNumber { get; set; }
        #endregion
    }
}
