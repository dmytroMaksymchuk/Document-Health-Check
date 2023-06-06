using Microsoft.AspNetCore.Mvc.ModelBinding;
using Moq;
using Newtonsoft.Json;
using webapi.Data.Transferobjects;

namespace webapiTests.Data.Transferobjects;

[TestClass()]
public class DictionaryBinderTests
{

    [TestMethod()]
    public void BindModelNullTest()
    {
        ModelBindingContext context = null;

        DictionaryBinder binder = new DictionaryBinder();

        var ex = Assert.ThrowsExceptionAsync<ArgumentNullException>(async () =>
        {
            await binder.BindModelAsync(context);
        });

        Assert.AreEqual(ex.Result.Message, "Value cannot be null. (Parameter 'bindingContext')");
    }

    [TestMethod]
    public async Task BindModelAsyncTest()
    {
        var dict = JsonConvert.SerializeObject(new Dictionary<string, decimal>
        {
            { "module", new decimal(100) }
        });

        var context = new Mock<ModelBindingContext>();
        context.Setup(x => x.HttpContext.Request.HasFormContentType).Returns(true);
        context.Setup(x => x.FieldName).Returns("field");
        context.Setup(x => x.HttpContext.Request.Form["field"]).Returns(dict);

        DictionaryBinder binder = new DictionaryBinder();

        await Task.Run(() => binder.BindModelAsync(context.Object));
    }
}