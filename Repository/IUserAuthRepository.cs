using gestionAutenticacion.Model;

namespace gestionAutenticacion.Repository;

public interface IUserAuthRepository
{
    Task<int> registerCredentials(UserCreateRequestDTO user);
    Task<UserAuth> getByEmail(string email);
    
}