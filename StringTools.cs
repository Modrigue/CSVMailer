using System;
using System.Globalization;
using System.Text;

namespace CSVMailer
{
    public static class StringTools
    {
        public static string GetLocalizedSettingString(string key, CultureInfo cultureInfo, string defaultCulture = "en")
        {
            string langCode = cultureInfo.TwoLetterISOLanguageName.ToLower();
            string settingName = $"{key}_{langCode}";

            try
            {
                var property = Properties.Settings.Default.GetType().GetProperty(settingName);
                return property?.GetValue(Properties.Settings.Default) as string
                    ?? Properties.Settings.Default[$"{key}_{defaultCulture}"] as string;
            }
            catch
            {
                return Properties.Settings.Default[$"{key}_{defaultCulture}"] as string;
            }
        }

        public static Encoding DetectEncoding(string filePath)
        {
            // Check for BOM
            byte[] bom = new byte[4];
            using (var file = new System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                file.Read(bom, 0, 4);
            }

            if (bom[0] == 0xef && bom[1] == 0xbb && bom[2] == 0xbf)
                return Encoding.UTF8;
            if (bom[0] == 0xff && bom[1] == 0xfe)
                return Encoding.Unicode;
            if (bom[0] == 0xfe && bom[1] == 0xff)
                return Encoding.BigEndianUnicode;

            // No BOM detected - use Windows-1252 for Excel CSV compatibility
            return Encoding.GetEncoding(1252);
        }

        public static string[] ParseCsvLine(string line, char separator = ';')
        {
            var result = new System.Collections.Generic.List<string>();
            bool inQuotes = false;
            var currentField = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == separator && !inQuotes)
                {
                    result.Add(currentField.ToString().Trim());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            result.Add(currentField.ToString().Trim());
            return result.ToArray();
        }
    }
}
