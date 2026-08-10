using ChatSphere.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Entities
{
    public class Message
    {
        public Guid MessageId { get; set; } = Guid.NewGuid(); 
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public Guid ConversationId { get; set; }
        public Conversation Conversation { get; set; } = null!;

        public Guid SenderId { get; set; }
        public User Sender { get; set; } = null!;

        public string Content { get; set; } = string.Empty;
        public MessageStatus Status { get; set; } = MessageStatus.Sent;
    }
}
