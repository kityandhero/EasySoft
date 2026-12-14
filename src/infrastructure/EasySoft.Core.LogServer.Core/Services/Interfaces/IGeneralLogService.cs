using EasySoft.Core.LogServer.Core.DataTransferObjects;
using EasySoft.UtilityTools.Core.Services;

namespace EasySoft.Core.LogServer.Core.Services.Interfaces;

/// <summary>
/// IGeneralLogService
/// </summary>
public interface IGeneralLogService : IBusinessService
{
    /// <summary>
    /// PageListAsync
    /// </summary>
    /// <param name="generalLogSearchDto"></param>
    /// <returns></returns>
    public Task<PageListResult<IGeneralLogStore>> PageListAsync(GeneralLogSearchDto generalLogSearchDto);

    /// <summary>
    /// SaveAccessWayModelAsync
    /// </summary>
    /// <param name="generalLogTransitiveMessage"></param>
    /// <returns></returns>
    Task SaveAsync(IGeneralLogTransitiveMessage generalLogTransitiveMessage);
}