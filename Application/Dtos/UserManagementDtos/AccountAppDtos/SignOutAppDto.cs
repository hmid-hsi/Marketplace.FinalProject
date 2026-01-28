using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Application.Dtos.UserManagementDtos.AccountAppDtos
{
    public class SignOutAppDto
    {
        #region [- UserId -]
        [Required]
        public string UserId { get; set; }
        #endregion

        #region [- HttpContext -]
        [Required]
        public HttpContext HttpContext { get; set; }
        #endregion
    }
}
