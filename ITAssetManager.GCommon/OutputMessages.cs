using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public static class OutputMessages
    {
        public static class Common
        {
            public const string RequiredMessage = "{0} is required.";
            public const string LengthMessage = "{0} must be between {2} and {1} characters.";
            public const string MaxLengthMessage = "{0} cannot be longer than {1} characters.";
            public const string UnexpectedErrorMessage = "Something went wrong. Please try again later.";
        }

        public static class Asset
        {
            public const string PriceRangeMessage = "Purchase price must be between {1} and {2}.";
            public const string PurchaseDateInFutureMessage = "Purchase date cannot be in the future.";
            public const string SerialNumberExistsMessage = "An asset with serial number \"{0}\" already exists.";
            public const string NotFoundMessage = "The requested asset was not found.";

            public const string CreatedMessage = "Asset \"{0}\" was created successfully.";
            public const string EditedMessage = "Asset \"{0}\" was updated successfully.";
            public const string DeletedMessage = "Asset \"{0}\" was deleted.";
            public const string RestoredMessage = "Asset \"{0}\" was restored.";

            public const string InUseSetAutomaticallyMessage = "\"In use\" is set automatically when the asset is assigned to an employee.";
            public const string AssignedAssetStatusLockedMessage = "This asset is assigned to an employee. Return it before changing its status.";
            public const string AssignedAssetCannotBeDeletedMessage = "This asset is assigned to an employee. Return it before deleting it.";
        }

        public static class Category
        {
            public const string NotFoundMessage = "The requested category was not found.";
        }

        public static class Department
        {
            public const string NotFoundMessage = "The requested department was not found.";
        }

        public static class Employee
        {
            public const string NotFoundMessage = "The requested employee was not found.";
            public const string EmailExistsMessage = "An employee with email \"{0}\" already exists.";
            public const string InvalidDepartmentMessage = "Please choose a valid department.";
            public const string UserAlreadyLinkedMessage = "This login account is already linked to another employee.";
            public const string HasAssetsCannotDeleteMessage = "This employee still has assets. Return them before deleting the employee.";

            public const string CreatedMessage = "Employee \"{0}\" was created successfully.";
            public const string EditedMessage = "Employee \"{0}\" was updated successfully.";
            public const string DeletedMessage = "The employee was deleted.";
            public const string RestoredMessage = "The employee was restored.";
        }

        public static class Assignment
        {
            public const string NotFoundMessage = "The requested assignment was not found.";
            public const string AssetNotAvailableMessage = "This asset is not available. Only assets \"In storage\" can be assigned.";
            public const string EmployeeNotFoundMessage = "Please choose a valid employee.";
            public const string AlreadyReturnedMessage = "This asset has already been returned.";
            public const string ChangedMeanwhileMessage = "Someone else changed this asset at the same moment. Please try again.";

            public const string AssignedMessage = "The asset was assigned successfully.";
            public const string ReturnedMessage = "The asset was returned to storage.";
        }

        public static class User
        {
            public const string NotFoundMessage = "The requested user was not found.";
            public const string CannotChangeYourselfMessage = "You can't change your own role or delete your own account.";
            public const string OperationFailedMessage = "The operation failed. Please try again.";

            public const string AdminGrantedMessage = "{0} is now an administrator.";
            public const string AdminRemovedMessage = "{0} is no longer an administrator.";
            public const string DeletedMessage = "The user {0} was deleted.";
        }
    }
}
