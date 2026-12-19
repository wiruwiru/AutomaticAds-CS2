using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;

using AutomaticAds.Models;
using AutomaticAds.Services.Display;
using AutomaticAds.Services.Messages;

namespace AutomaticAds.Commands.Admin;

public class ReloadCommand
{
    private const string CommandName = "ads_reload";
    private const string Description = "Reloads the AutomaticAds plugin configuration.";

    private readonly BasePlugin _plugin;
    private readonly MessageFormatter _formatter;
    private readonly MessageDisplay _display;

    public ReloadCommand(BasePlugin plugin, MessageFormatter formatter, MessageDisplay display)
    {
        _plugin = plugin;
        _formatter = formatter;
        _display = display;
    }

    public void Register() => _plugin.AddCommand(CommandName, Description, Execute);

    private void Execute(CCSPlayerController? player, CommandInfo commandInfo)
    {
        if (player == null) return;

        string prefix = _formatter.FormatPrefix();
        if (!new RequiresPermissions(Utils.Constants.RootPermission).CanExecuteCommand(player))
        {
            _display.Show(player, $"{prefix} {_plugin.Localizer["NoPermissions"]}", DisplayRequest.Chat);
            return;
        }

        try
        {
            Server.ExecuteCommand($"css_plugins reload {_plugin.ModuleName}");
            commandInfo.ReplyToCommand($"{prefix} {_plugin.Localizer["Reloaded"]}");
        }
        catch (Exception exception)
        {
            commandInfo.ReplyToCommand($"{prefix} {_plugin.Localizer["FailedToReload"]}: {exception.Message}");
        }
    }
}
