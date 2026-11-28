namespace MvcConsoleApp.Routing;

/// <summary>
/// Parses raw CLI lines into (Command, Argument) pairs and dispatches via a route table.
/// </summary>
public class CommandRouter
{
    private readonly Dictionary<AppCommand, Action<string?>> _routes;
    private readonly MessageView _messageView;
    private bool _isRunning = true;

    public CommandRouter(PersonController controller, MessageView messageView)
    {
        _messageView = messageView;

        _routes = new Dictionary<AppCommand, Action<string?>>
        {
            [AppCommand.List] = controller.List,
            [AppCommand.AddPerson] = controller.Add,
            [AppCommand.ShowPerson] = controller.Show,
            [AppCommand.UpdatePerson] = controller.Update,
            [AppCommand.DeletePerson] = controller.Delete,
            [AppCommand.Help] = _ => _messageView.ShowHelp(),
            [AppCommand.Exit] = _ =>
            {
                _messageView.ShowInfo("Goodbye!");
                _isRunning = false;
            }
        };
    }

    public void RunLoop()
    {
        _messageView.ShowWelcome();

        while (_isRunning)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var verb = parts[0];
            var arg = parts.Length > 1 ? parts[1] : null;

            if (!CommandExtensions.TryParseCommand(verb, out var command))
            {
                _messageView.ShowError($"Unknown command '{verb}'. Type 'help' for options.");
                continue;
            }

            if (_routes.TryGetValue(command, out var handler))
            {
                handler(arg);
            }
        }
    }
}