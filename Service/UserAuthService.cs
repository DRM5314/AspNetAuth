using gestionAutenticacion.Model;
using gestionAutenticacion.Repository;
using gestionAutenticacion.Service.JWTService;
namespace gestionAutenticacion.Service;

public class UserAuthService
{
    private readonly IUserAuthRepository _userAuthRepository;
    private readonly JWTService.JWTService _jwtService;

    public UserAuthService(IUserAuthRepository userAuthRepository, JWTService.JWTService jwtService)
    {
        _userAuthRepository = userAuthRepository;
        _jwtService = jwtService;
    }


    public async Task<int> CreateUser(UserCreateRequestDTO user)
    {
        return await _userAuthRepository.registerCredentials(user);
    }

    public async Task<UserResponseDTO> getByEmail(string email)
    {
        var user =  await _userAuthRepository.getByEmail(email);
        return new UserResponseDTO(user);
    }

    public async Task<String> login(UserLoginRequestDTO userRequest)
    {
        var user = await _userAuthRepository.getByEmail(userRequest.email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(userRequest.password, user.password))
        {
            throw new Exception(
                "Bad credentials, bad email or password"
            );
        }

        string token = _jwtService.generateToken(user);
        return token;
    }
}