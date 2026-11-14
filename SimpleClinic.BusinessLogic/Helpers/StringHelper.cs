namespace SimpleClinic.BusinessLogic.Helpers
{
    internal static class StringHelper
    {
        public static string? NormalizeSpaces(this string? input)
        {
            return string.IsNullOrWhiteSpace(input) ?
                null :
                string.Join(" ", input.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}