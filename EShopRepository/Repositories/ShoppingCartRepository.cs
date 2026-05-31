using EShopModels;
using EShopModels.Common;
using EShopModels.Repository;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;

namespace EShopRepository.Repositories
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly string? ConnectionString=string.Empty;
        public ShoppingCartRepository(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<object> CheckOutCartAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand cmd = new SqlCommand("CheckOutCart", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<object> GetShoppingCartAsync(int userID)
        {
            ShoppingCart shoppingCart=new ShoppingCart(userID,0.00m,0.00m,0.00m);
            List<ShoppingCartItem> items = new List<ShoppingCartItem>();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand("GetShoppingCartDetailsByUser", connection);
                command.Parameters.AddWithValue("@UserID", userID);
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    shoppingCart = new ShoppingCart((int)reader["UserID"], (decimal)reader["GrossAmount"], (decimal)reader["DiscountAmount"], (decimal)reader["TaxAmount"])
                    {
                        ID = (int)reader["ID"],
                        ShoppingCartStatus = (ShoppingCartStatus)Enum.Parse(typeof(ShoppingCartStatus),reader["ShoppingCartStatus"].ToString()),
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"],
                        IsDeleted = (bool)reader["IsDeleted"],
                        RowVersion = (byte[])reader["RowVersion"],
                        User = new EShopUser((int)reader["UserID"], (string)reader["UserName"], (string)reader["FirstName"],(reader["LastName"] == DBNull.Value ? "" : (string)reader["LastName"]), (reader["Address"] == DBNull.Value ? "" : (string)reader["Address"]), (string)reader["Email"], (bool)reader["IsActive"], (Guid)reader["ActivationCode"], "",(Roles)Enum.Parse(typeof(Roles),reader["RoleName"].ToString()))
                    };

                    await reader.NextResultAsync();

                    while (await reader.ReadAsync())
                    {
                        shoppingCart.ShoppingCartItems.Add(new ShoppingCartItem((int)reader["ShoppingCartID"], (int)reader["ProductID"], (int)reader["UnitTypeID"], (decimal)reader["UnitPrice"], (decimal)reader["LineDiscount"], (decimal)reader["Quantity"])
                        {
                            ID = (int)reader["ID"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            ModifiedDate = (DateTime)reader["ModifiedDate"],
                            IsDeleted = (bool)reader["IsDeleted"],
                            RowVersion = (byte[])reader["RowVersion"],
                            Product = new Product((int)reader["ProductSubCategoryID"], (int)reader["ProductCategoryID"], (string)reader["Name"],  (int)reader["ReOrderLevel"], (bool)reader["TaxInclude"], (decimal)reader["TaxRate"])
                            {
                                ProductImage = (reader["ProductImage"] == DBNull.Value) ? (ConvertImageToByteArray(100, 100)) : (byte[])reader["ProductImage"],
                                BarCode = (string)reader["BarCode"],
                                ItemCode = (string)reader["ItemCode"]
                            },
                            UnitType = new UnitType(" ", (string)reader["UnitTypeName"], false)
                        });
                    }
                }
            } 
            return await Task.FromResult<object>(shoppingCart);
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
    }
}
