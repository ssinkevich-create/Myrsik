using System;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Myrsik.Extensions
{
    public static class TempDataExtensions
    {
        private static readonly String SuccessMessage = "SuccessMessage";
        private static readonly String ErrorMessage = "ErrorMessage";
        private static readonly String WarningMessage = "WarningMessage";


        public static void SetSuccessMessage(this ITempDataDictionary tempData, string message)
        {
            tempData[SuccessMessage] = message;
        }
        public static void SetSuccessMessage(this ITempDataDictionary tempData, string entityName, string message)
        {
            tempData[SuccessMessage] = $"<b>{entityName}</b> {message}";
        }

        public static String GetSuccessMessage(this ITempDataDictionary tempData)
        {
            return tempData[SuccessMessage] as string;
        }

        public static void SetWarningMessage(this ITempDataDictionary tempData, string message)
        {
            tempData[WarningMessage] = message;
        }

        public static String GetWarningMessage(this ITempDataDictionary tempData)
        {
            return tempData[WarningMessage] as string;
        }

        public static void SetErrorMessage(this ITempDataDictionary tempData, string message)
        {
            tempData[ErrorMessage] = message;
        }

        public static String GetErrorMessage(this ITempDataDictionary tempData)
        {
            return tempData[ErrorMessage] as string;
        }
    }
}
