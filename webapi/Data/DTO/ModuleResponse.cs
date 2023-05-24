namespace webapi.Data.DTO
{
    public class ModuleResponse
    {
        public string Name { get; set; }
        public decimal Score { get; set; }
        public List<ModuleResponse> SubModules { get; set; }

        public ModuleResponse(string name, decimal score)
        {
            Name = name;
            Score = score;
            SubModules = new List<ModuleResponse>();
        }

        public ModuleResponse(string name, decimal score, List<ModuleResponse> subModules)
        {
            Name = name;
            Score = score;
            SubModules = subModules;
        }

        public void AddSubModule(ModuleResponse module)
        {
            SubModules.Add(module);
        }

        public void AddSubModulesList(List<ModuleResponse> list)
        {
            SubModules.AddRange(list);
        }

        public bool RemoveSubModule(ModuleResponse module)
        {
            return SubModules.Remove(module);
        }

        public int RemoveSubModuleList(List<ModuleResponse> list)
        {
            return SubModules.RemoveAll(x => list.Contains(x));
        }

        public override bool Equals(object? obj)
        {
            if (obj is not ModuleResponse other)
            {
                return false;
            }

            return Name.Equals(other.Name) &&
                   Score.Equals(other.Score) &&
                   SubModules.SequenceEqual(other.SubModules);
        }

        public override string ToString()
        {
            StringWriter result = new StringWriter();
            result.Write("{\nname: \"");
            result.Write(Name);
            result.Write("\",\nscore: ");
            result.Write(Score);
            result.Write(",\nsubModules: [");

            int i = 1;
            foreach (ModuleResponse module in SubModules)
            {
                result.Write("\n");
                result.Write(module);
                result.Write(i != SubModules.Count ? "," : "\n");
                i++;
            }
            result.Write("]\n}");

            return result.ToString();
        }
    }
}
