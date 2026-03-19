using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.IO;
using System.Linq;
using TANTOGen;

[Generator]
public partial class OpenAPISchemaProxyRoslynGen : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var files = context.AdditionalTextsProvider
        .Where(file => file.Path.EndsWith(".json"))
        .Select((file, ct) => file);

        // Generate source code
        context.RegisterSourceOutput(files, (context, source) =>
        {
            var filename = Path.GetFileNameWithoutExtension(source.Path);
            try
            {
                var sourceText = source.GetText();
                var jsonScalar = sourceText.ToString();
                var schema = JsonDeserializer.Deserialize<OpenAPISchema>(jsonScalar);

                var sourceCode = OpenAPISchemaProxyGen.GenerateProxyCode(schema, filename);
                context.AddSource($"{filename}.g.cs", sourceCode);
            }
            catch (Exception ex)
            {
                // Handle or log the exception as needed
                var errorMessage = $"/* Error generating {filename}.g.cs: {ex.Message}\n{ex.StackTrace} */";
                context.AddSource($"{filename}.Error.g.cs", errorMessage);
            }
        });
    }
}