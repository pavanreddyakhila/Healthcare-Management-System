using Healthcare.API.DTOs;
using Healthcare.API.Models;

namespace Healthcare.API.Services
{
    public interface IAuthService
    {
        string Login(LoginDto dto);
        User Register(RegisterDto dto);
    }
}
