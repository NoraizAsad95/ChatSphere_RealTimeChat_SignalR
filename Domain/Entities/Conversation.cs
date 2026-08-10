using ChatSphere.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Entities
{
    public class Conversation
    {
        public Guid ConversationId { get; set; } = Guid.NewGuid(); 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Title { get; set; }  // Only used for Group chats
        public ConversationType Type { get; set; }

        // Navigation properties
        public ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
