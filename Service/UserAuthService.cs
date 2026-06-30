using gestionAutenticacion.Model;
using gestionAutenticacion.Repository;

namespace gestionAutenticacion.Service;

public class UserAuthService
{
    private readonly IUserAuthRepository _userAuthRepository;

    public UserAuthService(IUserAuthRepository userAuthRepository)
    {
        _userAuthRepository = userAuthRepository;
    }

    public async Task<int> CreateUser(UserCreateRequestDTO user)
    {
        return await _userAuthRepository.registerCredentials(user);
    }

    public async Task<UserResponseDTO> getByEmail(string email)
    {
        return await _userAuthRepository.getByEmail(email);
    }
}