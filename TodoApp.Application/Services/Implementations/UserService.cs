using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TodoApp.Application.DTOs.User;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Contracts.Interfaces;

namespace TodoApp.Application.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _repo;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;

        public UserService(
                IUserRepo repo,
                IMapper mapper,
                ITokenService tokenService
                )
        {
            _repo = repo;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<UserDto>(entity);
        }
        public async Task<Guid> CreateAsync(RegisterRequestDto request)
        {
            var user = _mapper.Map<Domain.Models.User>(request);
            await _repo.AddAsync(user);

            return Guid.Parse(user.Id); // IdentityUser içerisinde guid, string olarak tutuluyor.
        }

        public async Task<string> LoginAsync(LoginRequestDto? request)
        {
            var userByEmail = await _repo.GetByEmailAsync(request.Email);
            if (userByEmail == null) throw new Exception("Email not found ");

            var isValid = await _repo.CheckPasswordAsync(userByEmail, request.Password);
            if (!isValid) throw new Exception("Password is not correct");

            return _tokenService.GenerateToken(userByEmail.Id, userByEmail.Email, userByEmail.Role.ToString());
        }
    }
}
