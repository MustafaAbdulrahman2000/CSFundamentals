// See https://aka.ms/new-console-template for more information
using Lecture_024;

System.Console.WriteLine("Discovered Command :");
var obj = PluginLoader.CreateCommandInstance(typeof(CopyFileCommand)) as CopyFileCommand;

System.Console.WriteLine($" - Name : {obj.Name}");
System.Console.WriteLine($" - Description : {obj.Description}");

var parameters = new Dictionary<string, object>()
{
    {"source", @"C:\Users\techno lab\source\repos\.Net projects\Lecture_024\source.txt"},
    {"destination", @"C:\Users\techno lab\source\repos\.Net projects\Lecture_024\destination.txt"}
};

System.Console.WriteLine("Executing CopyFile");

PluginLoader.InvokeExecuteMethod(obj, parameters);