using HandlebarsDotNet;

namespace webapi.DocumentModule;

/// <summary>
/// Static class for creating feedback for modules with premade templates to display it in HTML format
/// </summary>
public static class FeedbackConstructor
{
    /// <summary>
    /// Feedback template for metadata in the completeness module
    /// </summary>
    public const string FeedbackMetaData =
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
    
    /// <summary>
    /// Feedback template for heading matching in the completeness module
    /// </summary>
    public const string FeedbackHeadingMatching =
            @"<div class=""entry"">
                  <h2>Heading Matching feedback</h2>
                  {{#if this}}
                  <h3>The document might be missing the following headings: </h3>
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

    /// <summary>
    /// Feedback for the case were the document type was not found for the completeness module
    /// </summary>
    public const string ErrorHeadingMatching = 
            @"<div class=""entry"">
                  <h2>Heading Matching feedback</h2>
                  <h5>Cannot infer the type of deliverable</h5>
                </div>";

    /// <summary>
    /// Feedback template for the readability module
    /// </summary>
    public const string FeedbackReadability =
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

    /// <summary>
    /// Feedback template for the duplication module
    /// </summary>
    public const string FeedbackDuplication = 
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
    
    /// <summary>
    /// Feedback template for the formal style module
    /// </summary>
    public const string FeedbackFormalStyle = 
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

    /// <summary>
    /// Creates the final feedback out of the given data by injecting it in
    /// the given template to create feedback in HTML format
    /// </summary>
    /// <param name="source">The template to fill in</param>
    /// <param name="data">The data to populate the given template with</param>
    /// <returns>The feedback in </returns>
    public static string HandlebarsCompile(string source, dynamic data)
    {
        var template = Handlebars.Compile(source);
        return template(data).ToString().Replace(Environment.NewLine, string.Empty);
    }
}
