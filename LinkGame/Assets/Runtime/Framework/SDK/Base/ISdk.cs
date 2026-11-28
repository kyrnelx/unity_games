namespace Kyrnel.Framework
{
    /// <summary>
    /// SDK 服务聚合接口：把广告与游戏圈能力组合成平台实现需要提供的完整能力集。
    /// </summary>
    public interface ISdk : IAdService, IGameClubeService
    {
    }
}
