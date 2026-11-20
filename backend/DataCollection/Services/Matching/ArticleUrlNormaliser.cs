namespace DataCollection.Services.Matching;

public static class ArticleUrlNormaliser
{
    public static string? Normalise(string? url)
    {
        if (url is null)
        {
            return null;
        }

        // Remove the query string (? and everything after it).
        int queryIndex = url.IndexOf('?');

        if (queryIndex >= 0)
        {
            url = url[..queryIndex];
        }

        // Remove URL schemes and www.
        url = url.Replace("https://", "");
        url = url.Replace("http://", "");
        url = url.Replace("www.", "");

        // Convert to lowercase.
        url = url.ToLowerInvariant();

        // Remove exactly one trailing slash.
        if (url.EndsWith('/'))
        {
            url = url[..^1];
        }

        return url;
    }
}
