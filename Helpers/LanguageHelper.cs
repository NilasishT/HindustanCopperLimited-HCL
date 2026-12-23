
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;

namespace Hindustancopperlimited.Helpers
{
    public static class LanguageHelper
    {
        public static string DetectLanguage(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "hi";

            bool hasHindi = Regex.IsMatch(text, @"[\u0900-\u097F]");
            bool hasEnglish = Regex.IsMatch(text, @"[A-Za-z]");

            if (hasHindi && !hasEnglish)
                return "hi";

            if (hasEnglish && !hasHindi)
                return "en";

            return "hi";
        }
    }
}

