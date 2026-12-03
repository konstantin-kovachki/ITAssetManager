using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public static class ApplicationConstants
    {
        // ----- Display formats -----
        public const string DateFormat = "dd.MM.yyyy";

        // ----- Pagination -----
        public const int DefaultPageSize = 6;

        // ----- Roles -----
        public const string AdministratorRoleName = "Administrator";
        public const string UserRoleName = "User";

        // ----- Areas -----
        public const string AdminAreaName = "Admin";

        // ----- TempData keys for user notifications -----
        public const string SuccessMessageKey = "SuccessMessage";
        public const string ErrorMessageKey = "ErrorMessage";
        public const string WarningMessageKey = "WarningMessage";
    }
}
