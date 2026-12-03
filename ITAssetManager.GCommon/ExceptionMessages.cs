using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public static class ExceptionMessages
    {
        public const string EntityNotFoundMessage = "{0} with id {1} was not found.";
        public const string EntityPersistFailureMessage = "Saving {0} to the database failed.";

        public const string RoleSeedingFailedMessage = "Seeding of role \"{0}\" failed.";
        public const string AdminEmailMissingMessage = "Admin email is missing from configuration (UserSeed:AdminEmail).";
        public const string AdminPasswordMissingMessage = "Admin password is missing from configuration (UserSeed:AdminPassword).";
        public const string AdminSeedingFailedMessage = "Seeding of the administrator account failed.";
    }
}
