namespace CallQuality.Utilities;

public static class RubixLink
{
    public static string? GetUrl(IConfiguration configuration, string? site)
    {
        if (site is not ("DC" or "IND") ||
            !Uri.TryCreate(configuration[$"RubixURLs:{site}"], UriKind.Absolute, out var url) ||
            url.Scheme is not ("https" or "http") || string.IsNullOrEmpty(url.Host))
        {
            return null;
        }

        return url.AbsoluteUri;
    }
}
