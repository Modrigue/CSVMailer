using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVMailer
{
    // used for langages / cultures combo box
    public class LanguageCulture
    {
        readonly string language;
        readonly string culture;

        public string Language
        {
            get { return language; }
        }

        public string Culture
        {
            get { return culture; }
        }

        public LanguageCulture(string language, string culture)
        {
            this.language = language;
            this.culture = culture;
        }
    };
}
