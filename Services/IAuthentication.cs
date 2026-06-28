using System;
using RiskManagement.DTOs;
using RiskManagement.Models;

namespace RiskManagement.Services;

public interface IAuthentication
{
    Task<User?> RegisterAsync(UserDto userDto);
    Task<TokenResponseDto?> LoginAsync(UserDto userDto);
    Task<TokenResponseDto?> RefreshToken(RefreshTokenRequestDto tokenRequestDto);
}
