using HandlebarsDotNet;

namespace webapi.DocumentModule;

public class FeedbackConstructor
{
    public string ConstructFeedbackMetaData(dynamic data)
    {
        string source =
            @"<div class=""entry"">
                  <h2>MetaData feedback</h2>
                  <div class=""body"">
                    <ul class=""remark_list"">
                        {{#each this}}
                        <li>{{this}}</li>
                        {{/each}}
                    </ul>
                  </div>
                </div>";

        return HandlebarsCompile(source, data);
    }

    public string ConstructFeedbackHeadingMatching(dynamic data)
    {
        string source =
            @"<div class=""entry"">
                  <h2>Heading Matching feedback</h2>
                  <h3>The document is missing the following headings: </h3>
                  <div class=""body"">
                    <ul class=""heading_list"">
                        {{#each this}}
                        <li>{{this}}</li>
                        {{/each}}
                    </ul>
                  </div>
                </div>";
        return HandlebarsCompile(source, data);
    }
    
    public string ConstructFeedbackReadability(dynamic data)
    {
        string source =
            @"<div class=""entry"">
                  <h2>Readability feedback</h2>
                  <h3>Problematic paragraphs: </h3>
                  <div class=""body"">
                    <ul class=""par_list"">
                        {{#each this}}
                        <li><p>{{@value}}</p> <p>{{@key}}</p> </li>
                        {{/each}}
                    </ul>
                  </div>
                </div>";
        return HandlebarsCompile(source, data);
    }
    private string HandlebarsCompile(string source, dynamic data)
    {
        var template = Handlebars.Compile(source);
        return template(data).ToString().Replace(System.Environment.NewLine, string.Empty);
    }
}