using EShopModels;
using EShopModels.Common;
using EShopModels.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data; 

namespace EShopRepository.Repositories
{
    public class EShopUserRepository : IEShopUserRepository
    {
        private readonly string? ConnectionString = string.Empty;
        public EShopUserRepository(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        } 

        public async Task<object> GetUserNameByEmailAsync(string Email)
        {
            EShopUser user = new EShopUser(0, "", "", "", "", "", false, Guid.NewGuid(), "", Roles.User);
            try
            {
                using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
                {
                    await sqlConnect.OpenAsync();
                    SqlCommand cmd = new SqlCommand("GetSingleUserByEmail", sqlConnect);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", Email);
                    SqlDataReader userReader = await cmd.ExecuteReaderAsync();
                    while (await userReader.ReadAsync())
                    {
                        user = new EShopUser((int)userReader["ID"], (string)userReader["UserName"], (string)userReader["FirstName"],
                            (userReader["LastName"] == DBNull.Value ? "" : (string)userReader["LastName"]), (userReader["Address"] == DBNull.Value ? "" : (string)userReader["Address"]), (string)userReader["Email"],
                            (bool)userReader["IsActive"], (Guid)userReader["ActivationCode"], "", Enum.Parse<Roles>((string)userReader["RoleName"])
                            )
                        {
                            CreatedDate = (DateTime)userReader["CreatedDate"],
                            ModifiedDate = (DateTime)userReader["ModifiedDate"],
                            IsDeleted = (bool)userReader["IsDeleted"],
                            RowVersion = (byte[])userReader["RowVersion"]
                        };
                    }
                }
            }
            catch (Exception ex)
            { 
                //Handle sql connection timeout in azure
            }
           
            return await Task.FromResult<object>(user);
        }
  
        public async Task<object> ValidateUserAsync(EShopUser EShopUser)
        {
            EShopUser user = null;
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetUser", sqlConnect); 
                cmd.Parameters.AddWithValue("@UserName", EShopUser.UserName);
                cmd.Parameters.AddWithValue("@Password", EShopUser.Password);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader userReader = await cmd.ExecuteReaderAsync();
                while (await userReader.ReadAsync())
                {
                    user = new EShopUser((int)userReader["ID"], (string)userReader["UserName"], (string)userReader["FirstName"],
                        (userReader["LastName"] == DBNull.Value ? "" :(string)userReader["LastName"]),(userReader["Address"] == DBNull.Value ? "": (string)userReader["Address"]), (string)userReader["Email"],
                        (bool)userReader["IsActive"], (Guid)userReader["ActivationCode"], (string)userReader["Password"],Enum.Parse<Roles>((string)userReader["RoleName"]));
                }
            }
            return await Task.FromResult<object>(user);
        }

        public async Task<object> GetAllUsersAsync()
        {
            List<EShopUser> users = new List<EShopUser>();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetAllUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader userReader = await cmd.ExecuteReaderAsync();
                while (await userReader.ReadAsync())
                {
                    users.Add(new EShopUser((int)userReader["ID"], (string)userReader["UserName"], (string)userReader["FirstName"],
                        (userReader["LastName"] == DBNull.Value ? "" : (string)userReader["LastName"]), (userReader["Address"] == DBNull.Value ? "" : (string)userReader["Address"]), (string)userReader["Email"],
                        (bool)userReader["IsActive"], (Guid)userReader["ActivationCode"], (string)userReader["Password"], Enum.Parse<Roles>((string)userReader["RoleName"])
                        )
                    {
                        CreatedDate = (DateTime)userReader["CreatedDate"],
                        ModifiedDate = (DateTime)userReader["ModifiedDate"],
                        IsDeleted = (bool)userReader["IsDeleted"],
                        RowVersion = (byte[])userReader["RowVersion"]
                    });
                }
            }
            return await Task.FromResult<object>(users);
        }

        public async Task<object> GetSingleAsync(int id)
        {
            EShopUser user=new EShopUser(0,"","","","","",false,Guid.NewGuid(),"",Roles.User);
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetSingleUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                SqlDataReader userReader = await cmd.ExecuteReaderAsync();
                while (userReader.Read())
                {
                    user = new EShopUser((int)userReader["ID"], (string)userReader["UserName"], (string)userReader["FirstName"],
                        (userReader["LastName"] == DBNull.Value ? "" : (string)userReader["LastName"]), (userReader["Address"] == DBNull.Value ? "" : (string)userReader["Address"]), (string)userReader["Email"],
                        (bool)userReader["IsActive"], (Guid)userReader["ActivationCode"], "", (Roles)Enum.Parse(typeof(Roles), (string)userReader["RoleName"])
                        )
                    {
                        CreatedDate = (DateTime)userReader["CreatedDate"],
                        ModifiedDate = (DateTime)userReader["ModifiedDate"],
                        IsDeleted = (bool)userReader["IsDeleted"],
                        RowVersion = (byte[])userReader["RowVersion"]
                    };
                }
            }
            return await Task.FromResult<object>(user);
        }
                 
        public async Task<Object> AddUserAsync(EShopUser user)
        {
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("RegisterUser", sqlConnect);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                cmd.Parameters.AddWithValue("@LastName", user.LastName);
                cmd.Parameters.AddWithValue("@Address", user.Address);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@ActivationCode", user.ActivationCode);
                cmd.Parameters.AddWithValue("@RoleName", user.RoleName.ToString());
                cmd.Parameters.AddWithValue("@CreatedDate", user.CreatedDate);
                cmd.Parameters.AddWithValue("@ModifiedDate", user.ModifiedDate);
                cmd.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);
                return await cmd.ExecuteNonQueryAsync();
            } 
        }

        public async Task<object> DeleteAsync(int id)
        {
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("DeleteEShopUser", sqlConnect);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> ActivateAsync(int id)
        {
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("ActivateEShopUser", sqlConnect);
                cmd.CommandType = System.Data.CommandType.StoredProcedure; 
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> IsUserNameAvailableAsync(string userName)
        {
            bool result = false;
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("IsUserNameAvailable", sqlConnect);
                cmd.CommandType = System.Data.CommandType.StoredProcedure; 
                cmd.Parameters.AddWithValue("@UserName", userName);
                var id = await cmd.ExecuteScalarAsync();
                if (id == null)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            return await Task.FromResult<object>(result);
        }

        public async Task<object> IsEmailAvailableAsync(string email)
        {
            bool result = false;
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmd = new SqlCommand("IsEmailAvailable", sqlConnect);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                var id = await cmd.ExecuteScalarAsync();
                if (id == null)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            return await Task.FromResult<object>(result);
        }
    }
}
