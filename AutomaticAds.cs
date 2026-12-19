using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;

using AutomaticAds.Commands.Admin;
using AutomaticAds.Commands.Player;
using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Services;
using AutomaticAds.Services.Ads;
using AutomaticAds.Services.Display;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds;

[MinimumApiVersion(381)]
public class AutomaticAdsBase : BasePlugin, IPluginConfig<BaseConfig>
{
    private const string LogCategory = "Core";

    public override string ModuleName => "AutomaticAds";
    public override string ModuleVersion => "1.3.0";
    public override string ModuleAuthor => "luca.uy";
    public override string ModuleDescription => "Send automatic messages to the chat and play a sound alert for users to see the message.";

    private readonly MapStateManager _mapState = new();
    private AdService? _adService;
    private AdDelivery? _adDelivery;
    private WelcomeService? _welcomeService;
    private JoinLeaveService? _joinLeaveService;
    private CenterHtmlService? _centerHtml;
    private ScreenTextService? _screenText;
    private MessageDisplay? _display;
    private PlayerInfoManager? _playerInfo;
    private MessageFormatter? _messageFormatter;
    private TimerManager? _timerManager;

    public required BaseConfig Config { get; set; }

    public override void Load(bool hotReload)
    {
        Utils.Logger.LogDebug(LogCategory, $"Loading AutomaticAds v{ModuleVersion}, hotReload={hotReload}");
        InitializeServices();
        RegisterEventHandlers();
        RegisterCommands();

        if (!string.IsNullOrWhiteSpace(Server.MapName))
        {
            _mapState.OnMapStart(Server.MapName);
            OnMapStart(Server.MapName);
        }
    }

    public void OnConfigParsed(BaseConfig config)
    {
        ConfigValidator.ValidateConfig(config);
        Config = config;
        Utils.Logger.Config = config;
    }

    private void InitializeServices()
    {
        _timerManager = new TimerManager(this);
        _messageFormatter = new MessageFormatter(Config, new ServerVariableProvider(Config, _mapState));
        _playerInfo = new PlayerInfoManager(Config, new IPQueryService(ModuleDirectory));
        _centerHtml = new CenterHtmlService(Config, this);
        _screenText = new ScreenTextService(Config, this);
        _display = new MessageDisplay(_centerHtml, _screenText);

        _adDelivery = new AdDelivery(Config, _messageFormatter, _playerInfo, _display);
        _adService = new AdService(Config, new AdEligibility(_mapState), _adDelivery, this);
        _welcomeService = new WelcomeService(Config, _messageFormatter, _timerManager, _playerInfo, _display);
        _joinLeaveService = new JoinLeaveService(Config, _messageFormatter, _playerInfo, _timerManager);

        _centerHtml.Enable();
        _screenText.Enable();
        _adService.Enable();
    }

    private void RegisterEventHandlers()
    {
        RegisterListener<Listeners.OnMapStart>(_mapState.OnMapStart);
        RegisterListener<Listeners.OnMapStart>(OnMapStart);
        RegisterListener<Listeners.OnMapEnd>(OnMapEnd);
        RegisterListener<Listeners.OnTick>(_centerHtml!.OnTick);

        RegisterEventHandler<EventPlayerConnectFull>(OnPlayerFullConnect);
        RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnectPre, HookMode.Pre);
        RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnect);
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeathPre, HookMode.Pre);
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeathPost);
        RegisterEventHandler<EventPlayerSpawn>(OnPlayerSpawn);
    }

    private void RegisterCommands()
    {
        new ReloadCommand(this, _messageFormatter!, _display!).Register();
        new TriggerAdCommands(this, Config, _adDelivery!).Register();
    }

    private void OnMapStart(string mapName) => _adService?.OnMapStart();

    private void OnMapEnd()
    {
        _centerHtml?.OnMapEnd();
        _playerInfo?.ForgetAll();
        _screenText?.RemoveAll();
    }

    private HookResult OnPlayerFullConnect(EventPlayerConnectFull @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (!player.IsValidPlayer()) return HookResult.Continue;

        _playerInfo!.GetInfo(player!);
        Server.NextFrame(() =>
        {
            if (!player.IsValidPlayer()) return;

            if (Config.EnableJoinLeaveMessages) _joinLeaveService?.HandlePlayerJoin(player!);
            _welcomeService?.SendWelcomeMessage(player!);
        });
        return HookResult.Continue;
    }

    private HookResult OnPlayerDisconnectPre(EventPlayerDisconnect @event, GameEventInfo info)
    {
        if (Config.EnableJoinLeaveMessages) info.DontBroadcast = true;
        return HookResult.Continue;
    }

    private HookResult OnPlayerDisconnect(EventPlayerDisconnect @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (!player.IsValidPlayer()) return HookResult.Continue;

        _centerHtml?.Stop(player!);
        _joinLeaveService?.HandlePlayerLeave(player!);
        _playerInfo?.Forget(player!);
        _welcomeService?.OnPlayerDisconnect(player!);
        _joinLeaveService?.OnPlayerDisconnect(player!);
        _screenText?.OnPlayerDisconnect(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerDeathPre(EventPlayerDeath @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _adService?.OnPlayerDeath(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerDeathPost(EventPlayerDeath @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _screenText?.Hide(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerSpawn(EventPlayerSpawn @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _centerHtml?.OnPlayerSpawn(player!);
        return HookResult.Continue;
    }

    public override void Unload(bool hotReload)
    {
        _timerManager?.KillAllTimers();
        _adService?.Disable();
        _centerHtml?.Disable();
        _screenText?.Disable();
        _playerInfo?.ForgetAll();
    }
}
