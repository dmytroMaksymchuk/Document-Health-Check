using webapi.DocumentModule;

namespace webapiTests.DocumentModule;

[TestClass()]
public class FeedbackConstructorTests
{
    [TestMethod()]
    public void HandlebarsCompileTest()
    {
        List<(string, string)> data = new List<(string, string)> ()
        {
            ("wow", "79")
        };
        string expected = "<div class=\"entry\">                  <h2>Duplication Detection Feedback</h2>                  <h3>These paragraphs are similar</h3>                  <div class=\"body\">                    <ul class=\"par_list\">                        <h4>Similarity is %</h4>                        <ol type=\"a\" class=\"py-2\">                            <li class=\"py-2\"></li>                            <li class=\"py-2\"></li>                        </ol>                    </ul>                  </div>                </div>";

        string feedback = FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.FeedbackDuplication, data);

        Assert.IsNotNull(feedback);
        Assert.AreEqual(expected, feedback);
    }
}
