using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.UserManagementDtos.AccountAppDtos
{
    public class SignInAppDto
    {
        #region [- UserName -]
        [Required]
        public string UserName { get; set; }
        #endregion

        #region [- Password -]
        [Required]
        public string Password { get; set; }
        #endregion

        #region [- RememberMe -]
        public bool RememberMe { get; set; }
        #endregion
    }
}
