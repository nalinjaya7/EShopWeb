
using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Data;

namespace EShopRepository.Repositories
{
    public class ShoppingCartItemRepository : IShoppingCartItemRepository
    {
        private readonly string? _ConnectionString;
        public ShoppingCartItemRepository(IConfiguration configuration)
        {
            _ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> AddNewShoppingCartItemAsync(ShoppingCartItem cartItem,int InventoryID,int UserID)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(_ConnectionString))
            {
                await connection.OpenAsync();
                try
                {
                    SqlCommand cmdInventory = connection.CreateCommand();
                    cmdInventory.CommandText = "InsertShoppingCartItem";
                    cmdInventory.CommandType = System.Data.CommandType.StoredProcedure; 
                    cmdInventory.Parameters.AddWithValue("@InventoryID", InventoryID);
                    cmdInventory.Parameters.AddWithValue("@UserID", UserID);
                    cmdInventory.Parameters.AddWithValue("@LineDiscount", cartItem.LineDiscount);
                    cmdInventory.Parameters.AddWithValue("@Quantity", cartItem.Quantity); 
                    result = await cmdInventory.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    return await Task.FromException<object>(ex);
                }
            }
            return await Task.FromResult<object>(result);
        } 

        public async Task<object> DeleteCartItemAsync(int id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(_ConnectionString))
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    DataSet EShopDataset = new DataSet();
                    try
                    {
                        SqlCommand cmdShoppingCartItem = connection.CreateCommand();
                        cmdShoppingCartItem.CommandText = "GetShoppingCartItemByID";
                        cmdShoppingCartItem.Parameters.AddWithValue("@ID", id);
                        cmdShoppingCartItem.CommandType = CommandType.StoredProcedure;
                        cmdShoppingCartItem.Transaction = transaction;
                        SqlDataAdapter ShoppingCartItemsqlDataAdapter = new SqlDataAdapter(cmdShoppingCartItem);
                        ShoppingCartItemsqlDataAdapter.Fill(EShopDataset, "ShoppingCartItem");
                        SqlDataAdapter ShoppingCartsqlDataAdapter=new SqlDataAdapter();
                        SqlDataAdapter InventorysqlDataAdapter = new SqlDataAdapter();

                        if (EShopDataset.Tables["ShoppingCartItem"] != null && EShopDataset.Tables["ShoppingCartItem"]?.Rows.Count > 0)
                        {
                            SqlCommand cmdInventory = connection.CreateCommand();
                            cmdInventory.CommandText = "GetInventoryByProduct";
                            cmdInventory.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdInventory.Parameters.AddWithValue("@ProductID", EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["ProductID"]);
                            cmdInventory.Parameters.AddWithValue("@UnitTypeID", EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["UnitTypeID"]);
                            cmdInventory.Transaction = transaction;
                            InventorysqlDataAdapter = new SqlDataAdapter(cmdInventory);
                            InventorysqlDataAdapter.Fill(EShopDataset, "Inventories");
                            if (EShopDataset.Tables["Inventories"] != null)
                            {
                                EShopDataset.Tables["Inventories"].Rows[0]["Quantity"] = Convert.ToDecimal(EShopDataset.Tables["Inventories"]?.Rows[0]["Quantity"]) + Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["Quantity"]);
                                EShopDataset.Tables["Inventories"].Rows[0]["ModifiedDate"] = DateTime.Now;
                            }

                            SqlCommand cmdShoppingCart = connection.CreateCommand();
                            cmdShoppingCart.CommandText = "GetShoppingCartByID";
                            cmdShoppingCart.Parameters.AddWithValue("ID", EShopDataset.Tables["ShoppingCartItem"].Rows[0]["ShoppingCartID"]);
                            cmdShoppingCart.CommandType = CommandType.StoredProcedure;
                            cmdShoppingCart.Transaction = transaction;
                            ShoppingCartsqlDataAdapter = new SqlDataAdapter(cmdShoppingCart);
                            ShoppingCartsqlDataAdapter.Fill(EShopDataset, "ShoppingCart");
                            if (EShopDataset.Tables["ShoppingCart"] != null)
                            { 
                                EShopDataset.Tables["ShoppingCart"].Rows[0]["GrossAmount"] = Convert.ToDecimal(EShopDataset.Tables["ShoppingCart"]?.Rows[0]["GrossAmount"].ToString()) - (Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["Quantity"].ToString()) * Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["UnitPrice"].ToString())) + (Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["LineDiscount"].ToString()));
                                EShopDataset.Tables["ShoppingCart"].Rows[0]["ModifiedDate"] = DateTime.Now;
                            }

                            DataRow dr = EShopDataset.Tables["ShoppingCartItem"].Rows[0];
                            dr.Delete();
                        }

                        SqlCommandBuilder builder = new SqlCommandBuilder(InventorysqlDataAdapter);
                        InventorysqlDataAdapter.UpdateCommand = builder.GetUpdateCommand();
                        result += InventorysqlDataAdapter.Update(EShopDataset, "Inventories");

                        SqlCommandBuilder ShoppingCartbuilder = new SqlCommandBuilder(ShoppingCartsqlDataAdapter);
                        ShoppingCartsqlDataAdapter.UpdateCommand = ShoppingCartbuilder.GetUpdateCommand();
                        result += ShoppingCartsqlDataAdapter.Update(EShopDataset, "ShoppingCart");

                        SqlCommandBuilder ShoppingCartItembuilder = new SqlCommandBuilder(ShoppingCartItemsqlDataAdapter);
                        ShoppingCartItemsqlDataAdapter.UpdateCommand = ShoppingCartItembuilder.GetUpdateCommand();
                        result += ShoppingCartItemsqlDataAdapter.Update(EShopDataset, "ShoppingCartItem");
                        await transaction.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        await Task.FromException(ex);
                    }
                }
            }
            return await Task.FromResult<object>(result);
        }

        public async Task<object> UpdateCartItemQtyAsync(ShoppingCartItem cartItem,int UserID)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(_ConnectionString))
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    DataSet EShopDataset = new DataSet();
                    try
                    {
                        SqlCommand cmdShoppingCartItem = connection.CreateCommand();
                        cmdShoppingCartItem.CommandText = "GetShoppingCartItemByItemID"; 
                        cmdShoppingCartItem.Parameters.AddWithValue("@ItemID", cartItem.ID);
                        cmdShoppingCartItem.CommandType = CommandType.StoredProcedure;
                        cmdShoppingCartItem.Transaction = transaction;
                        SqlDataAdapter ShoppingCartItemsqlDataAdapter = new SqlDataAdapter(cmdShoppingCartItem); 
                        ShoppingCartItemsqlDataAdapter.Fill(EShopDataset, "ShoppingCartItem");

                        SqlCommand cmdShoppingCart = connection.CreateCommand();
                        cmdShoppingCart.CommandText = "GetShoppingCartByUser";
                        cmdShoppingCart.Parameters.AddWithValue("@UserID", UserID); 
                        cmdShoppingCart.CommandType = CommandType.StoredProcedure;
                        cmdShoppingCart.Transaction = transaction;
                        SqlDataAdapter ShoppingCartsqlDataAdapter = new SqlDataAdapter(cmdShoppingCart); 
                        ShoppingCartsqlDataAdapter.Fill(EShopDataset, "ShoppingCart");

                        SqlDataAdapter InventorysqlDataAdapter= new SqlDataAdapter();

                        if (EShopDataset.Tables["ShoppingCartItem"] != null && EShopDataset.Tables["ShoppingCartItem"].Rows.Count > 0)
                        {
                            SqlCommand cmdInventory = connection.CreateCommand();
                            cmdInventory.CommandText = "GetInventoryByProduct";
                            cmdInventory.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdInventory.Parameters.AddWithValue("@ProductID", EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["ProductID"]);
                            cmdInventory.Parameters.AddWithValue("@UnitTypeID", EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["UnitTypeID"]);
                            cmdInventory.Parameters.AddWithValue("@BatchID", EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["BatchID"]);
                            cmdInventory.Transaction = transaction;
                            InventorysqlDataAdapter = new SqlDataAdapter(cmdInventory);
                            InventorysqlDataAdapter.Fill(EShopDataset, "Inventories");
                            if (EShopDataset.Tables["Inventories"] != null)
                            {
                                if ((Convert.ToDecimal(EShopDataset.Tables["Inventories"]?.Rows[0]["Quantity"]) - (cartItem.Quantity - Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["Quantity"]))) < 0.00m)
                                {
                                    throw new ArgumentException("Quantity is not enough", "Quantity");
                                }
                                else
                                {
                                    EShopDataset.Tables["Inventories"].Rows[0]["Quantity"] =Convert.ToDecimal(EShopDataset.Tables["Inventories"]?.Rows[0]["Quantity"]) - (cartItem.Quantity - Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["Quantity"]));
                                    EShopDataset.Tables["Inventories"].Rows[0]["ModifiedDate"] = DateTime.Now;
                                }
                            }
                        }

                        EShopDataset.Tables["ShoppingCart"].Rows[0]["GrossAmount"] = Convert.ToDecimal(EShopDataset.Tables["ShoppingCart"]?.Rows[0]["GrossAmount"]) + ((cartItem.Quantity - Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["Quantity"])) * Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["UnitPrice"])) - Convert.ToDecimal(EShopDataset.Tables["ShoppingCartItem"]?.Rows[0]["LineDiscount"]); 
                        EShopDataset.Tables["ShoppingCartItem"].Rows[0]["Quantity"] = cartItem.Quantity;
                        EShopDataset.Tables["ShoppingCart"].Rows[0]["ModifiedDate"] = DateTime.Now;
                        EShopDataset.Tables["ShoppingCartItem"].Rows[0]["ModifiedDate"] = DateTime.Now;

                        SqlCommandBuilder builder = new SqlCommandBuilder(InventorysqlDataAdapter);
                        InventorysqlDataAdapter.UpdateCommand = builder.GetUpdateCommand();
                        result += InventorysqlDataAdapter.Update(EShopDataset, "Inventories");

                        SqlCommandBuilder ShoppingCartbuilder = new SqlCommandBuilder(ShoppingCartsqlDataAdapter);
                        ShoppingCartsqlDataAdapter.UpdateCommand = ShoppingCartbuilder.GetUpdateCommand();
                        result += ShoppingCartsqlDataAdapter.Update(EShopDataset, "ShoppingCart");

                        SqlCommandBuilder ShoppingCartItembuilder = new SqlCommandBuilder(ShoppingCartItemsqlDataAdapter);
                        ShoppingCartItemsqlDataAdapter.UpdateCommand = ShoppingCartItembuilder.GetUpdateCommand();
                        result += ShoppingCartItemsqlDataAdapter.Update(EShopDataset, "ShoppingCartItem");
                        await transaction.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        result = 0;
                        await transaction.RollbackAsync();
                        await Task.FromException(ex);
                    } 
                }
            }
            return await Task.FromResult<object>(result);
        }
    }
}

 