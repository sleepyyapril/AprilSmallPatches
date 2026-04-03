using Interactables.Interobjects.DoorUtils;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;

namespace AprilSmallPatches.Handlers;

public class InventoryCardHandler : CustomEventsHandler
{
    public override void OnPlayerInteractingDoor(PlayerInteractingDoorEventArgs ev)
    {
        if (ev.CanOpen)
            return;
        
        foreach (var item in ev.Player.Items)
        {
            if (item is not KeycardItem)
                continue;

            var requester = ev.Door.Base;

            ev.CanOpen = item.Base is IDoorPermissionProvider itemProvider &&
                         requester.PermissionsPolicy.CheckPermissions(itemProvider.GetPermissions(requester));
        }
    }
}