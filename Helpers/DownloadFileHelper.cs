
using System;
using System.IO;
using System.Web;

namespace Hindustancopperlimited.Helpers
{
    public class DownloadFileHelper
    {
        public static string GetFileDetails(
            HttpServerUtilityBase server,
            string fileUrl,
            Uri currentUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileUrl) ||
                    currentUrl == null)
                    return null;

                Uri uri;

                if (!Uri.TryCreate(currentUrl, fileUrl, out uri))
                    return null;

                // Only process files from the current website.
                if (!uri.Host.Equals(
                    currentUrl.Host,
                    StringComparison.OrdinalIgnoreCase))
                    return null;

                if (uri.Scheme != Uri.UriSchemeHttp &&
                    uri.Scheme != Uri.UriSchemeHttps)
                    return null;

                string extension = Path.GetExtension(uri.AbsolutePath)
                    .TrimStart('.')
                    .ToUpperInvariant();

                string[] allowedExtensions =
                {
                    "PDF", "DOC", "DOCX",
                    "XLS", "XLSX", "ZIP"
                };

                if (Array.IndexOf(
                    allowedExtensions, extension) < 0)
                    return null;

                string virtualPath =
                    "~" + Uri.UnescapeDataString(uri.AbsolutePath);

                string applicationRoot =
                    Path.GetFullPath(server.MapPath("~/"));

                string physicalPath =
                    Path.GetFullPath(server.MapPath(virtualPath));

                string rootWithSeparator =
                    applicationRoot.TrimEnd(
                        Path.DirectorySeparatorChar,
                        Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                if (!physicalPath.StartsWith(
                    rootWithSeparator,
                    StringComparison.OrdinalIgnoreCase))
                    return null;

                if (!File.Exists(physicalPath))
                    return null;

                FileInfo file = new FileInfo(physicalPath);

                long bytes = file.Length;

                string size;

                if (bytes >= 1048576)
                {
                    size = (bytes / 1048576.0)
                        .ToString("0.##") + " MB";
                }
                else
                {
                    size = Math.Max(
                        1,
                        (long)Math.Ceiling(bytes / 1024.0)
                    ) + " KB";
                }

                return extension + ", " + size;
            }
            catch
            {
                return null;
            }
        }
    }
}
