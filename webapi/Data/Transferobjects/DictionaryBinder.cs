using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;

namespace webapi.Data.Transferobjects;

/// <summary>
/// ModelBinder class for binding a JSON formatted dictionary with a String as the key
/// and a decimal as the value to a dictionary in the c# data format.
/// </summary>
public class DictionaryBinder : IModelBinder
{

    /// <summary>
    /// Binds a JSON formatted dictionary to a c# formatted dictionary
    /// </summary>
    /// <param name="bindingContext">The context which encapsulates the JSON data</param>
    /// <returns>The asynchronous result of binding the context to a dictionary</returns>
    /// <exception cref="ArgumentNullException">When the given bindingContext is null</exception>
    public async Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext == null)
        {
            throw new ArgumentNullException(nameof(bindingContext));
        }

        if (bindingContext.HttpContext.Request.HasFormContentType)
        {
            var form = bindingContext.HttpContext.Request.Form;
            var data = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(form[bindingContext.FieldName].ToString());
            bindingContext.Result = ModelBindingResult.Success(data);
        }
    }
}