using System;
using UnityEngine;

namespace LinkGame
{
    /// <summary>
    /// 场景中的 SDK 入口组件：初始化框架层的 <see cref="Kyrnel.Framework.SdkManager"/>，
    /// 并给玩法 / UI 代码提供激励视频与游戏圈的统一调用点。
    /// </summary>
    public class SdkManager : MonoBehaviour
    {
        private readonly Kyrnel.Framework.SdkManager _sdkManager = new Kyrnel.Framework.SdkManager();

        private void Awake()
        {
            _sdkManager.Initialize();
        }

        /// <summary>打开游戏圈。</summary>
        public void OpenGameClub()
        {
            _sdkManager.Sdk.OpenGameClub();
        }

        /// <summary>播放激励视频，回调参数表示是否完整观看。</summary>
        public void OpenAd(Action<bool> callback)
        {
            _sdkManager.Sdk.ShowRewardedVideo(callback);
        }
    }
}
