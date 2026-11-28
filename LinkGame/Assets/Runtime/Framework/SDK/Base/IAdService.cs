using System;

namespace Kyrnel.Framework
{
    public interface IAdService
    {
        void PreloadRewardedVideo(string adUnitId);
        
        // onshow onload onerror onclose res.isend
        void ShowRewardedVideo(Action<bool> callback);
    }
}