using webapi.Data.DTO;

namespace webapi.DocumentModule.Implementations.Dummy
{
    public class NewModule : IModule
    {
        public string Name => "newModule";

        public ModuleResponse Evaluate(DocumentParser doc)
        {
            return new ModuleResponse("NewModule", new decimal(30));
        }

        public void Train()
        {
            throw new NotImplementedException();
        }
    }
}
