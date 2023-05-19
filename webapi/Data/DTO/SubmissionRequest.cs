namespace webapi.NewFolder;

public class SubmissionRequest
{
    private readonly IFormFile File;

    private readonly Dictionary<String, decimal> ModuleWeights;

    public SubmissionRequest(IFormFile file, Dictionary<String, decimal> moduleWeights)
    {
        File  = file;
        ModuleWeights = moduleWeights;
    }

    public IFormFile GetFile()
    {
        return this.File;
    }

    public Dictionary<String, decimal> GetModuleWeights()
    {
        return this.ModuleWeights;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not SubmissionRequest other)
        {
            return false;
        }

        return this.File.FileName == other.File.FileName &&
               this.ModuleWeights.Intersect(other.ModuleWeights).Count() == 
               this.ModuleWeights.Union(other.ModuleWeights).Count();
    }
}
