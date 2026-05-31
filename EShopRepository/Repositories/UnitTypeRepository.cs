using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Data;

namespace EShopRepository.Repositories
{
    public class UnitTypeRepository : IUnitTypeRepository
    {
        private readonly string? ConnectionString=string.Empty;
        public UnitTypeRepository(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> DeleteAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("DeleteUnitType", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID",id); 
                return await cmd.ExecuteNonQueryAsync();
            } 
        }

        public async Task<object> GetAllActiveUnitTypesAsync()
        {
            List<UnitType> list = new List<UnitType>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();
                SqlCommand command = new SqlCommand("GetAllActiveUnitTypes", conn);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new UnitType((string)reader["Code"], (string)reader["Name"], (bool)reader["IsBaseUnit"])
                    {
                        ID = (int)reader["ID"],
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"]
                    });
                }
            }

            return await Task.FromResult<List<UnitType>>(list);
        }

        public async Task<object> GetAllAsync()
        {
            List<UnitType> list = new List<UnitType>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();
                SqlCommand command = new SqlCommand("GetAllUnitTypes", conn);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new UnitType((string)reader["Code"], (string)reader["Name"], (bool)reader["IsBaseUnit"])
                    {
                        ID = (int)reader["ID"],
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"]
                    });
                }
            }

            return await Task.FromResult<List<UnitType>>(list); 
        }

        public async Task<object> GetSingleAsync(int id)
        {
            UnitType unit=new UnitType("","",false);
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();
                SqlCommand command = new SqlCommand("GetUnitType", conn);
                command.Parameters.AddWithValue("@UnitTypeID", id);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    unit = new UnitType((string)reader["Code"], (string)reader["Name"], (bool)reader["IsBaseUnit"])
                    {
                        ID = (int)reader["ID"],
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"]
                    };
                }
            }
            return await Task.FromResult<UnitType>(unit);
        }

        public async Task<object> InsertUnitTypeAsync(UnitType unitType)
        { 
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();
                SqlCommand command = new SqlCommand("InsertUnitType", conn);
                command.Parameters.AddWithValue("@Name", unitType.Name); 
                command.Parameters.AddWithValue("@IsDeleted", unitType.IsDeleted);
                command.Parameters.AddWithValue("@ModifiedDate", unitType.ModifiedDate);
                command.Parameters.AddWithValue("@Code", unitType.Code);
                command.Parameters.AddWithValue("@CreatedDate", unitType.CreatedDate);
                command.Parameters.AddWithValue("@IsBaseUnit", unitType.IsBaseUnit); 
                command.CommandType = System.Data.CommandType.StoredProcedure;

                return await command.ExecuteNonQueryAsync();                
            } 
        }
 
        public async Task<object> UpdateUnitTypeAsync(UnitType unitType)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();
                SqlCommand cmd = new SqlCommand("UpdateUnitType", conn);
                cmd.Parameters.AddWithValue("@ID", unitType.ID);
                cmd.Parameters.AddWithValue("@Name", unitType.Name);
                cmd.Parameters.AddWithValue("@IsBaseUnit", unitType.IsBaseUnit);
                cmd.Parameters.AddWithValue("@IsDeleted", unitType.IsDeleted);
                cmd.Parameters.AddWithValue("@RowVersion_Original", unitType.RowVersion);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                return await cmd.ExecuteNonQueryAsync();
            } 
        }
    }
}
