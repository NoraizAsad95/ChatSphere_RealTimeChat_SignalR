using ChatSphere.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChatSphere.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid userId);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> SearchByNameAsync(string searchTerm);
        Task<User> AddAsync(User user);
        Task UpdateAsync(User user);
        Task<bool> EmailExistsAsync(string email);
    }
}
