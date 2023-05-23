namespace webapi.Data.DTO;

public class SubmissionRequest
{
    private readonly IFormFile File;

    private readonly Dictionary<string, decimal> ModuleWeights;

    public SubmissionRequest(IFormFile file, Dictionary<string, decimal> moduleWeights)
    {
        File = file;
        ModuleWeights = moduleWeights;
    }

    public IFormFile GetFile()
    {
        return File;
    }

    public Dictionary<string, decimal> GetModuleWeights()
    {
        return ModuleWeights;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not SubmissionRequest other)
        {
            return false;
        }

        return File.FileName == other.File.FileName &&
               ModuleWeights.Intersect(other.ModuleWeights).Count() ==
               ModuleWeights.Union(other.ModuleWeights).Count();
    }
}
