using ChatSphere.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Interfaces
{
    public interface IMessageRepository
    {
        Task<Message> AddAsync(Message message);
        Task<List<Message>> GetConversationMessagesAsync(Guid conversationId, int skip, int take);
        Task<int> GetUnreadCountAsync(Guid conversationId, Guid userId, DateTime? lastReadAt);
    }
}
