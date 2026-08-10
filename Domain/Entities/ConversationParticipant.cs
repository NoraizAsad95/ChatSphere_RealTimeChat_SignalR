using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Entities
{
    public class ConversationParticipant 
    {
        public Guid ConversationParticipantId { get; set; } = Guid.NewGuid();
        public Guid ConversationId { get; set; }
        public Conversation Conversation { get; set; } = null!;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        // Tracks read status PER USER (important!)
        public DateTime? LastReadAt { get; set; }
    }
}
