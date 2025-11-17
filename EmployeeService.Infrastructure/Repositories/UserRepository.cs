using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EmployeeService.Domain.Entities;
using EmployeeService.Domain.Interfaces;
using EmployeeService.Infrastructure.Data;

namespace EmployeeService.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) { _db = db; }

        public IQueryable<User> Query() => _db.Users.AsQueryable();

        public async Task<User?> GetByIdAsync(Guid id) =>
            await _db.Users.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());

        public async Task AddAsync(User user) => await _db.Users.AddAsync(user);
        public void Update(User user) => _db.Users.Update(user);
        public void Remove(User user) => _db.Users.Remove(user);
    }
}
