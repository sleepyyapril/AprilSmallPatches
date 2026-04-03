using System;
using AprilSmallPatches.Config;
using AprilSmallPatches.Handlers;
using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace AprilSmallPatches;

public class AprilSmallPatches : Plugin
{
    public override string Name => "AprilSmallPatches";
    
    public override string Description => "Handles random, small patches.";

    public override string Author => "sleepyyapril";
    
    public override Version Version { get; } = new(1, 0, 0, 0);

    public override Version RequiredApiVersion { get; } = new (LabApiProperties.CompiledVersion);
    
    public static AprilSmallPatches Instance { get; set; }
    
    public PatchesConfig Config { get; set; }
    
    private PinkCandyHandler PinkCandyHandler { get; } = new();
    private InventoryCardHandler InventoryCardHandler { get; } = new();

    public override void Enable()
    {
        Instance = this;
        
        CustomHandlersManager.RegisterEventsHandler(PinkCandyHandler);
        CustomHandlersManager.RegisterEventsHandler(InventoryCardHandler);
    }

    public override void Disable()
    {
        CustomHandlersManager.UnregisterEventsHandler(PinkCandyHandler);
        CustomHandlersManager.UnregisterEventsHandler(InventoryCardHandler);
    }

    public override void LoadConfigs()
    {
        base.LoadConfigs();
        
        Config = this.LoadConfig<PatchesConfig>("patches_config.yml");
    }
}