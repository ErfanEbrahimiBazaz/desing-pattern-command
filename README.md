# Command Pattern Implementation in C# (.NET 9)

This project demonstrates a comprehensive implementation of the **Command Pattern** in C#, showcasing both traditional instantiation and dependency injection approaches. The Command Pattern is a behavioral design pattern that encapsulates requests as objects, allowing you to parameterize clients with different requests, queue operations, and support undo/redo functionality.

## ?? Table of Contents

- [Overview](#overview)
- [Project Structure](#project-structure)
- [Key Components](#key-components)
- [Implementation Details](#implementation-details)
- [Usage Examples](#usage-examples)
- [Dependency Injection Integration](#dependency-injection-integration)
- [Features](#features)
- [How to Run](#how-to-run)

## ?? Overview

The Command Pattern implementation in this project provides:

- **Encapsulation of requests**: Each action is wrapped in a command object
- **Undo/Redo functionality**: Full support for reversible operations
- **Decoupling**: Invokers (CommandManager) are decoupled from receivers (TextEditor)
- **Extensibility**: Easy to add new commands without modifying existing code
- **Dependency Injection support**: Modern DI container integration with Microsoft.Extensions.DependencyInjection

## ??? Project Structure

```
Command1/
??? Business/
?   ??? Commands/
?   ?   ??? ICommand.cs              # Command interface
?   ?   ??? WriteTextCommand.cs      # Concrete command for writing text
?   ?   ??? DeleteLastNCharactersCommand.cs # Concrete command for deletion
?   ??? Invoker/
?   ?   ??? CommandManager.cs        # Command invoker with undo/redo
?   ??? Receivers/
?       ??? TextEditor.cs            # Command receiver
??? DependencyExtensions.cs          # DI container setup
??? Program.cs                       # Demo application
??? README.md                        # This documentation
```

## ?? Key Components

### 1. ICommand Interface
```csharp
public interface ICommand
{
    bool CanExecute();  // Validation before execution
    void Execute();     // Primary operation
    void Undo();       // Reverse operation
}
```

**Purpose**: Defines the contract for all commands, ensuring they support execution validation, primary operation, and undo functionality.

### 2. WriteTextCommand
**Responsibilities**:
- Appends text to the TextEditor
- Validates that the text is not null or whitespace
- Supports undo by removing the exact number of characters added

**Key Features**:
- Immutable command state (readonly fields)
- Smart undo logic that removes exactly what was added
- Input validation through `CanExecute()`

### 3. DeleteLastNCharactersCommand
**Responsibilities**:
- Removes a specified number of characters from the end of the text
- Stores the removed text for undo operations
- Validates the deletion count against current content length

**Key Features**:
- Captures removed text during execution for precise undo
- Range validation to prevent invalid operations
- Stateful undo support

### 4. TextEditor (Receiver)
**Responsibilities**:
- Maintains the text content state
- Provides primitive operations (Write, DeleteLastNCharacters)
- Encapsulates content manipulation logic

**Key Features**:
- Immutable public interface (Content is read-only)
- Robust error handling with ArgumentOutOfRangeException
- Clean separation of concerns

### 5. CommandManager (Invoker)
**Responsibilities**:
- Executes commands after validation
- Maintains command history for undo operations
- Manages redo stack for previously undone commands
- Provides undo/redo functionality

**Key Features**:
- **Dual Stack Architecture**: Uses two stacks (`commands` and `undoneCommands`) for efficient undo/redo
- **Smart History Management**: Clears redo stack when new commands are executed
- **Validation Integration**: Only executes commands that pass `CanExecute()` check

## ?? Implementation Details

### Command History Management

The `CommandManager` uses a sophisticated dual-stack approach:

1. **Commands Stack**: Stores executed commands in reverse chronological order
2. **Undone Commands Stack**: Stores undone commands for potential redo operations

**Flow**:
- **Execute**: Command is validated, executed, and pushed to commands stack. Redo stack is cleared.
- **Undo**: Latest command is popped from commands stack, undone, and pushed to undone stack.
- **Redo**: Latest undone command is popped from undone stack, re-executed, and pushed back to commands stack.

### Validation Strategy

Each command implements `CanExecute()` to provide:
- **Input validation**: Ensures parameters are valid
- **State validation**: Checks if the operation is possible given current state
- **Prevents invalid operations**: CommandManager only executes valid commands

### Memory Management

- Commands store minimal state required for undo operations
- Stacks automatically handle memory cleanup as operations are performed
- No memory leaks from accumulated history (within reasonable usage)

## ?? Usage Examples

### Approach 1: Traditional Instantiation
```csharp
// Create components manually
TextEditor textEditor = new TextEditor();
CommandManager commandManager = new CommandManager();

// Execute commands
commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "Hello, "));
commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "World!"));

// Undo/Redo operations
commandManager.Undo();  // Removes "World!"
commandManager.Redo(); // Adds back "World!"
```

### Approach 2: Dependency Injection
```csharp
// Setup DI container
IServiceCollection services = new ServiceCollection();
services.AddCommandPatternDI();
var provider = services.BuildServiceProvider();

// Get services from container
var commandManager = provider.GetRequiredService<CommandManager>();
var textEditor = provider.GetRequiredService<TextEditor>();

// Use the same way as traditional approach
commandManager.ExecuteCommand(new WriteTextCommand(textEditor, "Hello, "));
```

## ?? Dependency Injection Integration

### DependencyExtensions Class

The `AddCommandPatternDI()` extension method configures the DI container:

```csharp
public static IServiceCollection AddCommandPatternDI(this IServiceCollection services)
{
    services.AddSingleton<TextEditor>();    // Shared state
    services.AddSingleton<CommandManager>(); // Shared command history
    return services;
}
```

### Design Decisions

**Why commands are NOT registered in DI**:
- Commands require runtime parameters (text content, character counts)
- DI container cannot determine what text to write or how many characters to delete
- Commands are created on-demand with specific parameters
- This maintains the flexibility and dynamic nature of the Command Pattern

**Why singletons are used**:
- **TextEditor**: Maintains application state that should be shared
- **CommandManager**: History should be consistent across the application

## ? Features

### Core Command Pattern Features
- ? **Command Encapsulation**: Each operation is wrapped in a command object
- ? **Undo/Redo Support**: Full reversible operation support
- ? **Decoupled Architecture**: Invoker doesn't know about specific receivers
- ? **Extensible Design**: Easy to add new command types

### Advanced Features
- ? **Input Validation**: Commands validate themselves before execution
- ? **Error Handling**: Robust error handling in receivers
- ? **History Management**: Intelligent command history with dual-stack approach
- ? **Dependency Injection**: Modern DI container integration
- ? **Memory Efficiency**: Minimal state storage in commands

### Demonstration Features
- ? **Comprehensive Testing**: Multiple undo/redo scenarios demonstrated
- ? **Both Approaches**: Shows traditional and DI-based usage
- ? **Edge Case Handling**: Demonstrates behavior at history boundaries

## ?? How to Run

1. **Prerequisites**: .NET 9 SDK installed
2. **Build the project**:
   ```bash
   dotnet build
   ```
3. **Run the demonstration**:
   ```bash
   dotnet run
   ```

The application will demonstrate:
- Text writing operations
- Multiple undo operations
- Multiple redo operations  
- Edge cases (undoing beyond history, redoing beyond available commands)
- State changes at each step

## ?? Learning Outcomes

This implementation demonstrates:

1. **Design Pattern Mastery**: Proper implementation of Command Pattern with all its benefits
2. **Modern C# Practices**: Use of readonly fields, property patterns, and null-conditional operators
3. **Dependency Injection**: Integration with Microsoft's DI container
4. **Error Handling**: Proper exception handling and validation
5. **SOLID Principles**: Single Responsibility, Open/Closed, and Dependency Inversion principles
6. **Memory Management**: Efficient use of collections and object lifecycle management

The code serves as an excellent example of how classic design patterns can be modernized with contemporary C# features and architectural patterns like dependency injection.