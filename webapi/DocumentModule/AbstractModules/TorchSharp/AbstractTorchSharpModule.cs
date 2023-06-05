using webapi.Data.DTO;
using webapi.DocumentParsers;
using static TorchSharp.torch;

namespace webapi.DocumentModule.AbstractModules.TorchSharp
{

    /// <summary>
    /// Abstract implementation of a module that uses torchSharp functionality.
    /// This class describes how every implementation of a torchSharp module should behave
    /// in terms of what fields it needs and what it should return.
    /// </summary>
    public abstract class AbstractTorchSharpModule : IModule
    {

        /// <summary>
        /// Name of the module
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Path of where the machine learning model that is used by the module is located
        /// </summary>
        public abstract string ModelPath { get; set; }

        /// <summary>
        /// The object of the used machine learning model
        /// </summary>
        public nn.Module<Tensor, Tensor> Model { get; set; }

        /// <summary>
        /// Abstract constructor that automatically loads the machine learning model for the module
        /// </summary>
        protected AbstractTorchSharpModule()
        {
            try
            {
                Model = Load();
            } catch
            {
                Model = GetModel();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract nn.Module<Tensor, Tensor> GetModel();

        /// <summary>
        /// Method that gets called to evaluate a document with this modules implementation
        /// </summary>
        /// <param name="parser">The document parser that holds all the possible types of input</param>
        /// <returns>A moduleResponse with the name of the metric and its score and other subMetrics</returns>
        public abstract ModuleResponse Evaluate(DocumentParser parser);

        /// <summary>
        /// Method for training the machine learning model
        /// </summary>
        public abstract void Train();

        /// <summary>
        /// Loads the machine learning model from the storage location
        /// </summary>
        /// <returns>The machine learning model as an object</returns>
        public nn.Module<Tensor, Tensor> Load()
        {
            return (nn.Module<Tensor, Tensor>)GetModel().load(ModelPath);
        }

        /// <summary>
        /// Method for saving the trained model
        /// </summary>
        public void Save()
        {
            Model.save(ModelPath);
        }

    }
}
