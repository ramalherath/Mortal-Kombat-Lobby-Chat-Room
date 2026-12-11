using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLib;

namespace ContractsLib
{
    public class LobbyCallbackForwarder : ILobbyCallback
    {
        private readonly ILobbyCallback _clientCallback;

        public LobbyCallbackForwarder(ILobbyCallback clientCallback)
        {
            _clientCallback = clientCallback;
        }

        public void UpdateRoomState(
            List<Message> publicMessages,
            List<Message> privateMessages,
            List<SharedFile> publicFiles,
            List<SharedFile> privateFiles,
            List<Player> players)
        {
            _clientCallback.UpdateRoomState(publicMessages, privateMessages, publicFiles, privateFiles, players);
        }
    }

}
