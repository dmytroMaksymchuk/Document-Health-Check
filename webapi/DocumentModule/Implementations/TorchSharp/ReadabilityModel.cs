using TorchSharp;

namespace webapi.DocumentModule.Implementations.TorchSharp;

/// <summary>
/// TorchSharp machine learning model for the readability module
/// </summary>
public class ReadabilityModel : torch.nn.Module<torch.Tensor, torch.Tensor>
{

    /// <summary>
    /// The machine learning model itself
    /// </summary>
    private readonly torch.nn.Module<torch.Tensor, torch.Tensor> _lin1 = torch.nn.Linear(6, 10);

    /// <summary>
    /// Constructor for the readability machine learning model
    /// </summary>
    public ReadabilityModel() : base(nameof(ReadabilityModel))
    {
        RegisterComponents();
    }

    /// <summary>
    /// Puts data into the model and returns the output from the model
    /// </summary>
    /// <param name="input">The input for the model</param>
    /// <returns>The output after propagating the input through the model</returns>
    public override torch.Tensor forward(torch.Tensor input)
    {
        return _lin1.forward(input);
    }

}