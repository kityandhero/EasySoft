// See https://aka.ms/new-console-template for more information

using EasySoft.Core.CacheCore.interfaces;
using EasySoft.Core.Dapper.Elegant.Assists;
using EasySoft.Core.Dapper.Elegant.Configure;
using EasySoft.Core.Hosting.Framework.Kernel.Assists;
using EasySoft.Core.Project.DataEntity.Dapper.Infrastructure.Entities;
using EasySoft.Simple.Dapper.Console;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Channels;

var hostBuilder = HostBuilderAssist.CreateBuilder(
    new ApplicationChannel().SetChannel(ChannelCollection.DapperTestApplication).GetChannel(),
    args
);

var host = hostBuilder.Build();

DapperElegantConfigurator.SetCacheOperator(host.Services.GetRequiredService<ICacheOperator>());

var author = EntityAssist.GetEntity<AccessWay>(1);

if (author != null)
{
    LoggerAssist.TraceData(author);

    // Console.WriteLine(JsonConvertAssist.SerializeObject(author));
}