using System.IO;
using System.Text.Json;

namespace Library
{
    /// <summary>
    /// Summary description for JSonHelper
    /// </summary>
    public static class JsonHelper
    {
        public static T ToFromJson<T>(this string jSonString) where T : new()
        {
            return JsonSerializer.Deserialize<T>(jSonString);
        }

        public static string ToJson(this object obj)
        {
            var json = JsonSerializer.Serialize(obj);
            return json;
        }

        public static string ToJson(this object obj, JsonSerializerOptions settings)
        {
            var json = JsonSerializer.Serialize(obj, settings);
            return json;
        }

        //public static JsonSerializerSettings CleanJson = new JsonSerializerSettings
        //{
        //    NullValueHandling = NullValueHandling.Ignore,
        //    DefaultValueHandling = DefaultValueHandling.Ignore,
        //    ContractResolver = ShouldSerializeContractResolver.Instance
        //};
    }
}
