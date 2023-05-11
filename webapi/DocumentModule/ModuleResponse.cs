using System.Numerics;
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
            if (!keyValuePairs.ContainsKey(key))
                throw new ArgumentException();

            return keyValuePairs[key];
        }

        /*
         * returns the union of the key, value pairs from a and b
         */
        public static ModuleResponse operator +(ModuleResponse a, ModuleResponse b)
        {
            ModuleResponse c = new ModuleResponse();
            foreach(var key in  a.keyValuePairs.Keys)
            {
                c.add(key, a.get(key));
            }

            foreach (var key in b.keyValuePairs.Keys)
            {
                if (c.keyValuePairs.ContainsKey(key))
                    throw new ArgumentException("Can't choose a key if it's present in both lhs and rhs");
                c.add(key, b.get(key));
            }

            return c;
        }

        public override bool Equals(object? other)
        {
            if (other is null)
            {
                return false;
            }

            // Optimization for a common success case.
            if (Object.ReferenceEquals(this, other))
            {
                return true;
            }

            // If run-time types are not exactly the same, return false.
            if (this.GetType() != other.GetType())
            {
                return false;
            }

            ModuleResponse that = (ModuleResponse) other;

            var p = that.keyValuePairs.Count > this.keyValuePairs.Count() ? that.keyValuePairs : this.keyValuePairs;
            var o = that.keyValuePairs.Count <= this.keyValuePairs.Count() ? that.keyValuePairs : this.keyValuePairs;
            foreach (var key in p.Keys) 
            {
                if (!o.ContainsKey(key))
                    return false;
                if (!p[key].Equals(o[key]))
                    return false;
            }

            return true;
        }

        public override String ToString()
        {
            string a = "{\n";
            foreach (var key in keyValuePairs.Keys)
            {
                a += string.Format("'{0}': {1}\n", key, this.keyValuePairs[key]);
            }
            a += "}";

            return a;
        }
    }
}
