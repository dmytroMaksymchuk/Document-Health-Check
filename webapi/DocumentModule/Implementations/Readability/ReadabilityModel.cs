using static TorchSharp.torch;

namespace webapi.DocumentModule.Implementations.Readability;

/// <summary>
/// TorchSharp machine learning model for the readability module
/// </summary>
public class ReadabilityModel : nn.Module<Tensor, Tensor>
{

    /// <summary>
    /// The machine learning model itself
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the model</warning>
    private nn.Module<Tensor, Tensor> lin1 = nn.Linear(6, 10);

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
    public override Tensor forward(Tensor input)
    {
        return lin1.forward(input);
    }

}