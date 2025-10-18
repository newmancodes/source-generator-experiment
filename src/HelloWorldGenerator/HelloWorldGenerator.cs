using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Text;

namespace HelloWorldGenerator;

[Generator]
public class HelloWorldGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Define the source code to generate
        const string source = @"
       namespace GeneratedCode
       {
           public static class HelloWorld
           {
               public static string SayHello() => ""Hello, World!"";
           }
       }";

        context.RegisterPostInitializationOutput(ctx => ctx.AddSource(
            "HelloWorld.g.cs", 
            SourceText.From(source, Encoding.UTF8)));
    }
}
