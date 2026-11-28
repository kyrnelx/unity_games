namespace Kyrnel.Framework
{
    /// <summary>
    /// SDK 服务总入口：按编译目标选择具体实现。
    /// 编辑器使用 <see cref="MockSdk"/>，WebGL（微信小游戏，定义了 WECHAT）使用 <see cref="WeChatSdk"/>，
    /// 其余目标回退到 <see cref="MockSdk"/>，保证 <see cref="Sdk"/> 永不为 null。
    /// </summary>
    public class SdkManager
    {
        /// <summary>当前编译目标对应的 SDK 服务实现。</summary>
        public ISdk Sdk { get; private set; }

        public void Initialize()
        {
            if (Sdk != null)
            {
                return;
            }

#if UNITY_EDITOR
            Sdk = new MockSdk();

#elif WECHAT
            Sdk = new WeChatSdk();
#elif ALIPAY
            Sdk = new AlipaySdk();
#else
            // 未适配的平台：回退到模拟实现，避免调用方拿到 null
            Sdk = new MockSdk();
#endif
        }
    }
}
