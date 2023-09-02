using Newtonsoft.Json;

namespace DailyTracker.Application.Helpers;

public static class Json
{
    public static Task<T> ToObjectAsync<T>(string value)
    {
        //return await Task.Run(() =>
        //{
            return Task.FromResult(JsonConvert.DeserializeObject<T>(value));
        //});
    }
    public static T ToObject<T>(string value)
    {
        return JsonConvert.DeserializeObject<T>(value);
    }

    public static Task<string> StringifyAsync(object value)
    {
        //return await Task.Run(() =>
        //{
        return Task.FromResult(JsonConvert.SerializeObject(value));
        //});
    }

    public static string Stringify(object value)
    {
        return JsonConvert.SerializeObject(value);
    }
}