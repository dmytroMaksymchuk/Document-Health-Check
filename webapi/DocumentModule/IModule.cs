namespace webapi.DocumentModule
{
    public interface IModule
    {
        public ModuleResponse Evaluate(DocObj doc);
        public void Train();
    }
}
