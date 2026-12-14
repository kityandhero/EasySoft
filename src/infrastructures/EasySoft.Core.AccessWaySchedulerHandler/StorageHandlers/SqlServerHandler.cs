using EasySoft.Core.Entities.Sql.Backbone.Models;
using EasySoft.Core.Sql.Assists;
using EasySoft.Core.Sql.Common;
using EasySoft.Core.Sql.Enums;
using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Interfaces;
using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.AccessWaySchedulerHandler.StorageHandlers;

internal class SqlServerHandler
{
    internal static void HandleMessageWithSqlServer(IAccessWayTransitiveMessage transitiveMessage)
    {
        // if (transitiveMessage.Ignore == Whether.Yes.ToInt())
        // {
        //     return;
        // }
        //
        // var guid = (transitiveMessage.GuidTag ?? "").Trim().Remove("-").ToLower();
        //
        // var accessWay = AccessWayGeneralAssist.GetByGuidTag(guid, false);
        //
        // if (accessWay == null)
        // {
        //     accessWay = new AccessWay
        //     {
        //         Name = transitiveMessage.Name ?? "",
        //         GuidTag = guid,
        //         RelativePath = transitiveMessage.RelativePath ?? "",
        //         Expand = transitiveMessage.Expand ?? "",
        //         ResultType = transitiveMessage.ResultType ?? "",
        //         Channel = transitiveMessage.TriggerChannel
        //     };
        //
        //     accessWay.AnalysisFillRelativeParentPath();
        //     accessWay.AnalysisFillRelativeParentPathLevel();
        //     accessWay.AnalysisFillRelativePathLevel();
        //
        //     var result = EntityAssist.AddUniquer(
        //         accessWay,
        //         new List<Condition<AccessWay>>
        //         {
        //             new()
        //             {
        //                 ConditionType = ConditionType.Eq,
        //                 Expression = one => one.GuidTag,
        //                 Value = guid
        //             }
        //         }
        //     );
        //
        //     if (!result.Success)
        //     {
        //         throw new UnhandledException(result.Message);
        //     }
        //
        //     AccessWayGeneralAssist.DoAfterAdd(result.Data);
        // }
        // else
        // {
        //     var pre = accessWay.GetClone();
        //
        //     accessWay.Name = transitiveMessage.Name ?? "";
        //     accessWay.RelativePath = transitiveMessage.RelativePath ?? "";
        //     accessWay.Expand = transitiveMessage.Expand ?? "";
        //     accessWay.ResultType = transitiveMessage.ResultType ?? "";
        //     accessWay.Channel = transitiveMessage.TriggerChannel;
        //
        //     accessWay.AnalysisFillRelativeParentPath();
        //     accessWay.AnalysisFillRelativeParentPathLevel();
        //     accessWay.AnalysisFillRelativePathLevel();
        //
        //     if (JsonConvertAssist.SerializeObject(pre) == JsonConvertAssist.SerializeObject(accessWay))
        //     {
        //         return;
        //     }
        //
        //     accessWay.UpdateTime = DateTime.Now;
        //
        //     var result = EntityAssist.UpdateSpecific(
        //         accessWay,
        //         new List<Expression<Func<AccessWay, object>>>
        //         {
        //             o => o.Name,
        //             o => o.RelativePath,
        //             o => o.RelativePathLevel,
        //             o => o.RelativeParentPath,
        //             o => o.RelativeParentPathLevel,
        //             o => o.Expand,
        //             o => o.ResultType,
        //             o => o.Channel,
        //             o => o.ModifyTime
        //         }
        //     );
        //
        //     if (!result.Success)
        //     {
        //         throw new UnhandledException(result.Message);
        //     }
        //
        //     AccessWayGeneralAssist.DoAfterUpdate(result.Data);
        // }
    }
}