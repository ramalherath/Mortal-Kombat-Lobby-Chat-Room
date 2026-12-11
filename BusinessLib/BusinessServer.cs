using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractsLib;
using System.ServiceModel;
using System.Runtime.Serialization;
using DataLib;

namespace BusinessLib
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext = false)]
    internal class BusinessServer : BusinessServerInterface, BusinessServerDuplexInterface
    {
        private string dataURL = "net.tcp://localhost:8100/LobbyService";
        private string dataURLDuplex = "net.tcp://localhost:8100/LobbyServiceDuplex";

        private LobbyServerInterface cachedChannel;
        private LobbyServerDuplexInterface cachedDuplexChannel;

        /*Gets the data channel (LobbyServerInterface) for communication.
         This method ensures that the channel is cached and reused to avoid creating new connections on every call.*/
        private LobbyServerInterface GetDataChannel()
        {
            lock (this)
            {
                if (cachedChannel == null)
                {
                    NetTcpBinding tcp = new NetTcpBinding
                    {
                        Security = new NetTcpSecurity { Mode = SecurityMode.None },

                        OpenTimeout = TimeSpan.FromSeconds(30),
                        CloseTimeout = TimeSpan.FromSeconds(30),
                        ReceiveTimeout = TimeSpan.FromMinutes(10),
                        SendTimeout = TimeSpan.FromSeconds(30),

                        MaxReceivedMessageSize = int.MaxValue,
                        MaxBufferSize = int.MaxValue,
                        MaxBufferPoolSize = long.MaxValue,

                        TransferMode = TransferMode.Buffered
                    };

                    tcp.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
                    {
                        MaxStringContentLength = int.MaxValue,
                        MaxArrayLength = int.MaxValue,
                        MaxBytesPerRead = int.MaxValue,
                        MaxDepth = 64,
                        MaxNameTableCharCount = int.MaxValue
                    };

                    ChannelFactory<LobbyServerInterface> factory =
                        new ChannelFactory<LobbyServerInterface>(tcp, dataURL);
                    cachedChannel = factory.CreateChannel();
                }
                return cachedChannel;
            }
        }

        private LobbyServerDuplexInterface GetDuplexChannel()
        {
            lock (this)
            {
                if (cachedDuplexChannel == null)
                {
                    var callback = OperationContext.Current.GetCallbackChannel<ILobbyCallback>();

                    NetTcpBinding tcp = new NetTcpBinding
                    {
                        Security = new NetTcpSecurity { Mode = SecurityMode.None },

                        OpenTimeout = TimeSpan.FromSeconds(30),
                        CloseTimeout = TimeSpan.FromSeconds(30),
                        ReceiveTimeout = TimeSpan.FromMinutes(10),
                        SendTimeout = TimeSpan.FromSeconds(30),

                        MaxReceivedMessageSize = int.MaxValue,
                        MaxBufferSize = int.MaxValue,
                        MaxBufferPoolSize = long.MaxValue,

                        TransferMode = TransferMode.Buffered
                    };

                    tcp.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
                    {
                        MaxStringContentLength = int.MaxValue,
                        MaxArrayLength = int.MaxValue,
                        MaxBytesPerRead = int.MaxValue,
                        MaxDepth = 64,
                        MaxNameTableCharCount = int.MaxValue
                    };

                    var callbackHandler = new LobbyCallbackForwarder(callback);

                    var factory = new DuplexChannelFactory<LobbyServerDuplexInterface>(
                        new InstanceContext(callbackHandler), tcp, dataURLDuplex);


                    cachedDuplexChannel = factory.CreateChannel();
                }
                return cachedDuplexChannel;
            }
        }

        /*Allows a user to log in with their username.
         This method ensures the username is not empty or null.*/
        public bool Login(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            var data = GetDataChannel();
            return data.Login(username);
        }

        /*Allows a user to log out.
         This method ensures the username is not empty or null.*/
        public void Logout(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be empty.");
            var data = GetDataChannel();
            data.Logout(username);
        }

        /*Creates a new lobby room with a specified room name.
         Ensures the room name is not empty or null.*/
        public void CreateLobbyRoom(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName)) throw new ArgumentException("Room name cannot be empty.");
            var data = GetDataChannel();
            data.CreateLobbyRoom(roomName);
        }

        /*Allows a user to join a specific room.
         Ensures both the username and room name are valid and not empty.*/
        public void JoinRoom(string username, string roomName)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(roomName))
                throw new ArgumentException("Username and room name cannot be empty.");
            var data = GetDataChannel();
            data.JoinRoom(username, roomName);
        }

        /*Allows a user to leave their current room.
         Ensures the username is not empty or null.*/
        public void LeaveRoom(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be empty.");
            var data = GetDataChannel();
            data.LeaveRoom(username);
        }

        /*Sends a public message from one user to the rest of the room.
         Ensures both the sender's name and message content are valid and not empty.*/
        public void SendPublicMessage(string senderName, string messageContent)
        {
            if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(messageContent))
                throw new ArgumentException("Sender name and message content cannot be empty.");
            var data = GetDataChannel();
            data.SendPublicMessage(senderName, messageContent);
        }

        /*Sends a private message from one user to another.
         Ensures sender, recipient, and message content are valid and not empty.*/
        public void SendPrivateMessage(string senderName, string recipientName, string messageContent)
        {
            if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(recipientName) || string.IsNullOrWhiteSpace(messageContent))
                throw new ArgumentException("Sender, recipient, and message content cannot be empty.");
            var data = GetDataChannel();
            data.SendPrivateMessage(senderName, recipientName, messageContent);
        }

        /*Sends a public file from one user to the rest of the room.
         Ensures sender, file name, and file content are valid and not empty.*/
        public void SendPublicFile(string senderName, string fileName, byte[] file)
        {
            if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(fileName) || file == null)
                throw new ArgumentException("Sender name, file name, and file content cannot be empty.");
            var data = GetDataChannel();
            data.SendPublicFile(senderName, fileName, file);
        }

        /*Sends a private file from one user to another.
         Ensures sender, recipient, file name, and file content are valid and not empty.*/
        public void SendPrivateFile(string senderName, string recipientName, string fileName, byte[] file)
        {
            if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(recipientName) || string.IsNullOrWhiteSpace(fileName) || file == null)
                throw new ArgumentException("Sender, recipient, file name, and file content cannot be empty.");
            var data = GetDataChannel();
            data.SendPrivateFile(senderName, recipientName, fileName, file);
        }

        /*Retrieves the list of public files available to a user.
         Ensures the username is valid and not empty.*/
        public List<SharedFile> GetPublicFiles(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be empty.");
            var data = GetDataChannel();
            return data.GetPublicFiles(username) ?? new List<SharedFile>();
        }

        /*Retrieves the list of private files shared between two users.
         Ensures both the username and the other user's name are valid and not empty.*/
        public List<SharedFile> GetPrivateFiles(string username, string otherUser)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(otherUser))
                throw new ArgumentException("Username and other user cannot be empty.");
            var data = GetDataChannel();
            return data.GetPrivateFiles(username, otherUser) ?? new List<SharedFile>();
        }

        /*Retrieves the list of public messages sent in the system.
         Ensures the username is valid and not empty.*/
        public List<Message> GetPublicMessages(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be empty.");
            var data = GetDataChannel();
            return data.GetPublicMessages(username) ?? new List<Message>();
        }

        /*Retrieves the list of private messages between two users.
         Ensures both the username and other user are valid and not empty.*/
        public List<Message> GetPrivateMessages(string username, string otherUser)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(otherUser))
                throw new ArgumentException("Username and other user cannot be empty.");
            var data = GetDataChannel();
            return data.GetPrivateMessages(username, otherUser) ?? new List<Message>();
        }

        /*Retrieves a list of players in the room.
         Ensures the username is valid and not empty.*/
        public List<Player> GetPlayersInRoom(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be empty.");
            var data = GetDataChannel();
            return data.GetPlayersInRoom(username) ?? new List<Player>();
        }

        /*Retrieves a list of all lobby rooms.*/
        public List<LobbyRoom> GetLobbyRooms()
        {
            var data = GetDataChannel();
            return data.GetLobbyRooms() ?? new List<LobbyRoom>();
        }

        bool BusinessServerDuplexInterface.Login(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }

            return GetDuplexChannel().Login(username);
        }

        void BusinessServerDuplexInterface.Logout(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            GetDuplexChannel().Logout(username);
        }

        void BusinessServerDuplexInterface.CreateLobbyRoom(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName))
                throw new ArgumentException("Room name cannot be empty.");

            GetDuplexChannel().CreateLobbyRoom(roomName);
        }

        void BusinessServerDuplexInterface.JoinRoom(string username, string roomName)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(roomName))
                throw new ArgumentException("Room name cannot be empty.");

            GetDuplexChannel().JoinRoom(username, roomName);
        }

        void BusinessServerDuplexInterface.LeaveRoom(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            GetDuplexChannel().LeaveRoom(username);
        }

        void BusinessServerDuplexInterface.SendPublicMessage(string senderName, string messageContent)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                throw new ArgumentException("Sender name cannot be empty.");
            if (string.IsNullOrWhiteSpace(messageContent))
                throw new ArgumentException("Message cannot be empty.");

            GetDuplexChannel().SendPublicMessage(senderName, messageContent);
        }

        void BusinessServerDuplexInterface.SendPrivateMessage(string senderName, string recipientName, string messageContent)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                throw new ArgumentException("Sender name cannot be empty.");
            if (string.IsNullOrWhiteSpace(recipientName))
                throw new ArgumentException("Recipient name cannot be empty.");
            if (string.IsNullOrWhiteSpace(messageContent))
                throw new ArgumentException("Message cannot be empty.");

            GetDuplexChannel().SendPrivateMessage(senderName, recipientName, messageContent);
        }

        void BusinessServerDuplexInterface.SendPublicFile(string senderName, string fileName, byte[] file)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                throw new ArgumentException("Sender name cannot be empty.");
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name cannot be empty.");
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty.");

            GetDuplexChannel().SendPublicFile(senderName, fileName, file);
        }

        void BusinessServerDuplexInterface.SendPrivateFile(string senderName, string recipientName, string fileName, byte[] file)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                throw new ArgumentException("Sender name cannot be empty.");
            if (string.IsNullOrWhiteSpace(recipientName))
                throw new ArgumentException("Recipient name cannot be empty.");
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name cannot be empty.");
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty.");

            GetDuplexChannel().SendPrivateFile(senderName, recipientName, fileName, file);
        }

        List<Message> BusinessServerDuplexInterface.GetPublicMessages(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            return GetDuplexChannel().GetPublicMessages(username);
        }

        List<Message> BusinessServerDuplexInterface.GetPrivateMessages(string username, string otherUser)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(otherUser))
                throw new ArgumentException("Other user cannot be empty.");

            return GetDuplexChannel().GetPrivateMessages(username, otherUser);
        }

        List<SharedFile> BusinessServerDuplexInterface.GetPublicFiles(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            return GetDuplexChannel().GetPublicFiles(username);
        }

        List<SharedFile> BusinessServerDuplexInterface.GetPrivateFiles(string username, string otherUser)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(otherUser))
                throw new ArgumentException("Other user cannot be empty.");

            return GetDuplexChannel().GetPrivateFiles(username, otherUser);
        }

        List<Player> BusinessServerDuplexInterface.GetPlayersInRoom(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            return GetDuplexChannel().GetPlayersInRoom(username);
        }

        List<LobbyRoom> BusinessServerDuplexInterface.GetLobbyRooms()
        {
            return GetDuplexChannel().GetLobbyRooms();
        }
    }
}