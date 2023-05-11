using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;
using webapi.FeatureExtractors;

namespace webapi.Services
{
    public class DocumentService
    {

        public int ProcessFile(IFormFile file)
        {
            WordFeatureExtractor parser;
            try
            {
                parser = new WordFeatureExtractor(file);
            } catch (InvalidFileTypeException ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }

            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(0));
            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(1));
            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(2));
            return 1;
        }
    }
}
