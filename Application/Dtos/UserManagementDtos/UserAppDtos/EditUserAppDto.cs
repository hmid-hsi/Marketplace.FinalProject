namespace Application.Dtos.UserManagementDtos.UserAppDtos
{
    public class EditUserAppDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string CellPhone { get; set; }
        public string? PhoneNumber { get; set; }
        public string Email { get; set; }
        public string? Location { get; set; }
    }
}
