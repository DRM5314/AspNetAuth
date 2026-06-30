using System.Data;
using Dapper;
using gestionAutenticacion.Model;

namespace gestionAutenticacion.Repository;

public class UserAuthRepository :  IUserAuthRepository
{
    private readonly IDbConnection _dbConnection;

    public UserAuthRepository(IDbConnection dbConnection)
    {
        this._dbConnection = dbConnection;
    }
    public async Task<int> registerCredentials(UserCreateRequestDTO user)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(user.password);
        
        user.password = hash;
        const string sql = @"INSERT INTO userauth (userid,email, password, roles) values (@userid,@email, @password, @roles)";

        return await _dbConnection.ExecuteAsync(sql, user);
    }

    public async Task<UserResponseDTO> getByEmail(string email)
    {
        const string sql = @"SELECT * FROM userauth WHERE email = @email";
        var usr = await _dbConnection.QueryFirstOrDefaultAsync<UserAuth>(sql, new { email = email });
        if (usr == null)
        {
            throw new Exception("Not found user");
        }
        
        return new UserResponseDTO(usr);
    }
}