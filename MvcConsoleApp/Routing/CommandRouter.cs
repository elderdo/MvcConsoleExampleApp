namespace MvcConsoleApp.Routing;

/// <summary>
/// CommandRouter is the "dispatcher" that handles the console application's main loop.
/// 
/// Instead of using multiple if/else statements to handle different commands, this class
/// uses a "routing table" pattern (similar to web frameworks like ASP.NET Core).
/// 
/// Here's how it works:
/// 1. User types a command at the console prompt (e.g., "list", "add John", "exit")
/// 2. CommandRouter parses the input into a command verb and argument
/// 3. It looks up the command in a dictionary (_routes) to find the right handler method
/// 4. The handler is called with the argument (if any)
/// 
/// WHY THIS APPROACH?
/// - Separates the WHAT (command parsing) from the HOW (what action to take)
/// - Makes it easy to add new commands—just add one line to the dictionary
/// - Keeps code organized and maintainable as the app grows
/// - Each controller method stays focused on one task (Single Responsibility)
/// </summary>
public class CommandRouter
{
    // Dictionary that maps each command (like "list", "add-person") to its handler method.
    // The handler is an Action<string?> that takes an optional argument (e.g., person ID).
    // This is the "routing table"—it decides which method to call for each command.
    private readonly Dictionary<AppCommand, Action<string?>> _routes;
    
    // Used to display messages to the user (welcome, errors, help text, etc.)
    private readonly MessageView _messageView;
    
    // Flag that controls the main loop. Set to false when user types "exit".
    private bool _isRunning = true;

    public CommandRouter(PersonController controller, MessageView messageView)
    {
        _messageView = messageView;

        // Build the routing table: map each AppCommand enum value to its handler method.
        // Most handlers come from the controller (List, Add, Show, Update, Delete).
        // Special cases like Help and Exit have inline handlers defined here.
        //
        // Example: When user types "list", CommandRouter finds AppCommand.List in this
        // dictionary and calls controller.List(null) since "list" takes no argument.
        _routes = new Dictionary<AppCommand, Action<string?>>
        {
            // Data operations (delegated to the PersonController)
            [AppCommand.List] = controller.List,                    // "list" → show all people
            [AppCommand.AddPerson] = controller.Add,                // "add-person" → add new person
            [AppCommand.ShowPerson] = controller.Show,              // "show-person <id>" → show one person
            [AppCommand.UpdatePerson] = controller.Update,          // "update-person <id>" → edit person
            [AppCommand.DeletePerson] = controller.Delete,          // "delete-person <id>" → remove person
            
            // UI operations (don't need a controller, handled inline)
            [AppCommand.Help] = _ => _messageView.ShowHelp(),      // "help" → display command list
                                                                     // The underscore (_) means we ignore the argument
            
            [AppCommand.Exit] = _ =>                                // "exit" → shut down the app
            {
                _messageView.ShowInfo("Goodbye!");
                _isRunning = false;                                 // Stop the while loop
            }
        };
    }

    /// <summary>
    /// The main application loop. Runs until the user types "exit".
    /// This is the heart of the console application—it continuously:
    /// 1. Shows the prompt
    /// 2. Waits for user input
    /// 3. Parses the command
    /// 4. Dispatches to the right handler
    /// </summary>
    public void RunLoop()
    {
        // Display welcome message
        _messageView.ShowWelcome();

        // Keep looping while the user hasn't exited (_isRunning is set to false by Exit command)
        while (_isRunning)
        {
            // Show the prompt and wait for input
            Console.Write("> ");
            var line = Console.ReadLine();
            
            // Skip empty lines (user just pressed Enter)
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Parse the input into two parts:
            // - parts[0] = the command verb (e.g., "list", "add-person", "show-person")
            // - parts[1] = everything after the first space (e.g., the person ID or name)
            // The Split parameters: ' ' (space separator), 2 (split into at most 2 parts),
            // RemoveEmptyEntries (ignore extra spaces)
            //
            // Examples:
            // "list" → parts = ["list"], verb = "list", arg = null
            // "show-person 42" → parts = ["show-person", "42"], verb = "show-person", arg = "42"
            // "add-person John Doe" → parts = ["add-person", "John Doe"], verb = "add-person", arg = "John Doe"
            var parts = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var verb = parts[0];
            var arg = parts.Length > 1 ? parts[1] : null;

            // Try to convert the text verb (like "list") into an AppCommand enum value.
            // This also supports short aliases: "ls" for "list", "?" for "help", etc.
            // TryParseCommand uses CommandExtensions to do the lookup with fuzzy matching.
            if (!CommandExtensions.TryParseCommand(verb, out var command))
            {
                // If the user typed an unrecognized command, show an error and loop back
                _messageView.ShowError($"Unknown command '{verb}'. Type 'help' for options.");
                continue;
            }

            // Look up the command in the routing table to find its handler method.
            // TryGetValue checks if the command exists in the dictionary and
            // returns the handler method in the 'handler' variable.
            if (_routes.TryGetValue(command, out var handler))
            {
                // Call the handler with the argument (might be null).
                // For example, if user typed "list", this calls controller.List(null)
                // If user typed "show-person 42", this calls controller.Show("42")
                handler(arg);
            }
        }
    }
}