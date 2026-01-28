using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.UserManagementDtos.UserAppDtos
{
    public class RegisterUserAppDto
    {
        #region [- FirstName -]
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100)]
        public string FirstName { get; set; } = null!;
        #endregion

        #region [- LastName -]
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100)]
        public string LastName { get; set; } = null!;
        #endregion

        #region [- UserName -]
        [Required(ErrorMessage = "UserName is required")]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$",
            ErrorMessage = "UserName contains invalid characters")]
        public string UserName { get; set; } = null!;
        #endregion

        #region [- Password -]
        [Required(ErrorMessage = "Password is required")]
        [StringLength(255, MinimumLength = 6,
            ErrorMessage = "Must be between 6 and 255 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        #endregion

        #region [- ConfirmPassword -]
        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
        #endregion

        #region [- CellPhone -]
        [Required(ErrorMessage = "CellPhone is required")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "Invalid cellphone format")]
        public string CellPhone { get; set; } = null!;
        #endregion

        #region [- Email -]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100)]
        public string? Email { get; set; }
        #endregion

        #region [- PhoneNumber -]
        [RegularExpression(@"^\+?\d{7,15}$",
            ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }
        #endregion

        #region [- Location -]
        [StringLength(200)]
        public string? Location { get; set; }
        #endregion

        #region [- DefaultRole -]
        public string DefaultRole => "Customer";
        #endregion
    }
}
