using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text.Json;

namespace MyUploadFileEx0.Common
{
    public class JsonHelper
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