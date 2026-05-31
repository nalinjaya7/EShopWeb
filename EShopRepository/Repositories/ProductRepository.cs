using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;


namespace EShopRepository.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string? SqlConnectionString = string.Empty;
        public ProductRepository(IConfiguration configuration)
        {
            SqlConnectionString = configuration.GetConnectionString("DefaultConnection");
        }
 
        public async Task<object> UpdateAsync(int ProductID,object obj)
        {
            int result = 0;
            Product product = (Product)obj;
            using(SqlConnection con = new SqlConnection(SqlConnectionString))
            {
                await con.OpenAsync();
                SqlTransaction tran = con.BeginTransaction();
                try
                {                   
                    SqlCommand cmd = new SqlCommand("UpdateProduct", con, tran);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@productSubCategoryID", product.ProductSubCategoryID);
                    cmd.Parameters.AddWithValue("@ProductCategoryID", product.ProductCategoryID);
                    cmd.Parameters.AddWithValue("@Name", product.Name); 
                    cmd.Parameters.AddWithValue("@ID", product.ID); 
                    cmd.Parameters.AddWithValue("@ReOrderLevel", product.ReOrderLevel);
                    cmd.Parameters.AddWithValue("@TaxInclude", product.TaxInclude);
                    cmd.Parameters.AddWithValue("@TaxRate", product.TaxRate);
                    if (product.ProductImage != null)
                    {
                        cmd.Parameters.AddWithValue("@ProductImage", product.ProductImage);
                    }
                    cmd.Parameters.AddWithValue("@ModifiedDate", product.ModifiedDate);
                    cmd.Parameters.AddWithValue("@IsDeleted", product.IsDeleted);
                    cmd.Parameters.AddWithValue("@RowVersion_Original", product.RowVersion);
                    result = await cmd.ExecuteNonQueryAsync(); 
                    await tran.CommitAsync();                   
                }
                catch(Exception)
                {
                    try
                    {
                        await tran.RollbackAsync();
                    }
                    catch(Exception)
                    {
                        throw;
                    }
                    throw;
                }
            }
            return await Task.FromResult<object>(result);
        }
  
        public async Task<object> InsertProductAsync(object obj)
        {
            int result = 0;
            Product product = (Product)obj;
            using (SqlConnection connection = new SqlConnection(SqlConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("InsertProduct", connection);
                cmd.Parameters.AddWithValue("@productSubCategoryID", product.ProductSubCategoryID);
                cmd.Parameters.AddWithValue("@ProductCategoryID", product.ProductCategoryID);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@BarCode", product.BarCode);
                cmd.Parameters.AddWithValue("@ItemCode", product.ItemCode);
                cmd.Parameters.AddWithValue("@ReOrderLevel", product.ReOrderLevel);
                cmd.Parameters.AddWithValue("@TaxInclude", product.TaxInclude);
                cmd.Parameters.AddWithValue("@TaxRate", product.TaxRate);
                if (product.ProductImage != null)
                {
                    cmd.Parameters.AddWithValue("@ProductImage", product.ProductImage);
                }
                cmd.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);
                cmd.Parameters.AddWithValue("@ModifiedDate", product.ModifiedDate);
                cmd.Parameters.AddWithValue("@IsDeleted", product.IsDeleted);

                cmd.Parameters.Add("@ID",SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;
                result = await cmd.ExecuteNonQueryAsync();

                product.ID = (int)cmd.Parameters["@ID"].Value;
    
            }
            return await Task.FromResult<object>(result);
        }

        public async Task<Tuple<List<Product>, int>> SearchAllAsync(int pageNo, int pageSize, int subcategoryId, string productName, string itemCode)
        {
            List<Product> products = new List<Product>();
            int TotalItems = 0;
            using (SqlConnection connection = new SqlConnection(SqlConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetProductsListByRange", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageSize", pageSize);
                cmd.Parameters.AddWithValue("@PageNumber", pageNo); 
                cmd.Parameters.Add("@TotalItems", SqlDbType.Int).Direction = ParameterDirection.Output;

                if (subcategoryId != 0)
                {
                    cmd.Parameters.AddWithValue("@ProductSubCategoryID", subcategoryId);
                }
                if (productName != "" && productName != null)
                {
                    cmd.Parameters.AddWithValue("@Name", productName);
                }
                if (itemCode != "" && itemCode != null)
                {
                    cmd.Parameters.AddWithValue("@ItemCode", itemCode);
                }
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    products.Add(new Product((int)reader["ProductSubCategoryID"], (int)reader["ProductCategoryID"], (string)reader["Name"],  (int)reader["ReOrderLevel"], (bool)reader["TaxInclude"], (decimal)reader["TaxRate"])
                    {
                        ID = (int)reader["ID"],
                        ProductImage = (reader["ProductImage"] == DBNull.Value) ? (ConvertImageToByteArray(100,100)) : (byte[])reader["ProductImage"],
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"],
                        BarCode = (string)reader["BarCode"],
                        ItemCode= (string)reader["ItemCode"]
                    });
                }
                await reader.CloseAsync();
                TotalItems = (int)cmd.Parameters["@TotalItems"].Value;
            }
            return new Tuple<List<Product>, int>(products, TotalItems);
        }

        private Byte[] ConvertImageToByteArray(int Width, int Height)
        {
            using var memoryStream = new MemoryStream();

            using (System.Drawing.Image img = System.Drawing.Image.FromFile("wwwroot\\images\\NoImage.jpg"))
            {
                Bitmap newImage = new(Width, Height);
                using (Graphics g = Graphics.FromImage(newImage))
                {
                    g.DrawImage(img, 0, 0, Width, Height);
                }
                newImage.Save(memoryStream, ImageFormat.Jpeg);
            }
            return memoryStream.ToArray();
        }

        public async Task<object> GetSingleAsync(int id)
        {
            Product products = new Product(0,0,"",0,false,0.00m);
            using (SqlConnection connection = new SqlConnection(SqlConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetProduct", connection);
                cmd.Parameters.AddWithValue("@ProductID",id);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    products.ID = (int)reader["ID"];
                    products.ProductSubCategoryID = (int)reader["ProductSubCategoryID"];
                    products.ProductCategoryID = (int)reader["ProductCategoryID"];
                    products.Name = (string)reader["Name"];
                    products.BarCode = (string)reader["BarCode"];
                    products.ItemCode = (string)reader["ItemCode"];
                    products.ReOrderLevel = (int)reader["ReOrderLevel"];
                    products.TaxInclude = (bool)reader["TaxInclude"];
                    products.TaxRate = (decimal)reader["TaxRate"];
                    products.ProductImage = (reader["ProductImage"] == DBNull.Value) ? (ConvertImageToByteArray(100, 100)) : (byte[])reader["ProductImage"];
                    products.CreatedDate = (DateTime)reader["CreatedDate"];
                    products.ModifiedDate = (DateTime)reader["ModifiedDate"];
                    products.IsDeleted = (bool)reader["IsDeleted"];
                    products.RowVersion = (byte[])reader["RowVersion"];
                    products.ProductSubCategory = new ProductSubCategory(0, (string)reader["SubCategoryName"]);
                } 
            } 
            return await Task.FromResult<object>(products);
        }

        public async Task<object> DeleteAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(SqlConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("DeleteProduct", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID",id);             
                return await cmd.ExecuteNonQueryAsync();
            } 
        }

        public async Task<object> GetByIDAsync(int id)
        {
            Product product=new Product(0,0,"",0,false,0.00m);
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("GetProductsByID", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ProductID", id);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                SqlCommand cmdInventory = new SqlCommand("GetProductInventories", sqlConnect);   
                cmdInventory.Parameters.Add("@ProductID", SqlDbType.Int);
                cmdInventory.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productreader = await cmdProduct.ExecuteReaderAsync();
                while (await Productreader.ReadAsync())
                {
                     product = new Product((int)Productreader["ProductSubCategoryID"],(int)Productreader["ProductCategoryID"], (string)Productreader["Name"],
                         (int)Productreader["ReOrderLevel"],
                        (bool)Productreader["TaxInclude"],(decimal)Productreader["TaxRate"])
                    {
                        ID = (int)Productreader["ID"],
                        CreatedDate = (DateTime)Productreader["CreatedDate"],
                        IsDeleted = (bool)Productreader["IsDeleted"],
                         BarCode =(string)Productreader["BarCode"],
                         ItemCode = (string)Productreader["ItemCode"],
                         ModifiedDate = (DateTime)Productreader["ModifiedDate"],
                        ProductImage = (Productreader["ProductImage"] == DBNull.Value ? (ConvertImageToByteArray(100, 100)) : (byte[])Productreader["ProductImage"]),
                        RowVersion = (byte[])Productreader["RowVersion"]
                    };
                    product.ProductSubCategory = new ProductSubCategory((int)Productreader["ProductCategoryID"], (string)Productreader["Name"]) { ID= (int)Productreader["ProductSubCategoryID"] };
                     
                    product.Inventories = new List<Inventory>();
                    cmdInventory.Parameters["@ProductID"].Value = product.ID;
                    SqlDataReader InventoryReader = await cmdInventory.ExecuteReaderAsync();
                    while (await InventoryReader.ReadAsync())
                    {
                        product.Inventories.Add(new Inventory((string)InventoryReader["Code"], (int)InventoryReader["ProductID"],
                            (int)InventoryReader["UnitTypeID"], (decimal)InventoryReader["Quantity"], (int)InventoryReader["BatchID"],
                            (decimal)InventoryReader["SellingPrice"], (decimal)InventoryReader["PurchasePrice"], (decimal)InventoryReader["ReservedQuantity"])
                        {
                            CreatedDate = (DateTime)InventoryReader["CreatedDate"],
                            ID = (int)InventoryReader["ID"],
                            IsDeleted = (bool)InventoryReader["IsDeleted"],
                            ModifiedDate = (DateTime)InventoryReader["ModifiedDate"],
                            ReservedQuantity = (decimal)InventoryReader["ReservedQuantity"],
                            RowVersion = (byte[])InventoryReader["RowVersion"],
                            UnitType = new UnitType((string)InventoryReader["UnitCode"], (string)InventoryReader["UnitTypeName"], (bool)InventoryReader["IsBaseUnit"])
                            {
                                ID = (int)InventoryReader["UnitTypeID"],
                                RowVersion = (byte[])InventoryReader["UnitRowVersion"]
                            }
                        });
                    }

                    await InventoryReader.CloseAsync(); 
                }
            }

            return await Task.FromResult<object>(product);
        }

        public async Task<object> ProductInventoryAsync(object id)
        {
            Product product = new Product(0, 0, "", 0, false, 0.00m);
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("GetProductsByID", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ProductID", id);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                SqlCommand cmdInventory = new SqlCommand("GetAllInventoriesByProduct", sqlConnect);  
                cmdInventory.Parameters.Add("@ProductID", SqlDbType.Int);
                cmdInventory.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productreader = await cmdProduct.ExecuteReaderAsync();
                while (await Productreader.ReadAsync())
                {
                    product = new Product((int)Productreader["ProductSubCategoryID"],(int)Productreader["ProductCategoryID"]
                       , (string)Productreader["Name"], (int)Productreader["ReOrderLevel"],
                       (bool)Productreader["TaxInclude"],(decimal)Productreader["TaxRate"])
                    {
                        ID = (int)Productreader["ID"],
                        CreatedDate = (DateTime)Productreader["CreatedDate"],
                        BarCode = (string)Productreader["BarCode"],
                        ItemCode = (string)Productreader["ItemCode"],
                        IsDeleted = (bool)Productreader["IsDeleted"],
                        ModifiedDate = (DateTime)Productreader["ModifiedDate"],
                        ProductImage = (Productreader["ProductImage"] == DBNull.Value ? (ConvertImageToByteArray(100, 100)) : (byte[])Productreader["ProductImage"]),
                        RowVersion = (byte[])Productreader["RowVersion"]
                    };
                    product.ProductSubCategory = new ProductSubCategory((int)Productreader["ProductCategoryID"], (string)Productreader["Name"]) { ID = (int)Productreader["ProductSubCategoryID"] };

                    product.Inventories = new List<Inventory>();
                    cmdInventory.Parameters["@ProductID"].Value = product.ID;
                    SqlDataReader InventoryReader = await cmdInventory.ExecuteReaderAsync();
                    while (await InventoryReader.ReadAsync())
                    {
                        product.Inventories.Add(new Inventory((string)InventoryReader["Code"], (int)InventoryReader["ProductID"],
                            (int)InventoryReader["UnitTypeID"], (decimal)InventoryReader["Quantity"], (int)InventoryReader["BatchID"],
                            (decimal)InventoryReader["SellingPrice"], (decimal)InventoryReader["PurchasePrice"], (decimal)InventoryReader["ReservedQuantity"])
                        {
                            CreatedDate = (DateTime)InventoryReader["CreatedDate"],
                            ID = (int)InventoryReader["ID"],
                            IsDeleted = (bool)InventoryReader["IsDeleted"],
                            ModifiedDate = (DateTime)InventoryReader["ModifiedDate"],
                            ReservedQuantity = (decimal)InventoryReader["ReservedQuantity"],
                            RowVersion = (byte[])InventoryReader["RowVersion"],
                            UnitType = new UnitType((string)InventoryReader["UnitCode"], (string)InventoryReader["UnitTypeName"], (bool)InventoryReader["IsBaseUnit"])
                            {
                                ID = (int)InventoryReader["UnitTypeID"],
                                RowVersion = (byte[])InventoryReader["UnitRowVersion"]
                            }
                        });
                    }

                    await InventoryReader.CloseAsync();
                }
            }

            return await Task.FromResult<object>(product);
        }

        public async Task<object?> GetProductDetailsAsync(int id)
        {
            Product product = new Product(0, 0, "", 0, false, 0.00m);
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("GetProductsByID", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ProductID", id);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                SqlCommand cmdInventory = new SqlCommand("GetProductInventories", sqlConnect);
                cmdInventory.Parameters.Add("@ProductID", SqlDbType.Int);
                cmdInventory.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productreader = await cmdProduct.ExecuteReaderAsync();
                while (await Productreader.ReadAsync())
                {
                    product = new Product((int)Productreader["ProductSubCategoryID"], (int)Productreader["ProductCategoryID"], (string)Productreader["Name"],
                       (int)Productreader["ReOrderLevel"],(bool)Productreader["TaxInclude"], (decimal)Productreader["TaxRate"])
                    {
                        ID = (int)Productreader["ID"],
                        CreatedDate = (DateTime)Productreader["CreatedDate"],
                        BarCode = (string)Productreader["BarCode"],
                        ItemCode = (string)Productreader["ItemCode"],
                        IsDeleted = (bool)Productreader["IsDeleted"],
                        ModifiedDate = (DateTime)Productreader["ModifiedDate"],
                        ProductImage = (Productreader["ProductImage"] == DBNull.Value ? (ConvertImageToByteArray(100, 100)) : (byte[])Productreader["ProductImage"]),
                        RowVersion = (byte[])Productreader["RowVersion"]
                    };
                    product.ProductSubCategory = new ProductSubCategory((int)Productreader["ProductCategoryID"], (string)Productreader["Name"]) { ID = (int)Productreader["ProductSubCategoryID"] };

                    product.Inventories = new List<Inventory>();
                    cmdInventory.Parameters["@ProductID"].Value = product.ID;
                    SqlDataReader InventoryReader = await cmdInventory.ExecuteReaderAsync();
                    while (await InventoryReader.ReadAsync())
                    {
                        product.Inventories.Add(new Inventory((string)InventoryReader["Code"], (int)InventoryReader["ProductID"],
                            (int)InventoryReader["UnitTypeID"], (decimal)InventoryReader["Quantity"], (int)InventoryReader["BatchID"],
                            (decimal)InventoryReader["SellingPrice"], (decimal)InventoryReader["PurchasePrice"], (decimal)InventoryReader["ReservedQuantity"])
                        {
                            CreatedDate = (DateTime)InventoryReader["CreatedDate"],
                            ID = (int)InventoryReader["ID"],
                            IsDeleted = (bool)InventoryReader["IsDeleted"],
                            ModifiedDate = (DateTime)InventoryReader["ModifiedDate"],
                            ReservedQuantity = (decimal)InventoryReader["ReservedQuantity"],
                            RowVersion = (byte[])InventoryReader["RowVersion"],
                            UnitType = new UnitType((string)InventoryReader["UnitCode"], (string)InventoryReader["UnitTypeName"], (bool)InventoryReader["IsBaseUnit"])
                            {
                                ID = (int)InventoryReader["UnitTypeID"],
                                RowVersion = (byte[])InventoryReader["UnitRowVersion"]
                            }
                        });
                    }

                    await InventoryReader.CloseAsync();
                }
            }

            return await Task.FromResult<object>(product);
        }

        public async Task<object> SearchProductsAsync(string querytext)
        { 
            List<Product> products = new List<Product>();
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("GetSearchProducts", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@SearchText", querytext);
                cmdProduct.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productreader = await cmdProduct.ExecuteReaderAsync();
                while (await Productreader.ReadAsync())
                {
                    products.Add(new Product(0, 0, "", 0, false, 0.00m)
                    {
                        ID= (int)Productreader["ID"],
                        Name = (string)Productreader["Name"]
                    });                
                }
            }
            return await Task.FromResult<object>(products);
        }

        public async Task<object> GetAllSearchBoxItemsAsync(string querytext)
        {            
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("GetSearchProducts", sqlConnect);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.AddWithValue("@SearchText", querytext);
                adapter.Fill(dt);
            }
            return await Task.FromResult<object>(dt);
        }
 
        public async Task<object> GetProductsBySearchTextAsync(string searchText, int pageSize, int pageIndex)
        {
            int TotalRows = 0;
            List<Product> Products = new List<Product>();
            using (SqlConnection sqlConnect = new SqlConnection(SqlConnectionString))
            {
                await sqlConnect.OpenAsync(); 
              

                SqlCommand cmdProducts = new SqlCommand("GetProductsBySearchText", sqlConnect);
                cmdProducts.Parameters.AddWithValue("@SearchText", searchText);
                cmdProducts.Parameters.AddWithValue("@PageSize", pageSize);
                cmdProducts.Parameters.AddWithValue("@PageIndex", pageIndex);
                cmdProducts.Parameters.Add("@TotalRows", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmdProducts.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productsreader = await cmdProducts.ExecuteReaderAsync();
                while (await Productsreader.ReadAsync())
                {
                    Product product = new Product((int)Productsreader["ID"], (int)Productsreader["ProductSubCategoryID"], (string)Productsreader["ProductName"], 0, false, 0.00m)
                    {
                        ID = (int)Productsreader["ProductID"]
                    };

                    product.ProductImage = Productsreader["ProductImage"] == DBNull.Value ? (ConvertImageToByteArray(100, 100)) : (byte[])Productsreader["ProductImage"];
                    product.Inventories = new List<Inventory>();

                    product.Inventories.Add(new Inventory("", (int)Productsreader["ProductID"],
                        (int)Productsreader["UnitTypeID"], (decimal)Productsreader["Quantity"], (int)Productsreader["BatchID"],
                        (decimal)Productsreader["SellingPrice"], 0.00m, (decimal)Productsreader["ReservedQuantity"])
                    {
                        UnitType = new UnitType((string)Productsreader["UnitCode"], (string)Productsreader["UnitTypeName"], false),
                        ID = (int)Productsreader["ID"]
                    });

                    Products.Add(product);
                }
                await Productsreader.CloseAsync();
                TotalRows = (int)cmdProducts.Parameters["@TotalRows"].Value;
            }
            return await Task.FromResult<object>(new Tuple<object, int>(Products, TotalRows));
        }
    }
}
