using System;
using System.Web;

namespace CinemaSpark.HelperMethods
{
    
    public static class VideoHelper
    {
        public static string? GetYouTubeEmbedUrl(string? regularUrl)
        {
            if (string.IsNullOrEmpty(regularUrl)) return null;
            try
            {
                if (!regularUrl.StartsWith("http://") && !regularUrl.StartsWith("https://"))
                    regularUrl = "https://" + regularUrl;
                var uri = new Uri(regularUrl);
                var videoId = HttpUtility.ParseQueryString(uri.Query).Get("v");
                if (!string.IsNullOrEmpty(videoId))
                    return $"https://www.youtube.com/embed/{videoId}";
                if (uri.Host == "youtu.be" && uri.Segments.Length > 1)
                {
                    videoId = uri.Segments[1];
                    return $"https://www.youtube.com/embed/{videoId}";
                }
            }
            catch (Exception) 
            {
                return regularUrl;
            }
            return regularUrl;
        }
    }
}
