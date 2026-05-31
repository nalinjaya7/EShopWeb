using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Data;

namespace EShopRepository.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly string? ConnectionString=string.Empty;

        public InventoryRepository(IConfiguration configuration) 
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> AddInventoryAsync(Inventory inventory)
        {
            int result = 0;
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                await con.OpenAsync();
                SqlTransaction tran = con.BeginTransaction();
                try
                { 
                    SqlCommand cmd = new SqlCommand("AddInventory", con, tran);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Code","Test123");
                    cmd.Parameters.AddWithValue("@ProductID", inventory.ProductID);
                    cmd.Parameters.AddWithValue("@UnitTypeID", inventory.UnitTypeID);
                    cmd.Parameters.AddWithValue("@Quantity", inventory.Quantity);
                    cmd.Parameters.AddWithValue("@BatchID", inventory.BatchID);
                    cmd.Parameters.AddWithValue("@SellingPrice", inventory.SellingPrice);
                    cmd.Parameters.AddWithValue("@PurchasePrice", inventory.PurchasePrice);
                    cmd.Parameters.AddWithValue("@ReservedQuantity", inventory.ReservedQuantity);
                    cmd.Parameters.AddWithValue("@CreatedDate", inventory.CreatedDate);
                    cmd.Parameters.AddWithValue("@ModifiedDate", inventory.ModifiedDate);
                    cmd.Parameters.AddWithValue("@IsDeleted", inventory.IsDeleted);
                    result = await cmd.ExecuteNonQueryAsync();

                    await tran.CommitAsync();
                }
                catch (Exception ex)
                {
                    return await Task.FromResult<Exception>(ex);
                }               
            }
            return await Task.FromResult<object>(result);
        }

        public async Task<object> GetSingleAsync(string code)
        {
            Inventory inventory=new Inventory("",0,0,0.00m,0,0.00m,0.00m,0.00m);
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand("GetInventoryByCode", connection);
                command.Parameters.AddWithValue("@Code", code);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader dataReader = await command.ExecuteReaderAsync();
                while (await dataReader.ReadAsync())
                {
                    inventory = new Inventory((string)dataReader["Code"], (int)dataReader["ProductID"], (int)dataReader["UnitTypeID"],
                        (decimal)dataReader["Quantity"], (int)dataReader["BatchID"], (decimal)dataReader["SellingPrice"],
                        (decimal)dataReader["PurchasePrice"], (decimal)dataReader["ReservedQuantity"])
                    {
                        ID = (int)dataReader["ID"],
                        CreatedDate = (DateTime)dataReader["CreatedDate"],
                        ModifiedDate = (DateTime)dataReader["ModifiedDate"],
                        IsDeleted = (bool)dataReader["IsDeleted"],
                        RowVersion = (byte[])dataReader["RowVersion"]
                    };
                }
            }
            return await Task.FromResult<object>(inventory);
        }         
    }
}
