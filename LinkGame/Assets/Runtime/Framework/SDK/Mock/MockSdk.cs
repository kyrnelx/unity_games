using System;
using UnityEngine;

namespace Kyrnel.Framework
{
    /// <summary>
    /// 编辑器与未适配平台使用的模拟实现：所有调用都直接返回成功，便于脱离真机调试。
    /// </summary>
    public class MockSdk : ISdk
    {
        public void OpenGameClub(string openlink = null, Action<bool> callback = null)
        {
            Debug.Log("[MockSdk] 模拟打开游戏圈。");
            callback?.Invoke(true);
        }

        public void PreloadRewardedVideo(string adUnitId)
        {
            Debug.Log($"[MockSdk] 模拟预加载激励视频（adUnitId={adUnitId}）。");
        }

        public void ShowRewardedVideo(Action<bool> callback)
        {
            Debug.Log("[MockSdk] 模拟播放激励视频，直接返回【完整观看】。");
            callback?.Invoke(true);
        }
    }
}
