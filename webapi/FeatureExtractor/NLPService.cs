using com.sun.corba.se.spi.orb;
using java.io;
using opennlp.tools.postag;
using opennlp.tools.tokenize;

namespace webapi.FeatureExtractor
{
    public class NLPService
    {

        /// <summary>
        /// Tagger for classifying the type of a word
        /// </summary>
        private POSTaggerME? _tagger;

        /// <summary>
        /// Tokenizer for creating specific tokens out of words to classify them
        /// </summary>
        private Tokenizer? _tokenizer;
        
        public NLPService()
        {

        }

        public void createTaggerTokenizer()
        {
            if (_tokenizer == null || _tagger == null)
            {
                // Create Tagger
                using InputStream m1 = new FileInputStream("Data/en-pos-maxent.bin");
                POSModel model1 = new POSModel(m1);
                this._tagger = new POSTaggerME(model1);

                // Create tokenizer
                using InputStream m2 = new FileInputStream("Data/en-token.bin");
                TokenizerModel model2 = new TokenizerModel(m2);
                _tokenizer = new TokenizerME(model2);
            }
        }
        public virtual string[] Tokenize(string input)
        {
            createTaggerTokenizer();
            return _tokenizer.tokenize(input);
        }

        public virtual string[] Tag(string[] input)
        {
            createTaggerTokenizer();
            return _tagger.tag(input);
        }
    }
}
