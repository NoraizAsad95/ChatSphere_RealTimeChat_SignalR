using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Entities
{
    public class User 
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }

        
        public bool IsOnline { get; set; } = false;
        public DateTime? LastSeenAt { get; set; }

        // Navigation properties
        public ICollection<ConversationParticipant> Conversations { get; set; } = new List<ConversationParticipant>();
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    }
}
