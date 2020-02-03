using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;

namespace CajaComun
{
	public static class TransferUtils
	{
        public static string GetJsonStringFromObject(dynamic obj)
        {
            return JsonConvert.SerializeObject(obj, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }

        public static dynamic GetObjectFronJsonString(string obj)
        {
            return JsonConvert.DeserializeObject(obj);
        }
    }
}
