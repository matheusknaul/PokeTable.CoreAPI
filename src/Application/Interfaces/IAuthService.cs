using Application.Dtos;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<> LoginAsync(SessionRequestDto dto);

    Task<SendEmailResponseDto> SendByApiAsync(string email);
}