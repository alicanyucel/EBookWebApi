using E_Book.Application.Features.Auth.Login;
using E_Book.Domain.Entities;

namespace E_Book.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
