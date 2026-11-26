using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Web;

namespace WebSessionEx.Infra
{
    public static class ComExtension
    {
        public static string SetJsonString(object value)
        {
            string str = JsonSerializer.Serialize(value);
            return str;
        }
        public static T GetJson<T>(string obj)
        {
            return JsonSerializer.Deserialize<T>(obj);
        }
    }
}