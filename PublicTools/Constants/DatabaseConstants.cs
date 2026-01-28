using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTools.Constants
{
    public class DatabaseConstants
    {
        #region [- Schemas -]
        public static class Schemas
        {
            public const string Infrastructure = "Infrastructure";
            public const string UserManagement = "UserManagement";
            public const string Finding = "Finding";
        }
        #endregion

        #region [- CheckConstraints -]

        public static class CheckConstraints
        {
            public enum ReturnValueTypes
            {
                ScriptTitle = 1,
                ScriptCode = 2,
            }

            #region [- SetOnlyNumericalCheckConstraint() -]
            public static string SetOnlyNumericalCheckConstraint(string propertyTitle, ReturnValueTypes returnValueTypes)
            {
                return returnValueTypes switch
                {
                    (ReturnValueTypes)1 => $"Check_{propertyTitle}_OnlyNumerical",
                    (ReturnValueTypes)2 => $"{propertyTitle} NOT LIKE '%[^0-9]%'",
                    _ => string.Empty,
                };
            }
            #endregion

            #region [- SetDigitsLimitCheckConstraint() -]
            public static string SetDigitsLimitCheckConstraint(string propertyTitle, int digitLimit, ReturnValueTypes returnValueTypes)
            {
                var script = new StringBuilder();
                while (digitLimit != 0)
                {
                    script.Append("[0-9]");
                    digitLimit -= digitLimit;
                }
                return returnValueTypes switch
                {
                    (ReturnValueTypes)1 => $"Check_{propertyTitle}_DigitsLimit",
                    (ReturnValueTypes)2 => $"{propertyTitle}  LIKE '{script}'",
                    _ => string.Empty,
                };
            }
            #endregion
        }
        #endregion
        #region [ - DefaultRoles - ]
        public static class DefaultRoles
        {
            public const string GodAdminId = "1";
            public const string GodAdminName = "GodAdmin";
            public const string GodAdminNormalizedName = "GODADMIN";
            public const string GodAdminConcurrencyStamp = "c1a2b3d4";

            public const string SupportId = "2";
            public const string SupportName = "Support";
            public const string SupportNormalizedName = "SUPPORT";
            public const string SupportConcurrencyStamp = "e5f6g7h8";

            public const string ManagerId = "3";
            public const string ManagerName = "Manager";
            public const string ManagerNormalizedName = "MANAGER";
            public const string ManagerConcurrencyStamp = "i9j0k1l2";

            public const string CustomerId = "4";
            public const string CustomerName = "Customer";
            public const string CustomerNormalizedName = "CUSTOMER";
            public const string CustomerConcurrencyStamp = "m3n4o5p6";
        }
        #endregion
        #region [- GodAdminUsers -]
        public static class GodAdminUsers
        {
            #region [- Hosseini -]

            public static readonly string HosseiniUserId = "AE51EE29-26CF-4FA7-82E2-4C8E81B71411";
            public static readonly string HosseiniFirstName = "Hamid";
            public static readonly string HosseiniLastName = "Hosseini";
            public static readonly string HosseiniUserName = "Hmid_hsi";
            public static readonly string HosseiniEmail = "hamidhos1381@gmail.com";   
            public static readonly string HosseiniPasswordHash = "AQAAAAEAACcQAAAAEJlr4E32jT8jJ3p1LTZ8kFKb+H4CPbKBa42nOXp1z4s7VXG1H0==\r\n";
            public static readonly string HosseiniCellphone = "09909060780";
            #endregion
        }
        #endregion
    }
}
