using Application.Dtos.UserManagementDtos.UserAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Domain.Aggregates.UserManagementAggregates;
using Microsoft.IdentityModel.Tokens;
using PublicTools.Resources;

namespace Application.Services.UserManagementServices
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        #region [- ctor -]
        public UserService(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        #endregion

        #region [ - Register - ]
        public async Task<IResponse<object>> Register(RegisterUserAppDto model)
        {
            var normalizedUserName = model.UserName.Trim();

            var existingUser = await _userManager.FindByNameAsync(normalizedUserName);
            if (existingUser != null)
            {
                return new Response<object>("Username already exists");
            }

            if (!string.IsNullOrEmpty(model.Email))
            {
                var emailExists = await _userManager.FindByEmailAsync(model.Email);
                if (emailExists != null)
                {
                    return new Response<object>("Email already exists");
                }
            }

            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = normalizedUserName,
                Location = model.Location,
                Email = model.Email,
                CellPhone = model.CellPhone,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var error = result.Errors.First().Description;
                return new Response<object>(error);
            }

            return new Response<object>(
                result: null,
                isSuccessful: true,
                message: "User registered successfully",
                errorMessage: null,
                httStatusCode: HttpStatusCode.OK
            );
        } 
        #endregion

        #region [- Edit() -]
        public async Task<IResponse<object>> Edit(EditUserAppDto model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return new Response<object>("User is null");
            user.UserName = model.UserName;
            user.Email = model.Email;
            await _userManager.UpdateAsync(user);
            return new Response<object>(new RegisterUserResultAppDto() { UserName = user.UserName!, Email = user.Email! });
        }
        #endregion

        #region [- EditUserRoles() -]
        public async Task<IResponse<object>> EditUserRoles(EditUserRolesAppDto model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return new Response<object>("User is null");
            var currentRoles = await _userManager.GetRolesAsync(user);
            var roles = _roleManager.Roles.ToList();
            foreach (var item in currentRoles)
            {
                if (roles.All(c => c.Id != item.ToString()))
                {
                    await _userManager.RemoveFromRoleAsync(user, item);
                }
            }
            foreach (var item in roles)
            {
                var isInRole = await _userManager.IsInRoleAsync(user, item.Id);
                if (!isInRole)
                {
                    await _userManager.AddToRoleAsync(user, item.Name!);
                }
            }
            return new Response<object>(new GetUserRolesAppDto() { UserId = user.Id, UserRoles = await _userManager.GetRolesAsync(user) });
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<object>> Delete(UserIdentificationAppDto model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return new Response<object>("User is not valid or not created before");
            var result = await _userManager.DeleteAsync(user);
            return !result.Succeeded ?
                new Response<object>(new RegisterUserResultAppDto() { UserName = user.UserName! }, false, string.Empty, "Fail Delete", HttpStatusCode.Ambiguous) :
                new Response<object>(new RegisterUserResultAppDto() { UserName = user.UserName! }, true, "User is Deleted.", string.Empty, HttpStatusCode.OK);

        }
        #endregion

        #region [- Find() -]
        public async Task<IResponse<GetUserAppDto>> Find(UserIdentificationAppDto model)
        {
            User? user;
            if (!model.UserId.IsNullOrEmpty())
            {
                user = await _userManager.FindByIdAsync(model.UserId);
            }
            else
            {
                user = await _userManager.FindByNameAsync(model.UserName);
            }
            return user == null ? new Response<GetUserAppDto>("User is not valid or not created before") :
                new Response<GetUserAppDto>(new GetUserAppDto()
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    CellPhone = user.CellPhone,
                    PhoneNumber = user.PhoneNumber,
                    Email = user.Email,
                    Location = user.Location
                }
                );
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<List<GetUserAppDto>>> GetAll()
        {
            var users = await _userManager.Users.ToListAsync();
            var getUserAppDtos = new List<GetUserAppDto>();
            getUserAppDtos.AddRange(users.Select(user => new GetUserAppDto()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                CellPhone = user.CellPhone,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email!,
                Location = user.Location!
            }));
            return new Response<List<GetUserAppDto>>(getUserAppDtos);
        }
        #endregion

        #region [- GetUserRoles() -]
        public async Task<IResponse<GetUserRolesAppDto>> GetUserRoles(UserIdentificationAppDto model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return new Response<GetUserRolesAppDto>("User is null");
            var roles = await _userManager.GetRolesAsync(user);
            return new Response<GetUserRolesAppDto>(new GetUserRolesAppDto() { UserId = user.Id, UserRoles = roles });
        }
        #endregion

    }
}
