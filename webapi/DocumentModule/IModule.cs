using webapi.FeatureExtractors;

namespace webapi.DocumentModule
{
    public interface IModule
    {
        string Name { get; }
        public ModuleResponse Evaluate(DocumentParser doc);
        public void Train();
    }
}
