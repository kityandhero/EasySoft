namespace EasySoft.UtilityTools.Core.Configures;

/// <summary>
/// IStartUpConfigure
/// </summary>
public interface IStartUpConfigure
{
    /// <summary>
    /// Init
    /// </summary>
    void Init(IConfiguration configuration);
}