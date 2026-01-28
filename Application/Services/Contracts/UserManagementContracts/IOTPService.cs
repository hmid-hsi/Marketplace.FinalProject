using Domain.Enums.UserManagementEnums;

namespace Application.Services.Contracts.UserManagementContracts
{
    public interface IOtpService
    {
        Task<IResponse<int>> SendCode(int userId, long mobileNumber, ActivityType activityType, string extraData = null, int pinLenth = 4);
        Task<IResponse<int>> SendCodeViaEmail(int userId, string mail, ActivityType activityType, string ExtraData = null, int pinLenth = 6);
        Task<IResponse<bool>> ReSendCode(int verificationId);
        Task<IResponse<bool>> ReSendCodeViaEmail(int verificationId);
        Task<IResponse<object>> VerifyCode(int verificationId, string pinCode);
    }
}
