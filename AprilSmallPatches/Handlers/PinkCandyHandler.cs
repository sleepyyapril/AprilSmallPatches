using AprilSmallPatches.Config;
using InventorySystem.Items.Usables.Scp330;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using Random = UnityEngine.Random;

namespace AprilSmallPatches.Handlers;

public class PinkCandyHandler : CustomEventsHandler
{
    public override void OnPlayerInteractingScp330(PlayerInteractingScp330EventArgs ev)
    {
        var chance = AprilSmallPatches.Instance.Config.PinkCandyChancePercent;
        
        if (chance == 0)
            return;

        if (Random.Range(1, 100) <= chance)
            ev.CandyType = CandyKindID.Pink;
    }
}