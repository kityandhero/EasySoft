using EasySoft.Core.AuthenticationCore.Assists;
using EasySoft.Core.DynamicConfig.Assists;
using EasySoft.Core.Web.Framework.Kernel.ExtensionMethods;
using EasySoft.UtilityTools.AspNetCore.Extensions;

namespace EasySoft.Simple.Single.Application.Areas.AuthTest.Controllers;

/// <summary>
/// TokenAuth
/// </summary>
public class TokenAuthController : AreaControllerCore
{
    /// <summary>
    /// GenerateToken
    /// </summary>
    /// <returns></returns>
    public IActionResult GenerateToken()
    {
        var token = 123456.ToToken();

        var authenticationConfigureAssist = ServiceProviderAssist.Resolve<AuthenticationConfigureAssist>();

        return this.Success(
            new
            {
                tokenMode = FlagAssist.TokenMode,
                token,
                expires = DynamicConfigAssist.GetTokenExpires(),
                tokenServerDump = authenticationConfigureAssist.GetTokenServerDumpSwitch(),
                tokenParseFromUrlSwitch = authenticationConfigureAssist.GetTokenParseFromUrlSwitch(),
                tokenParseFromCookieSwitch = authenticationConfigureAssist.GetTokenParseFromCookieSwitch()
            }
        );
    }

    /// <summary>
    /// GetToken
    /// </summary>
    /// <returns></returns>
    public IActionResult GetToken()
    {
        var token = HttpContext.GetToken();

        var authenticationConfigureAssist = ServiceProviderAssist.Resolve<AuthenticationConfigureAssist>();

        return this.Success(
            new
            {
                tokenMode = FlagAssist.TokenMode,
                token,
                expires = DynamicConfigAssist.GetTokenExpires(),
                tokenServerDump = authenticationConfigureAssist.GetTokenServerDumpSwitch(),
                tokenParseFromUrlSwitch = authenticationConfigureAssist.GetTokenParseFromUrlSwitch(),
                tokenParseFromCookieSwitch = authenticationConfigureAssist.GetTokenParseFromCookieSwitch()
            }
        );
    }

    /// <summary>
    /// NeedAuth
    /// </summary>
    /// <returns></returns>
    [Operator]
    public IActionResult NeedAuth()
    {
        return this.Success(
            new
            {
                time = DateTime.Now.ToUnixTime()
            }
        );
    }

    /// <summary>
    /// 错误配置示例：匿名用户不支持鉴权, 请修复程序（配置登录验证）
    /// </summary>
    /// <returns></returns>
    [Permission("356316bbf81e4cda93ab9a1238765878")]
    public IActionResult ConfigErrorPermission()
    {
        return this.Success(
            new
            {
                time = DateTime.Now.ToUnixTime()
            }
        );
    }

    /// <summary>
    /// NeedPermission
    /// </summary>
    /// <returns></returns>
    [Operator]
    [Permission("356316bbf81e4cda93ab9a1238765875")]
    public IActionResult NeedPermission()
    {
        return this.Success(
            new
            {
                time = DateTime.Now.ToUnixTime()
            }
        );
    }
}