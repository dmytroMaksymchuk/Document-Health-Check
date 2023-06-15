using TorchSharp;

public class ModelLoader
{
    public ModelLoader()
    {
    }

    public virtual torch.nn.Module<torch.Tensor, torch.Tensor> loadModule(torch.nn.Module<torch.Tensor, torch.Tensor> module, string modelPath)
    {
        return (torch.nn.Module<torch.Tensor, torch.Tensor>)module.load(modelPath);
    }

    public virtual void save(torch.nn.Module<torch.Tensor, torch.Tensor> model, string path)
    {
        model.save(path);
    }
}