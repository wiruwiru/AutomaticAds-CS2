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
using AutomaticAds.Services.JoinLeave;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds;

[MinimumApiVersion(381)]
public class AutomaticAdsBase : BasePlugin, IPluginConfig<BaseConfig>
{
    public override string ModuleName => "AutomaticAds";
    public override string ModuleVersion => "1.3.0";
    public override string ModuleAuthor => "luca.uy";
    public override string ModuleDescription => "Send automatic messages to the chat and play a sound alert for users to see the message.";

    private readonly MapStateManager _mapState = new();
    private PlayerInfoManager _playerInfo = null!;
    private CenterHtmlService _centerHtml = null!;
    private ScreenTextService _screenText = null!;
    private AdService _adService = null!;
    private WelcomeService _welcomeService = null!;
    private TimerManager _timerManager = null!;
    private JoinLeaveService _joinLeaveService = null!;

    public required BaseConfig Config { get; set; }

    public void OnConfigParsed(BaseConfig config)
    {
        ConfigValidator.ValidateConfig(config);
        Config = config;
        Utils.Logger.Config = config;
    }

    public override void Load(bool hotReload)
    {
        var formatter = new MessageFormatter(Config, new ServerVariableProvider(Config, _mapState));
        _playerInfo = new PlayerInfoManager(Config, new IPQueryService(ModuleDirectory));
        _centerHtml = new CenterHtmlService(Config, this);
        _screenText = new ScreenTextService(Config, this);
        var display = new MessageDisplay(_centerHtml, _screenText);
        var adDelivery = new AdDelivery(Config, formatter, _playerInfo, display);

        _adService = new AdService(Config, new AdEligibility(_mapState), adDelivery, this);
        _timerManager = new TimerManager(this);
        _welcomeService = new WelcomeService(Config, formatter, _timerManager, _playerInfo, display);
        _joinLeaveService = new JoinLeaveService(Config, _playerInfo, new JoinLeaveBroadcaster(formatter, _playerInfo), this);

        EnableFeatures();
        RegisterListeners();
        new ReloadCommand(this, formatter, display).Register();
        new TriggerAdCommands(this, Config, adDelivery).Register();

        if (!string.IsNullOrWhiteSpace(Server.MapName)) OnMapStart(Server.MapName);
    }

    public override void Unload(bool hotReload)
    {
        _adService.Disable();
        _timerManager.KillAllTimers();
        _joinLeaveService.Disable();
        _centerHtml.Disable();
        _screenText.Disable();
        _playerInfo.ForgetAll();
    }

    private void EnableFeatures()
    {
        _centerHtml.Enable();
        _screenText.Enable();
        _adService.Enable();
        if (Config.EnableJoinLeaveMessages) _joinLeaveService.Enable();
    }

    private void RegisterListeners()
    {
        RegisterListener<Listeners.OnMapStart>(OnMapStart);
        RegisterListener<Listeners.OnMapEnd>(OnMapEnd);
        RegisterListener<Listeners.OnTick>(_centerHtml.OnTick);

        RegisterEventHandler<EventPlayerConnectFull>(OnPlayerFullConnect);
        RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnectPre, HookMode.Pre);
        RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnect);
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeathPre, HookMode.Pre);
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeathPost);
        RegisterEventHandler<EventPlayerSpawn>(OnPlayerSpawn);
    }

    private void OnMapStart(string mapName)
    {
        _mapState.OnMapStart(mapName);
        _adService.OnMapStart();
    }

    private void OnMapEnd()
    {
        _centerHtml.OnMapEnd();
        _screenText.RemoveAll();
        _playerInfo.ForgetAll();
    }

    private HookResult OnPlayerFullConnect(EventPlayerConnectFull @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (!player.IsValidPlayer()) return HookResult.Continue;

        _playerInfo.GetInfo(player!);
        Server.NextFrame(() =>
        {
            if (!player.IsValidPlayer()) return;

            _joinLeaveService.OnPlayerConnected(player!);
            _welcomeService.SendWelcomeMessage(player!);
        });
        return HookResult.Continue;
    }

    private HookResult OnPlayerDisconnectPre(EventPlayerDisconnect @event, GameEventInfo info)
    {
        _joinLeaveService.SuppressDefaultDisconnectMessage(info);
        return HookResult.Continue;
    }

    private HookResult OnPlayerDisconnect(EventPlayerDisconnect @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (!player.IsValidPlayer()) return HookResult.Continue;

        _joinLeaveService.OnPlayerDisconnected(player!);
        _welcomeService.OnPlayerDisconnect(player!);
        _centerHtml.Stop(player!);
        _screenText.OnPlayerDisconnect(player!);
        _playerInfo.Forget(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerDeathPre(EventPlayerDeath @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _adService.OnPlayerDeath(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerDeathPost(EventPlayerDeath @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _screenText.Hide(player!);
        return HookResult.Continue;
    }

    private HookResult OnPlayerSpawn(EventPlayerSpawn @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player.IsValidPlayer()) _centerHtml.OnPlayerSpawn(player!);
        return HookResult.Continue;
    }
}
