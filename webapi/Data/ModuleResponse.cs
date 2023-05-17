namespace webapi.Data
{
    public class ModuleResponse
    {
        public string Name { get; set; }
        public decimal Score { get; set; }
        public List<ModuleResponse> SubModules { get; set; }

        public ModuleResponse(String name, decimal score)
        {
            this.Name = name;
            this.Score = score;
            this.SubModules = new List<ModuleResponse>();
        }

        public ModuleResponse(String name, decimal score, List<ModuleResponse> subModules)
        {
            this.Name = name;
            this.Score = score;
            this.SubModules = subModules;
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

            return this.Name.Equals(other.Name) &&
                   this.Score.Equals(other.Score) &&
                   this.SubModules.SequenceEqual(other.SubModules);
        }

        public override string ToString()
        {
            StringWriter result = new StringWriter();
            result.Write("{\nname: \"");
            result.Write(this.Name);
            result.Write("\",\nscore: \"");
            result.Write(this.Score);
            result.Write("\",\nsubModules: [\n");

            int i = 1;
            foreach (ModuleResponse module in SubModules)
            {
                result.Write(module);
                if (i != SubModules.Count)
                {
                    result.Write(",\n");
                }
                i++;
            }
            result.Write("\n]\n}");

            return result.ToString();
        }
    }
}
