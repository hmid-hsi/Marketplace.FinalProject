using System.ComponentModel;

namespace Domain.Enums.UserManagementEnums
{
    public enum ActivityType : byte
    {
        [Description("Register")]
        Register = 1,

        [Description("Login")]
        Login = 2,

        [Description("Logout")]
        Logout = 3,

        [Description("RefreshToken")]
        RefreshToken = 4,

        [Description("RecoverPassword")]
        RecoverPassword = 5,

        [Description("UpdatePassword")]
        UpdatePassword = 6,

        [Description("UpdateProfile")]
        UpdateProfile = 7,


        [Description("تایید ایمیل")]
        VerifyEmail = 20,

        [Description("تایید ایمیل")]
        VerifiedAuthentication = 21,

        [Description("ثبت سفارش")]
        AddOrder = 40,

        [Description("ویرایش سفارش")]
        UpdateOrder = 41,

        [Description("حذف سفارش")]
        DeleteOrder = 42,


        [Description("ثبت تراکنش بعد از تسویه")]
        AddTransactionAfterSettlement = 50,

        [Description("پردازش نتیجه فایل تسویه")]
        ProccessSettlementFileResponse = 50,

    }
}
