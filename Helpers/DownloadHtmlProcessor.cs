
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;

namespace Hindustancopperlimited.Helpers
{
    public class DownloadHtmlProcessor
    {
        public static string Process(
            string html,
            HttpContextBase context)
        {
            if (string.IsNullOrWhiteSpace(html) ||
                context == null ||
                context.Request == null)
                return html;

            return Regex.Replace(
                html,
                @"<a\b[^>]*\bhref\s*=\s*(['""])(.*?)\1[^>]*>.*?</a>",
                match =>
                {
                    // Avoid duplicate processing
                    if (match.Value.Contains(
                        "data-download-metadata"))
                        return match.Value;

                    string href = match.Groups[2].Value;

                    Uri fileUri;

                    if (!Uri.TryCreate(
                        context.Request.Url,
                        href,
                        out fileUri))
                        return match.Value;

                    if (!fileUri.Host.Equals(
                        context.Request.Url.Host,
                        StringComparison.OrdinalIgnoreCase))
                        return match.Value;

                    string ext =
                        Path.GetExtension(fileUri.AbsolutePath);

                    string[] allowed =
                    {
                        ".pdf", ".doc", ".docx",
                        ".xls", ".xlsx", ".zip"
                    };

                    if (Array.IndexOf(
                        allowed,
                        ext.ToLowerInvariant()) < 0)
                        return match.Value;

                    string details =
                        DownloadFileHelper.GetFileDetails(
                            context.Server,
                            fileUri.AbsolutePath,
                            context.Request.Url);

                    if (string.IsNullOrWhiteSpace(details))
                        return match.Value;

                    string updated = Regex.Replace(
                        match.Value,
                        @"</a>\s*$",
                        " (" + HttpUtility.HtmlEncode(details) +
                        ")</a>",
                        RegexOptions.IgnoreCase);

                    return Regex.Replace(
                        updated,
                        @"<a\b",
                        "<a data-download-metadata=\"added\"",
                        RegexOptions.IgnoreCase);
                },
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline
            );
        }
    }
}
