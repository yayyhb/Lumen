using UnityEngine;

namespace Lumen.Persistence
{
    public sealed class UnityJsonSerializer : ISaveSerializer
    {
        public string ToJson<T>(T value) => JsonUtility.ToJson(value, false);
        public T FromJson<T>(string json) => JsonUtility.FromJson<T>(json);
    }
}
