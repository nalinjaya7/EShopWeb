
using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;

namespace EShopRepository.Repositories
{
    public class ProductSubCategoryRepository : IProductSubCategoryRepository
    {
        private readonly string? ConnectionString=string.Empty;
        public ProductSubCategoryRepository(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> AddAsync(ProductSubCategory productSubCategory)
        {
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("InsertSubCategory", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ProductCategoryID", productSubCategory.ProductCategoryID);
                cmdProduct.Parameters.AddWithValue("@Name", productSubCategory.Name);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                return await cmdProduct.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> DeleteAsync(int id)
        {
            int result = 0;
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("DeleteSubCategory", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ID", id);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                result = await cmdProduct.ExecuteNonQueryAsync();
            }
            if (result == 1)
            {
                return await this.GetSingleAsync(id);
            }
            else
            {
                return await Task.FromResult<object>(new ProductSubCategory(0, ""));
            }
        }

        public async Task<object> GetSingleAsync(int id)
        {
            ProductSubCategory subCategory=new ProductSubCategory(0,"");
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdSubCategory = new SqlCommand("GetSubCategoryByID", sqlConnect);
                cmdSubCategory.Parameters.AddWithValue("@SubCategoryID", id);
                cmdSubCategory.CommandType = CommandType.StoredProcedure;

                SqlDataReader SubCategoryreader = await cmdSubCategory.ExecuteReaderAsync();
                while (await SubCategoryreader.ReadAsync())
                {
                    subCategory = new ProductSubCategory((int)SubCategoryreader["ProductCategoryID"], (string)SubCategoryreader["Name"])
                    {
                        ID = (int)SubCategoryreader["ID"], 
                        IsDeleted = (bool)SubCategoryreader["IsDeleted"],
                        RowVersion = (byte[])SubCategoryreader["RowVersion"]
                    };
                } 
            }

            return await Task.FromResult<object>(subCategory);
        }

        public async Task<object> GetSubCategoryWithProductsAsync(int id,int pageSize,int PageIndex)
        {
            int TotalRows = 0;
            ProductSubCategory subCategory = new ProductSubCategory(0, "");
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdSubCategory = new SqlCommand("GetSubCategoryByID", sqlConnect);
                cmdSubCategory.Parameters.AddWithValue("@SubCategoryID", id);              
                cmdSubCategory.CommandType = CommandType.StoredProcedure;

                SqlDataReader SubCategoryreader = await cmdSubCategory.ExecuteReaderAsync();
                while (await SubCategoryreader.ReadAsync())
                {
                    subCategory = new ProductSubCategory((int)SubCategoryreader["ProductCategoryID"], (string)SubCategoryreader["Name"])
                    {
                        ID = (int)SubCategoryreader["ID"],
                        IsDeleted = (bool)SubCategoryreader["IsDeleted"],
                        RowVersion = (byte[])SubCategoryreader["RowVersion"],
                        ProductCategory = new ProductCategory((string)SubCategoryreader["CategoryName"])
                    };
                }

                subCategory.Products = new List<Product>();

                SqlCommand cmdProducts = new SqlCommand("GetProductWithInventories", sqlConnect);
                cmdProducts.Parameters.AddWithValue("@SubCategoryID", id);
                cmdProducts.Parameters.AddWithValue("@PageSize", pageSize);
                cmdProducts.Parameters.AddWithValue("@PageIndex", PageIndex);
                cmdProducts.Parameters.Add("@TotalRows", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmdProducts.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productsreader = await cmdProducts.ExecuteReaderAsync();
                while (await Productsreader.ReadAsync())
                {
                    Product product = new Product(id, (int)Productsreader["ProductSubCategoryID"], (string)Productsreader["ProductName"],0,false,0.00m)
                    {
                        ID = (int)Productsreader["ProductID"]
                    };

                    product.ProductImage = Productsreader["ProductImage"] == DBNull.Value ? (ConvertImageToByteArray(100, 100)) : (byte[])Productsreader["ProductImage"];
                    product.Inventories = new List<Inventory>();

                    product.Inventories.Add(new Inventory("",(int)Productsreader["ProductID"],
                        (int)Productsreader["UnitTypeID"], (decimal)Productsreader["Quantity"], (int)Productsreader["BatchID"],
                        (decimal)Productsreader["SellingPrice"],0.00m, (decimal)Productsreader["ReservedQuantity"])
                    {
                        UnitType = new UnitType((string)Productsreader["UnitCode"], (string)Productsreader["UnitTypeName"], false),
                        ID = (int)Productsreader["ID"]
                    });

                    subCategory.Products.Add(product);
                }
                await Productsreader.CloseAsync();
                TotalRows = (int)cmdProducts.Parameters["@TotalRows"].Value;
            } 
            return await Task.FromResult<object>(new Tuple<object, int>(subCategory, TotalRows));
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

        public async Task<object> GetSubCategoriesByCategoryAsync(int categoryID)
        {
            List<ProductSubCategory> subCategories = new List<ProductSubCategory>();
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("GetSubCategoriesCategoryID", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ProductCategoryID", categoryID);
                cmdProduct.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = await cmdProduct.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    subCategories.Add(new ProductSubCategory(categoryID, (string)reader["Name"])
                    {
                         ID = (int)reader["ID"],
                         IsDeleted = (bool)reader["IsDeleted"],
                         CreatedDate = (DateTime)reader["CreatedDate"],
                         ModifiedDate = (DateTime)reader["ModifiedDate"],
                         RowVersion = (byte[])reader["RowVersion"]
                    });
                }
            } 
            return await Task.FromResult<object>(subCategories);
        }
  
        public async Task<object> SearchAsync()
        {
            List<ProductSubCategory> subCategories = new List<ProductSubCategory>();
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("GetAllSubCategories", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    subCategories.Add(new ProductSubCategory((int)reader["ProductCategoryID"], (string)reader["Name"])
                    {
                        ID = (int)reader["ID"], 
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"]
                    });
                }
            } 
          return await Task.FromResult<object>(subCategories);
        }

        public async Task<object> UpdateSubCategoryAsync(ProductSubCategory productSubCategory)
        {
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdProduct = new SqlCommand("UpdateSubCategory", sqlConnect);
                cmdProduct.Parameters.AddWithValue("@ID", productSubCategory.ID);
                cmdProduct.Parameters.AddWithValue("@ProductCategoryID", productSubCategory.ProductCategoryID);
                cmdProduct.Parameters.AddWithValue("@Name", productSubCategory.Name);
                cmdProduct.Parameters.AddWithValue("@IsDeleted", productSubCategory.IsDeleted);
                cmdProduct.Parameters.AddWithValue("@RowVersion", productSubCategory.RowVersion);
                cmdProduct.CommandType = CommandType.StoredProcedure;
                return await cmdProduct.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> GetSubCategoryAndProductAsync(int productSubCategoryID)
        {
            ProductSubCategory subCategory = new ProductSubCategory(0, "");
            using (SqlConnection sqlConnect = new SqlConnection(ConnectionString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdSubCategory = new SqlCommand("GetSubCategoryByID", sqlConnect);
                cmdSubCategory.Parameters.AddWithValue("@SubCategoryID", productSubCategoryID);
                cmdSubCategory.CommandType = CommandType.StoredProcedure;

                SqlDataReader SubCategoryreader = await cmdSubCategory.ExecuteReaderAsync();
                while (await SubCategoryreader.ReadAsync())
                {
                    subCategory = new ProductSubCategory((int)SubCategoryreader["ProductCategoryID"], (string)SubCategoryreader["Name"])
                    {
                        ID = (int)SubCategoryreader["ID"],
                        IsDeleted = (bool)SubCategoryreader["IsDeleted"],
                        RowVersion = (byte[])SubCategoryreader["RowVersion"]
                    };
                }
                subCategory.Products = new List<Product>();

                SqlCommand cmdProducts = new SqlCommand("GetProductBySubCategory", sqlConnect);
                cmdProducts.Parameters.AddWithValue("@SubCategoryID", productSubCategoryID);
                cmdProducts.CommandType = CommandType.StoredProcedure;

                SqlDataReader Productsreader = await cmdProducts.ExecuteReaderAsync();
                while (await Productsreader.ReadAsync())
                {
                    Product product = new Product((int)Productsreader["ProductSubCategoryID"], (int)Productsreader["ProductCategoryID"], (string)Productsreader["Name"], 0, false, 0.00m)
                    {
                        ID = (int)Productsreader["ID"]
                    };                      
                    subCategory.Products.Add(product);
                }
                await Productsreader.CloseAsync(); 
            }
            
            return await Task.FromResult<object>(subCategory);
        }
    }
}
