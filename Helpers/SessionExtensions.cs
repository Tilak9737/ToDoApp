using System.Text.Json;

// This helper class provides extension methods to store and retrieve complex objects in the session.
// The session can only store simple types like strings and integers, so we serialize our objects to a JSON string.
public static class SessionExtensions
{
    // Serializes an object to JSON and stores it in the session.
    public static void SetObjectAsJson<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    // Retrieves a JSON string from the session and deserializes it back to an object.
    public static T? GetObjectFromJson<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
    }
}
