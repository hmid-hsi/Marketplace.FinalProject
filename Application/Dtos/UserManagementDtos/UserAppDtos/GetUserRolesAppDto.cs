namespace Application.Dtos.UserManagementDtos.UserAppDtos
{
    public class GetUserRolesAppDto
    {
        #region [- UserId -]
        public string UserId { get; set; }
        #endregion

        #region [- UserRoles -]
        public IList<string> UserRoles { get; set; }
        #endregion
    }
}
