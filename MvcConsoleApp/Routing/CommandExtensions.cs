
/// <summary>
/// Extension methods for converting between CLI strings and AppCommand enum values.
/// </summary>
public static class CommandExtensions
{
    public static string GetVerb(this AppCommand command)
    {
        var field = typeof(AppCommand).GetField(command.ToString());
        var attr = field?.GetCustomAttribute<DescriptionAttribute>();
        return attr?.Description ?? command.ToString().ToLowerInvariant();
    }

    public static CommandMetaAttribute? GetMeta(this AppCommand command)
    {
        var field = typeof(AppCommand).GetField(command.ToString());
        return field?.GetCustomAttribute<CommandMetaAttribute>();
    }

    public static bool TryParseCommand(string? input, out AppCommand command)
    {
        command = default;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var normalized = input.Trim().ToLowerInvariant();

        foreach (AppCommand candidate in Enum.GetValues<AppCommand>())
        {
            if (candidate.GetVerb().Equals(normalized, StringComparison.OrdinalIgnoreCase))
            {
                command = candidate;
                return true;
            }

            var meta = candidate.GetMeta();
            if (meta != null && meta.Alias.Equals(normalized, StringComparison.OrdinalIgnoreCase))
            {
                command = candidate;
                return true;
            }
        }

        return false;
    }
}