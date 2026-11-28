using System;

namespace Kyrnel.Framework
{
    public interface IGameClubeService
    {
        void OpenGameClub(string openlink = null, Action<bool> callback = null);
    }
}