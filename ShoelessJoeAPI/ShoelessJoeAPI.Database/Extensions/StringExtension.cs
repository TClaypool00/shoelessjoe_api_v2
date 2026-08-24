using System.Text.RegularExpressions;

namespace ShoelessJoeAPI.DataAccess.Extensions
{
    /// <summary>
    /// Extension methods for string manipulation.
    /// </summary>
    public static class StringExtension
    {
        #region Public Methods
        public static string SplitCamelCase(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            string pattern = "(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])|(?<=[0-9])(?=[A-Z])|(?<=[A-Za-z])(?=[0-9])";
            return Regex.Replace(value, pattern, " ");
        }

        public static string NormalizeForComparison(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value.Trim().ToLower();
        }
        #endregion
    }
}
