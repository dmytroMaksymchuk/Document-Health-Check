using webapi.FeatureExtractors;

namespace webapi.DocumentModule
{
    public interface IModule
    {
        public ModuleResponse Evaluate(DocumentParser doc);
        public void Train();
        public String GetName();
    }
}
