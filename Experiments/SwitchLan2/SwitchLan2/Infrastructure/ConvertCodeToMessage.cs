using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;

namespace SwitchLan2.Infrastructure
{
    public static class ConvertCodeToMessage
    {
        public static string ToLocalString(this string key, bool useKeyAsValue = true)
        {
            if (string.IsNullOrEmpty(key))
            {
                return key;
            }

            CultureInfo c = Thread.CurrentThread.CurrentUICulture;            
            string value = Resources.Phrase.ResourceManager.GetString(key, c);
            if (string.IsNullOrEmpty(value) && useKeyAsValue)
            {
                return key;
            }
            return value;
        }

        public static string ToLocalString(this string key, string language, string defaultValue = null)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.IsNullOrWhiteSpace(defaultValue) ? key : defaultValue;
            }
            var culture = new CultureInfo(language);
            string value = Resources.Phrase.ResourceManager.GetString(key, culture);
            if (string.IsNullOrEmpty(value))
            {
                return key;
            }
            return value;
        }
    }
}