using EasySoft.Core.AdvanceTrace.Attributes;
using EasySoft.Core.Web.Framework.Kernel.Test.Common;

namespace EasySoft.Core.Web.Framework.Kernel.Test.Controllers;

public class AdvanceTraceController : ControllerCore
{
    [TraceRecord]
    public ActionResult TestTrace()
    {
        return Content("success");
    }
}