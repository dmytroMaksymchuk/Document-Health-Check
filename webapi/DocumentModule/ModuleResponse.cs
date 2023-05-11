using webapi.DocumentModule.Implementations.TorchSharp;

namespace webapi.DocumentModule
{
    public class ModuleResponse
    {
        private Dictionary<String, float> keyValuePairs;
        public ModuleResponse()
        {
            keyValuePairs = new Dictionary<string, float>();
        }

        public void add(string key, float result)
        {
            keyValuePairs[key] = result;
        }

        public float get(string key)
        {
            if (keyValuePairs.ContainsKey(key))
                throw new ArgumentException();

            return keyValuePairs[key];
        }
    }
}
