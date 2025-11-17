using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using EmployeeService.Domain.Interfaces;
using EmployeeService.Domain.Entities;
using EmployeeService.Application.DTOs;
using EmployeeService.Infrastructure.Services; // for ITokenService & IEventPublisher

namespace EmployeeService.Application.Services
{
    // AuthService: repository + unitofwork + token service + event publisher ইঞ্জেকশন
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IUnitOfWork _uow;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IEventPublisher _eventPublisher;

        public AuthService(
            IUserRepository userRepo,
            IUnitOfWork uow,
            ITokenService tokenService,
            IEventPublisher eventPublisher)
        {
            _userRepo = userRepo;
            _uow = uow;
            _passwordHasher = new PasswordHasher<User>();
            _tokenService = tokenService;
            _eventPublisher = eventPublisher;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            // সহজ ভ্যালিডেশন
            var existing = await _userRepo.GetByEmailAsync(dto.Email);
            if (existing != null) throw new InvalidOperationException("Email already registered.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepo.AddAsync(user);
            await _uow.SaveChangesAsync();

            // JWT token generate
            var token = _tokenService.GenerateToken(user);

            // Publish UserRegisteredEvent (via EventPublisher)
            await _eventPublisher.PublishUserRegisteredAsync(user);

            return new AuthResultDto
            {
                UserId = user.Id,
                Token = token,
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public async Task<AuthResultDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null) return null;

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (verify == PasswordVerificationResult.Failed) return null;

            var token = _tokenService.GenerateToken(user);

            return new AuthResultDto
            {
                UserId = user.Id,
                Token = token,
                FullName = user.FullName,
                Email = user.Email
            };
        }
    }
}
