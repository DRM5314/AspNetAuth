using gestionAutenticacion.Model;

namespace gestionAutenticacion.Repository;

public interface IUserAuthRepository
{
    Task<int> registerCredentials(UserCreateRequestDTO user);
    Task<UserResponseDTO> getByEmail(string email);
}