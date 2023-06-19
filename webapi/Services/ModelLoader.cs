using TorchSharp;

namespace webapi.Services;

/// <summary>
/// Loader for a torchSharp machine learning model 
/// </summary>
public class ModelLoader
{
    /// <summary>
    /// Constructor for the loader
    /// </summary>
    public ModelLoader()
    {
    }

    /// <summary>
    /// Loads the machine learning model into the given model variable from the given path
    /// </summary>
    /// <param name="module">The variable that should contain the loaded model</param>
    /// <param name="modelPath">The location the model is stored</param>
    /// <returns>The loaded machine learning model</returns>
    public virtual torch.nn.Module<torch.Tensor, torch.Tensor> LoadModule(torch.nn.Module<torch.Tensor, torch.Tensor> module, string modelPath)
    {
        return (torch.nn.Module<torch.Tensor, torch.Tensor>)module.load(modelPath);
    }

    /// <summary>
    /// Saves the given machine learning model at the specified location
    /// </summary>
    /// <param name="model">The machine learning model</param>
    /// <param name="path">The location to save to</param>
    public virtual void Save(torch.nn.Module<torch.Tensor, torch.Tensor> model, string path)
    {
        model.save(path);
    }
}