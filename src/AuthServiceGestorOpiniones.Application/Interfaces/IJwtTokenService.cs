
using AuthServiceGestorOpiniones.Domain.Entities;

namespace AuthServiceGestorOpiniones.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}