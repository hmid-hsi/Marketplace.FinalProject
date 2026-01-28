using System.ComponentModel;

namespace Domain.Enums.InfrastructureEnums
{
    public enum PurchaseState : byte
    {
        [Description("ثبت شده")]
        Added = 0,

        [Description("در حال پردازش")]
        InProcessing = 5,

        [Description("موفق")]
        Success = 10,

        [Description("ناموفق")]
        Failed = 15,

        [Description("پایان پردازش")]
        Finish = 20,
    }
}
