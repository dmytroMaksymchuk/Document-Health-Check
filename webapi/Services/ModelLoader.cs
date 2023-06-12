using TorchSharp;

public class ModelLoader
{
    public ModelLoader()
    {
    }

    public torch.nn.Module<torch.Tensor, torch.Tensor> loadModule(torch.nn.Module<torch.Tensor, torch.Tensor> module, string modelPath)
    {
        return (torch.nn.Module<torch.Tensor, torch.Tensor>)module.load(modelPath);
    }
}