using webapi.Data;

namespace webapi.DocumentModule.Implementations.Dummy
{
    public class DummyModule : IModule
    {
        public string Name { get; } = "DummyModule";

        public DummyModule() : base()
        {
        }

        public ModuleResponse Evaluate(DocumentParser parser)
        {
            List<ModuleResponse> list = new()
            {
                new ModuleResponse("Average sentences per paragraph", new decimal(236)),
                new ModuleResponse("percentage of vowels", new decimal(34.2))
            };

            return new ModuleResponse("Dummy", new decimal(79.79), list);
        }

        public void Train()
        {
            return;
        }
    }
}
