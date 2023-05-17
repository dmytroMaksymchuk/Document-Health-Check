using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using java.io;
using Microsoft.EntityFrameworkCore;
using Moq;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.Data;
using webapi.FeatureExtractors;

[TestClass]
public class FeatureExtractorTest
{

    private FeatureExtractorService _sut;
    private Mock<Mrc2Context> _mrc2ContextMock;
    private readonly POSModel _model  = new(new FileInputStream("../../../FeatureExtractor/TestFiles/en-pos-maxent.bin"));
    
    [TestInitialize]
    public void Setup()
    {
        _mrc2ContextMock = new Mock<Mrc2Context>();
        _sut = new FeatureExtractorService(_mrc2ContextMock.Object);
    }
    
    [TestMethod]
    [DataRow("camel", 2)]
    [DataRow("caramel", 3)]
    [DataRow("heuristic", 3)]
    [DataRow("tell", 1)]
    [DataRow("map", 1)]
    [DataRow("misapprehension", 5)]
    public void SyllableNumberTest(String word, int numSyl)
    {
        Assert.AreEqual(numSyl, _sut.GetNumberOfSyllables(word));
    }

    [TestMethod]
    [DataRow("Why does everyone     get different.", 49.5d)]
    [DataRow("m awkdlawd mdkldamw rkmgklmg eklesfeslf", 66.4d)]
    public void FleschKincaidTest(String word, double score)
    {
        // Precondition: set non-file dependent tagger and tokenizer
        _sut.SetTokenizer(WhitespaceTokenizer.INSTANCE);

        Assert.IsTrue(score - (0.1f * score) < _sut.FleschKincaid(word));
        Assert.IsTrue(score + (0.1f * score) > _sut.FleschKincaid(word));
    }

    [TestMethod]
    [DataRow("The quick brown fox", 0.0f, new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever foxing", (3  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void VerTest(string text, float res, string[] tags)
    {
        // Mock Tagger
        var tokenizer = WhitespaceTokenizer.INSTANCE;
        // We cannot mock the POSmodel trivially because idk
        var tagger = new Mock<POSTaggerME>(_model);
        tagger.Setup(x => x.tag(tokenizer.tokenize(text))).Returns(tags);
        
        // Precondition: set non-file dependent tagger and tokenizer
        _sut.SetTokenizer(tokenizer);
        _sut.SetTagger(tagger.Object);
        
        Assert.AreEqual(res, _sut.Ver(text));
    }
    
    [TestMethod]
    [DataRow("I am testing happily", 11.60f)]
    [DataRow("Everyone loves writing unit tests, they are simply amazing", 8.49f)]
    [DataRow("This sentence makes no sense: akdklmawldkagknaowdnaw sdfsefseflsef", 14.23f)]
    public void GunningFogTest(string text, float ex)
    {
        _sut.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        
        var res = _sut.GunningFog(text);
        Assert.IsTrue(ex > (0.1f * res) - res);
        Assert.IsTrue(ex < (0.1f * res) + res);
    }

    [TestMethod]
    [DataRow("The quick brown fox", (1.0f / 2.0f), new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever foxing", (2.0f  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void ModvarTest(string text, float ex, string[] tags)
    {
        var tokenizer = WhitespaceTokenizer.INSTANCE;
        
        var tagger = new Mock<POSTaggerME>(_model);
        tagger.Setup(x => x.tag(tokenizer.tokenize(text))).Returns(tags);
        
        _sut.SetTokenizer(tokenizer);
        _sut.SetTagger(tagger.Object);
        
        Assert.AreEqual(ex, _sut.Modvar(text));
    }

    [TestMethod]
    [DataRow("Quick brown quick")]
    public void FamiliarityTest(string text)
    {
        
        var entityBrown = new Mrc2Model() { fam = 100, word="BROWN"  };
        var entityQuick = new Mrc2Model() { fam = 50, word="QUICK" };

        var data = new List<Mrc2Model> { entityBrown, entityQuick}.AsQueryable();
        var fakeDbSet = new Mock<DbSet<Mrc2Model>>();

        var dbSetMock = new Mock<DbSet<Mrc2Model>>();

        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.Provider).Returns(data.Provider);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.Expression).Returns(data.Expression);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.ElementType).Returns(data.ElementType);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        _mrc2ContextMock.Setup(c => c.Set<Mrc2Model>()).Returns(dbSetMock.Object);
        
        _sut.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        float result = _sut.Familiarity(text);
        Assert.AreEqual((200.0f / 3.0f), result);
    }
    
    [TestMethod]
    [DataRow("Quick brown quick")]
    public void AoATest(string text)
    {
        
        var entityBrown = new Mrc2Model() { fam = 100, word="BROWN", aoa = 35};
        var entityQuick = new Mrc2Model() { fam = 50, word="QUICK", aoa = 25};

        var data = new List<Mrc2Model> { entityBrown, entityQuick}.AsQueryable();
        var fakeDbSet = new Mock<DbSet<Mrc2Model>>();

        var dbSetMock = new Mock<DbSet<Mrc2Model>>();

        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.Provider).Returns(data.Provider);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.Expression).Returns(data.Expression);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.ElementType).Returns(data.ElementType);
        dbSetMock.As<IQueryable<Mrc2Model>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        _mrc2ContextMock.Setup(c => c.Set<Mrc2Model>()).Returns(dbSetMock.Object);
        
        _sut.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        float result = _sut.AoA_words(text);
        
        Assert.AreEqual((85.0f / 3.0f), result);
    }
}

