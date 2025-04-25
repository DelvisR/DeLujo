namespace CajaMenu.Services
{
    using System.Text.Json;

    public interface IUserSession
    {
        void SetUserData<T>(string key, T value);
        T? GetUserData<T>(string key);
        void ClearUserData(string key); // Nuevo método para limpiar datos de la sesión
        void ClearAllUserData(); // Método para limpiar toda la sesión
    }
    public class UserSession(IHttpContextAccessor httpContextAccessor) : IUserSession
    {
        private readonly ISession _session = httpContextAccessor.HttpContext.Session;

        private static readonly JsonSerializerOptions? JsonOptions = new()
        {
            TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()
        };

        public void SetUserData<T>(string key, T value)
        {
            var jsonData = JsonSerializer.Serialize(value, JsonOptions);
            _session.SetString(key, jsonData);
        }

        public T? GetUserData<T>(string key)
        {
            var jsonData = _session.GetString(key);
            return jsonData == null ? default : JsonSerializer.Deserialize<T>(jsonData, JsonOptions);
        }

        public void ClearUserData(string key)
        {
            _session.Remove(key);
        }

        // Método para limpiar toda la sesión
        public void ClearAllUserData()
        {
            _session.Clear();
        }
    }



}
