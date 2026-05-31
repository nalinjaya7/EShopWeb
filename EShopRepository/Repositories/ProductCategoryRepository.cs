using EShopModels;
using EShopModels.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration; 
using System.Data;

namespace EShopRepository.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly string? sqlConneString = string.Empty;
        public ProductCategoryRepository(IConfiguration configuration)
        {
            sqlConneString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> AddAsync(ProductCategory productCategory)
        {
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdCategory = new SqlCommand("InsertProductCategory", sqlConnect);
                cmdCategory.CommandType = CommandType.StoredProcedure;
                cmdCategory.Parameters.AddWithValue("@Name", productCategory.Name);
                return await cmdCategory.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> GetAllSearchBoxItemsAsync()
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("GetInventoriesByProduct", sqlConnect);
                adapter.Fill(dt);
            }

            return await Task.FromResult<object>(dt);
        }

        public async Task<object> DeleteProductCategoryAsync(int id)
        {
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdCategory = new SqlCommand("DeleteProductCategory", sqlConnect);
                cmdCategory.CommandType = CommandType.StoredProcedure;
                cmdCategory.Parameters.AddWithValue("@ID", id);
                return await cmdCategory.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> GetSingleAsync(int id)
        {
            ProductCategory productCategory = new ProductCategory("");
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdCategory = new SqlCommand("GETProductCategory", sqlConnect);
                cmdCategory.CommandType = CommandType.StoredProcedure;
                cmdCategory.Parameters.AddWithValue("@ID", id);
                SqlDataReader sqlDataReader = await cmdCategory.ExecuteReaderAsync();
                while (await sqlDataReader.ReadAsync())
                {
                    productCategory.RowVersion = (byte[])sqlDataReader["RowVersion"];
                    productCategory.IsDeleted = (bool)sqlDataReader["IsDeleted"];
                    productCategory.CreatedDate = (DateTime)sqlDataReader["CreatedDate"];
                    productCategory.ModifiedDate = (DateTime)sqlDataReader["ModifiedDate"];
                    productCategory.ID = (int)sqlDataReader["ID"];
                    productCategory.Name = (string)sqlDataReader["Name"];
                }
            }
            return await Task.FromResult<object>(productCategory);
        }
 
        public async Task<object> UpdateAsync(ProductCategory productCategory)
        {
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdCategory = new SqlCommand("UpdateProductCategory", sqlConnect);
                cmdCategory.CommandType = CommandType.StoredProcedure;
                cmdCategory.Parameters.AddWithValue("@ID", productCategory.ID);
                cmdCategory.Parameters.AddWithValue("@Name", productCategory.Name);
                cmdCategory.Parameters.AddWithValue("@RowVersion_Original", productCategory.RowVersion);
                return await cmdCategory.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> GetCategoryAsync(int id)
        {
            ProductCategory productCategory = new ProductCategory("");
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand cmdCategory = new SqlCommand("GETProductCategory", sqlConnect);
                cmdCategory.Parameters.AddWithValue("@ID", id);
                cmdCategory.CommandType = CommandType.StoredProcedure;
                SqlCommand cmdSubCategory = new SqlCommand("GETProductSubCategoriesByCategory", sqlConnect);
                cmdSubCategory.CommandType = CommandType.StoredProcedure;
                cmdSubCategory.Parameters.Add("@CategoryID", SqlDbType.Int);
                SqlDataReader Categoryreader = await cmdCategory.ExecuteReaderAsync();
                while (await Categoryreader.ReadAsync())
                {
                    productCategory = new ProductCategory((string)Categoryreader["Name"])
                    { 
                        ID = (int)Categoryreader["ID"],
                        IsDeleted = (bool)Categoryreader["IsDeleted"], 
                        RowVersion = (byte[])Categoryreader["RowVersion"]
                    };
                    productCategory.ProductSubCategories = new List<ProductSubCategory>();
                    cmdSubCategory.Parameters["@CategoryID"].Value = productCategory.ID;
                    SqlDataReader SubCategoryreader = await cmdSubCategory.ExecuteReaderAsync();
                    while (await SubCategoryreader.ReadAsync())
                    {
                        productCategory.ProductSubCategories.Add(new ProductSubCategory((int)SubCategoryreader["ProductCategoryID"], (string)SubCategoryreader["Name"])
                        {
                            CreatedDate = (DateTime)SubCategoryreader["CreatedDate"],
                            ID = (int)SubCategoryreader["ID"],
                            IsDeleted = (bool)SubCategoryreader["IsDeleted"],
                            ModifiedDate = (DateTime)SubCategoryreader["ModifiedDate"],
                            RowVersion = (byte[])SubCategoryreader["RowVersion"]
                        });
                    }
                    await SubCategoryreader.CloseAsync();
                }
            }
            return await Task.FromResult<object>(productCategory);
        }

        public async Task<object> SelectAllCategoryWithSubCategoryAsync()
        {
            List<ProductCategory> viewmodels = new List<ProductCategory>();           
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                DataSet ds = new DataSet();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("GETAllProductCategoriesWithSubCategories", sqlConnect);
                sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                sqlDataAdapter.TableMappings.Add("Table", "ProductCategories");
                sqlDataAdapter.TableMappings.Add("Table1", "ProductSubCategories");
                sqlDataAdapter.Fill(ds); 
               
                if(ds.Tables["ProductCategories"] == null || ds.Tables["ProductSubCategories"] == null)
                {
                    return ds;
                }
                foreach (DataRow dritem in ds.Tables["ProductCategories"].Rows)
                {
                    ProductCategory model = new ProductCategory((string)dritem["Name"]) {ID= (int)dritem["ID"] };
                    DataRow[] dtchilds = ds.Tables["ProductSubCategories"].Select("ProductCategoryID = " + (int)dritem["ID"]);
                    foreach (DataRow rowitem in dtchilds)
                    {
                        model.ProductSubCategories.Add(new((int)rowitem["ProductCategoryID"], (string)rowitem["Name"]) { ID = (int)rowitem["ID"] });
                    }
                    viewmodels.Add(model);
                }                
            }
            await Task.CompletedTask;
            return viewmodels;
        }

        public async Task<object> ProductCategoryListAsync()
        {
            List<ProductCategory> viewmodels = new List<ProductCategory>();
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                await sqlConnect.OpenAsync();
                SqlCommand sqlCommand = new SqlCommand("GetProductCategories", sqlConnect);
                sqlCommand.CommandType = CommandType.StoredProcedure;  
                SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    viewmodels.Add(new ProductCategory((string)reader["Name"]) { ID = (int)reader["ID"],IsDeleted = (bool)reader["IsDeleted"] });
                } 
            }
            return viewmodels;
        }

        public async Task<object> GetAllSearchBoxItemsAsync(string searchProduct)
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnect = new SqlConnection(sqlConneString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("GetInventoriesByProductSearch", sqlConnect);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.AddWithValue("@fulltextsearch", searchProduct);
                adapter.Fill(dt);
            }

            return await Task.FromResult<object>(dt);
        }
    }
}
