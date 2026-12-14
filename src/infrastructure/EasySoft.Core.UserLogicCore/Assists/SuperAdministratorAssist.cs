using EasySoft.Core.UserLogicCore.Entities.implements;
using EasySoft.Core.UserLogicCore.Entities.Interfaces;
using EasySoft.UtilityTools.Core;
using EasySoft.UtilityTools.Standard;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Interfaces;
using EasySoft.UtilityTools.Standard.Result.Implements;

namespace EasySoft.Core.UserLogicCore.Assists;

/// <summary>
/// SuperUserAssist
/// </summary>
public static class SuperAdministratorAssist
{
    /// <summary>
    /// SignIn
    /// </summary>
    /// <param name="account">账户</param>
    /// <param name="authorities">权限集合</param>
    /// <returns></returns>
    public static ExecutiveResult<IConsumer> SuperSignIn(IAccount account, out IEnumerable<string> authorities)
    {
        if (account.AccountName != SuperConstCollection.SuperAdministrator)
        {
            authorities = new List<string>();

            return new ExecutiveResult<IConsumer>(ReturnCode.ParamError.ToMessage("超级用户名或密码错误"));
        }

        authorities = new List<string>
        {
            ConstCollection.SuperRoleGuidTag,
            ConstCollection.SelfGuidTag
        };

        return new ExecutiveResult<IConsumer>(ReturnCode.Ok)
        {
            Data = new Consumer().SetWhetherSuper(Whether.Yes)
        };
    }
}