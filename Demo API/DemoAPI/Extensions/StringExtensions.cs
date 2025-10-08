namespace DemoAPI.Extensions;

internal static class StringExtensions
{
    /// <summary>
    /// Removes the <c>Async</c> suffix from a string, if present.
    /// </summary>
    /// <remarks>
    /// This extension method is useful when manipulating a an asynchronous method or function name.
    /// </remarks>
    /// <param name="value">The string value to remove the <c>Async</c> suffix from.</param>
    /// <returns>The value with the <c>Async</c> suffix removed, if it was present.</returns>
    public static string RemoveAsyncSuffix(this string value)
    {
        const string AsyncSuffix = @"Async";

        var lengthAsyncSuffix = AsyncSuffix.Length;

        if (value.EndsWith(AsyncSuffix, StringComparison.Ordinal) && value.Length > lengthAsyncSuffix)
        {
            value = value[..^lengthAsyncSuffix];
        }

        return value;
    }
}
