namespace Library
{
    public static class StringHelper
    {
        public static bool IsNotNullOrWhiteSpaceOrEmpty(this string text)
        {
            return !string.IsNullOrEmpty(text) && !string.IsNullOrWhiteSpace(text);
        }

        public static bool IsNullOrWhiteSpaceOrEmpty(this string text)
        {
            return string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(text);
        }
    }
}