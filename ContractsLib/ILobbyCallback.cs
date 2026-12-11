using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using DataLib;

namespace ContractsLib
{
    [ServiceContract]
    public interface ILobbyCallback
    {
        [OperationContract(IsOneWay = true)]
        void UpdateRoomState(List<Message> publicMessages, List<Message> privateMessages, List<SharedFile> publicFiles, List<SharedFile> privateFiles, List<Player> players);
    }
}
