using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public static class EnumExtensions
    {
        public static string ToDisplayName(this Enum value)
        {
            MemberInfo? member = value
                .GetType()
                .GetMember(value.ToString())
                .FirstOrDefault();

            DisplayAttribute? display = member?.GetCustomAttribute<DisplayAttribute>();

            return display?.GetName() ?? value.ToString();
        }
    }
}
