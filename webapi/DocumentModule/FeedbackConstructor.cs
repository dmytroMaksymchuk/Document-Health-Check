using HandlebarsDotNet;

namespace webapi.DocumentModule;

public static class FeedbackConstructor
{
    public const string feedbackMetaData =
            @"<div class=""entry"">
                  <h2>Metadata feedback</h2>
                  <div class=""body"">
                    <ul class=""remark_list"">
                        {{#each this}}
                        <li>{{this}}</li>
                        {{/each}}
                    </ul>
                  </div>
                </div>";
    
    public const string feedbackHeadingMatching =
            @"<div class=""entry"">
                  <h2>Heading Matching feedback</h2>
                  {{#if this}}
                  <h3>The document is missing the following headings: </h3>
                  <div class=""body"">
                    <ul class=""heading_list"">
                        {{#each this}}
                        <li>{{this}}</li>
                        {{/each}}
                    </ul>
                  </div>
                {{else}}
                <h5>All expected sections were found.</h5>
                {{/if}}
                </div>";
    public const string errorHeadingMatching = 
            @"<div class=""entry"">
                  <h2>Heading Matching feedback</h2>
                  <h5>Cannot infer the type of deliverable</h5>
                </div>";

    public const string feedbackReadability =
            @"<div class=""entry"">  
                  <h2>Readability feedback</h2>
                  {{#if this}}
                  <h3>Problematic paragraphs: </h3>
                  <div class=""body"">
                    <ol class=""par_list"">
                        {{#each this}}
                        <li><p>{{@key}}</p> </li>
                        {{/each}}
                    </ol>
                  </div>
                  {{else}}
                  <h5>No issues regarding Readability were found.</h5>  
                  {{/if}}  
                </div>";

    public const string feedbackDuplication = 
            @"<div class=""entry"">
                  <h2>Duplication Detection Feedback</h2>
                  <h3>These paragraphs are similar</h3>
                  <div class=""body"">
                    <ul class=""par_list"">
                        {{#each this}}
                        <h4>Similarity is {{Similarity}}%</h4>
                        <ol type=""a"" class=""py-2"">
                            <li class=""py-2"">{{Paragraph1}}</li>
                            <li class=""py-2"">{{Paragraph2}}</li>
                        </ol>
                        {{/each}}
                    </ul>
                  </div>
                </div>";
    
    public const string feedbackFormalStyle = 
        @"<div class=""entry"">
                  <h2>Formal Style Feedback</h2>
                  {{#if this}}
                  <h3>Problematic Paragraphs:</h3>
                  <div class=""body"">
                    <ul class=""par_list"">
                        {{#each this}}
                        <li><h4>Original:</h4><p>{{@value}}</p> <h4>Corrected:</h4> <p>{{@key}}</p> </li>
                        {{/each}}
                    </ul>
                  </div>
                  {{else}}
                  <h5>No informal paragraphs were found.</h5>
                  {{/if}}
                </div>";

    public static string HandlebarsCompile(string source, dynamic data)
    {
        var template = Handlebars.Compile(source);
        return template(data).ToString().Replace(System.Environment.NewLine, string.Empty);
    }
}
