namespace webapi.DocumentModule
{
    public interface IModule
    {
        public ModuleResponse evaluate(DocObj doc);
        public void train();
    }
}
