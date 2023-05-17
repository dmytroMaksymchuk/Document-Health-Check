using webapi.Data;
using webapi.FeatureExtractors;

namespace webapi.DocumentModule
{
    /**
     * This is the general interface of a module that defines the behavior that
     * any module needs to adhere to the requirements of the framework.
     *
     * Every created module should take in the document to evaluate it on the
     * modules specific metrics and features, which the module then outputs in
     * a specific format
     */
    public interface IModule
    {
        string Name { get; }
        /**
         * Method to evaluate a document on specific criteria with a standardized output
         */
        public ModuleResponse Evaluate(DocumentParser doc, FeatureExtractorService ft);

        /**
         * Method to train a model in case the module has a machinelearning model
         */
        public void Train();
    }
}
