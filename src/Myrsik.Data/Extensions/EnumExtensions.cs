using System;
using System.Reflection;
using System.ComponentModel;

namespace Myrsik.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum enumeration)
        {
            FieldInfo fieldInfo = enumeration.GetType().GetField(enumeration.ToString());

            DescriptionAttribute[] attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;
            
            return enumeration.ToString();
        }
    }
}
