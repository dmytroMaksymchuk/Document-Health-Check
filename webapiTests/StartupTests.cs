using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using webapi;

namespace webapiTests;

[TestClass()]
public class StartupTests
{
    [TestMethod()]
    public void StartupTest()
    {
        Startup s = new Startup();
        
        Assert.IsNotNull(s);
        Assert.IsNull(s.ConfigRoot);
    }

    [TestMethod()]
    public void StartupTestWithConfig()
    {
        Startup s = new Startup(new ConfigurationManager());
        
        Assert.IsNotNull(s);
        Assert.IsNotNull(s.ConfigRoot);
        Assert.AreEqual(s.ConfigRoot.GetChildren().Count(), 0);

    }

    [TestMethod()]
    public void ConfigureServicesTest()
    {
        IServiceCollection services = new ServiceCollection();
        Startup s = new Startup();
        Assert.AreEqual(0, services.Count);

        s.ConfigureServices(services);

        Assert.AreEqual(146, services.Count);
    }

    [TestMethod()]
    public void AddModulesTest()
    {
        IServiceCollection services = new ServiceCollection();
        Startup s = new Startup();
        Assert.AreEqual(0, services.Count);

        s.AddModules(services);

        Assert.AreEqual(4, services.Count);
    }
}