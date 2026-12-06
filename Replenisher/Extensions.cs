using System;

namespace Replenisher
{
    internal static class Extensions
    {
        /// <summary>首字母大写；空串返回原值（原版对空串会抛 ArgumentException）。</summary>
        public static string FirstCharToUpper(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input ?? string.Empty;
            }
            return char.ToUpperInvariant(input[0]) + input.Substring(1);
        }
    }
}
