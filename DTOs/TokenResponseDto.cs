using System;

namespace RiskManagement.DTOs;

/* This will return two strin to the login AuthService */
public class TokenResponseDto
{
    public required string AccessToken { get; set; }
    public required string  RefreshToken { get; set; }
}
