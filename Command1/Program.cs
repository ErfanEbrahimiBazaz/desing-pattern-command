using Command1;
using Command1.Business.Commands;
using Command1.Business.Invoker;
using Command1.Business.Receivers;
using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.DependencyInjection.Extensions;


///approach 1: without DI
//Console.WriteLine("Command pattern demo");
////Creating the receiver (TextEditor)
//TextEditor textEditor = new TextEditor();
////Creating the invoker (CommandManager)
//CommandManager commandManager = new CommandManager();

//commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "Hello, "));
//commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "World!"));
//Console.WriteLine("Text editor content");
//Console.WriteLine(textEditor.Content);


//commandManager.Undo();
//Console.WriteLine("Undo command");
//Console.WriteLine(textEditor.Content);

//commandManager.Undo();
//Console.WriteLine("Undo command");
//Console.WriteLine(textEditor.Content);

//commandManager.Undo();
//Console.WriteLine("Undo command");
//Console.WriteLine(textEditor.Content);


//commandManager.Redo();
//Console.WriteLine("Redo command");
//Console.WriteLine(textEditor.Content);

//commandManager.Redo();
//Console.WriteLine("Redo command");
//Console.WriteLine(textEditor.Content);

//Console.WriteLine("End of demo");


// approach 2: with DI
IServiceCollection services = new ServiceCollection();
services.AddCommandPatternDI();
var provider = services.BuildServiceProvider();

var commandManager = provider.GetRequiredService<CommandManager>();
var textEditor = provider.GetRequiredService<TextEditor>();

commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "Hello, "));
commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "World!"));

Console.WriteLine("Text editor content:");
Console.WriteLine(textEditor.Content);

commandManager.Undo();
Console.WriteLine("After Undo 1:");
Console.WriteLine(textEditor.Content);

commandManager.Undo();
Console.WriteLine("After Undo 2:");
Console.WriteLine(textEditor.Content);

commandManager.Redo();
Console.WriteLine("After Redo 1:");
Console.WriteLine(textEditor.Content);

commandManager.Undo();
Console.WriteLine("After Undo 3:");
Console.WriteLine(textEditor.Content);

commandManager.Redo();
Console.WriteLine("After Redo 2:");
Console.WriteLine(textEditor.Content);

commandManager.Redo();
Console.WriteLine("After Redo 3:");
Console.WriteLine(textEditor.Content);

commandManager.Redo();
Console.WriteLine("After Redo 4:");
Console.WriteLine(textEditor.Content);

commandManager.Undo();
Console.WriteLine("After Undo 4:");
Console.WriteLine(textEditor.Content);