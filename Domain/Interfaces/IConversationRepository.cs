using ChatSphere.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Interfaces
{
    public interface IConversationRepository
    {
        Task<Conversation?> GetByIdAsync(Guid conversationId);
        Task<List<Conversation>> GetUserConversationsAsync(Guid userId);
        Task<Conversation?> GetDirectConversationAsync(Guid userId1, Guid userId2);
        Task<Conversation> AddAsync(Conversation conversation);
        Task<ConversationParticipant> AddParticipantAsync(ConversationParticipant participant);
    }
}
