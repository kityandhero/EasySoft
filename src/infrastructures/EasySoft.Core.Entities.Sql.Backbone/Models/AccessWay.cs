using EasySoft.Core.Entities.Sql.Common.Bases;
using EasySoft.UtilityTools.Standard.Attributes;
using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.Entities.Sql.Backbone.Models;

/// <summary>
/// 访问模块
/// </summary>
[AdvanceTableInformation("访问模块")]
[AdvanceTableMapper("access_way")]
public class AccessWay : AbstractFunctionEntity<AccessWay>, IAccessWayPure
{
    #region Properties

    /// <summary>
    /// 名称   
    /// </summary>
    [AdvanceColumnInformation("名称")]
    [AdvanceColumnMapper("name")]
    [AdvanceColumnLength(50)]
    [AdvanceColumnNational]
    public string Name { get; set; } = "";

    /// <summary>
    /// 识别标识
    /// </summary>
    [AdvanceColumnInformation("识别标识")]
    [AdvanceColumnMapper("guid_tag")]
    [AdvanceColumnLength(36)]
    [AdvanceColumnNational]
    public string GuidTag { get; set; } = "";

    /// <summary>
    /// 相对父级路径
    /// </summary>
    [AdvanceColumnInformation("相对父级路径")]
    [AdvanceColumnMapper("relative_parent_path")]
    [AdvanceColumnLength(800)]
    public string RelativeParentPath { get; set; } = "";

    /// <summary>
    /// 相对路径
    /// </summary>
    [AdvanceColumnInformation("相对路径")]
    [AdvanceColumnMapper("relative_path")]
    [AdvanceColumnLength(800)]
    public string RelativePath { get; set; } = "";

    /// <summary>
    /// 相对父级路径等级
    /// </summary>
    [AdvanceColumnInformation("相对父级路径等级")]
    [AdvanceColumnMapper("relative_parent_path_leve")]
    [AdvanceColumnLength(800)]
    public int RelativeParentPathLevel { get; set; }

    /// <summary>
    /// 相对路径等级
    /// </summary>
    [AdvanceColumnInformation("相对路径等级")]
    [AdvanceColumnMapper("relative_path_level")]
    [AdvanceColumnLength(800)]
    public int RelativePathLevel { get; set; }

    /// <summary>
    /// 扩展权限
    /// </summary>
    [AdvanceColumnInformation("扩展权限")]
    [AdvanceColumnMapper("expand")]
    [AdvanceColumnLength(500)]
    public string Expand { get; set; } = "";

    /// <summary>
    /// 结果类型
    /// </summary>
    [AdvanceColumnInformation("结果类型")]
    [AdvanceColumnMapper("result_type")]
    [AdvanceColumnLength(50)]
    public string ResultType { get; set; } = "";

    /// <summary>
    /// 分组
    /// </summary>
    [AdvanceColumnInformation("分组")]
    [AdvanceColumnMapper("group")]
    [AdvanceColumnLength(100)]
    public string Group { get; set; }

    /// <summary>
    /// Ip
    /// </summary>
    [AdvanceColumnInformation("Ip")]
    [AdvanceColumnMapper("ip")]
    [AdvanceColumnLength(50)]
    public string Ip { get; set; } = "";

    #endregion Properties
}