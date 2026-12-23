using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Utils;

namespace MaxDurabilityRepair.Server;

[Injectable(TypePriority = OnLoadOrder.Routers + 1)]
public class PricingRouter(JsonUtil jsonUtil, MaxDurabilityService service)
    : StaticRouter(
        jsonUtil,
        [
            new RouteAction(
                "/maxdurabilityrepair/pricing",
                (url, info, sessionId, output, cancellationToken) =>
                    ValueTask.FromResult<object>(System.Text.Json.JsonSerializer.Serialize(service.GetClientPricing(sessionId)))),
        ]);
