using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public static class ViewModelValidation
    {
        public static class Asset
        {
            public const int NameMinLength = 2;
            public const int SerialNumberMinLength = 3;
            public const int DescriptionMinLength = 5;

            public const string PriceMinValue = "0.01";
            public const string PriceMaxValue = "1000000";
        }

        public static class Employee
        {
            public const int FirstNameMinLength = 2;
            public const int LastNameMinLength = 2;
            public const int JobTitleMinLength = 2;
        }

        public static class Category
        {
            public const int NameMinLength = 2;
        }

        public static class Department
        {
            public const int NameMinLength = 2;
        }

        public static class Assignment
        {
            public const int NotesMinLength = 3;
        }
    }
}
