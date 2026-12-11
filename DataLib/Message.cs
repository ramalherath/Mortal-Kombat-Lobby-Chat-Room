using System;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class Message
    {
        [DataMember]
        private Player sender;

        [DataMember]
        private Player recipient;

        [DataMember]
        private string messageContent;

        [DataMember]
        private string id;

        [DataMember]
        private DateTime sentAtUtc;

        public Message(Player sender, Player recepient = null, string messageContent = null)
        {
            this.sender = sender;
            this.recipient = recepient;
            this.messageContent = messageContent;

            id = Guid.NewGuid().ToString("N");
            sentAtUtc = DateTime.UtcNow;
        }

        public Player Sender => sender;
        public Player Recipient => recipient;
        public string Content => messageContent;

        public string Id => id;
        public DateTime SentAtUtc => sentAtUtc;

        public override string ToString()
        {
                return $" {sender.Name}: {messageContent}";
        }
    }
}
