namespace gestionAutenticacion.Model;

public class UserAuth
{
    public string userid { get; private set; }
    public string email { get; private set; }
    public string password { get; private set; }
    public string roles { get; private set; } = String.Empty;
    
    public IEnumerable<string> Roles => roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(r => r.Trim());
}

public class UserCreateRequestDTO
{
    public int userid { get; set; }
    public string email { get; set; }
    public string password { get; set; }
    public string roles { get; set; } = String.Empty;
}

public class UserResponseDTO
{
    public string email { get; set; }
    public string token { get; set; }
    public string roles { get; private set; } = String.Empty;
    
    
    public UserResponseDTO(UserAuth userAuth)
    {
        this.email = userAuth.email;
        this.token = "Token bonito";
        this.roles = userAuth.roles;
    }
}

public class UserLoginRequestDTO
{
    public string email { get; set; }
    public string password { get; set; }
}