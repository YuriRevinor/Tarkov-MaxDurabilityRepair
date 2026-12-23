using System.Reflection;
using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Repair;

namespace MaxDurabilityRepair.Server;

/// <summary>拦截带有专用维修商 ID 的请求，其余维修照常交给原版处理。</summary>
[Injectable]
public class TraderRepairPatch : AbstractPatch
{
    private static MaxDurabilityService _service = null!;

    public TraderRepairPatch(MaxDurabilityService service) => _service = service;

    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(RepairController), nameof(RepairController.TraderRepair));

    [PatchPrefix]
    public static bool Prefix(
        MongoId sessionID,
        TraderRepairActionDataRequest request,
        PmcData pmcData,
        ref ItemEventRouterResponse __result)
    {
        if (request.TraderId.ToString() != MaxDurabilityService.RepairerId)
        {
            return true;
        }

        __result = _service.Repair(sessionID, request, pmcData);
        return false;
    }
}

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class PatchLoader(TraderRepairPatch patch) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        patch.Enable();
        return Task.CompletedTask;
    }
}
