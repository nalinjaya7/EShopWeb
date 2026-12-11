using EShopModels.Repository;
using EShopModels.Services;
using EShopRepository.Repositories;
using EShopServices.Services;
using EShopWeb.Common;
using EShopWeb.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Globalization;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
         new CultureInfo("en-US") 
    };

    options.DefaultRequestCulture = new RequestCulture(culture: "en-US", uiCulture: "en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.FallBackToParentCultures = true;
    options.FallBackToParentUICultures = true;
    options.CultureInfoUseUserOverride = true;
    options.SetDefaultCulture("en-US");
    options.RequestCultureProviders = null;
});

builder.Services.AddRazorPages().AddViewOptions(options =>
{
    options.HtmlHelperOptions.ClientValidationEnabled = true;
});
 
builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(60); });
builder.Services.AddDataProtection().SetApplicationName("EShop");
builder.Services.AddScoped(typeof(CryptoParamsProtector));
builder.Services.AddMvc(options =>
{ 
    options.ValueProviderFactories.Add(new CryptoValueProviderFactory());
}); 

var SecretKey = Encoding.ASCII.GetBytes(builder.Configuration["EShopSystemConfig:SignInKey"]);
builder.Services.AddAuthentication(auth =>
{
    auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;   
})
.AddJwtBearer(token =>
{
    token.RequireHttpsMetadata = false;
    token.SaveToken = true;
    token.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        //Same Secret key will be used while creating the token
        IssuerSigningKey = new SymmetricSecurityKey(SecretKey),
        ValidateIssuer = true,
        //Usually, this is your application base URL
        ValidIssuer = "http://localhost:5167/",
        ValidateAudience = true,
        //Here, we are creating and using JWT within the same application.
        //In this case, base URL is fine.
        //If the JWT is created using a web service, then this would be the consumer URL.
        ValidAudience = "http://localhost:5167/",
        RequireExpirationTime = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    token.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        { 
            return System.Threading.Tasks.Task.CompletedTask;
        },
        OnAuthenticationFailed = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized; 
            return System.Threading.Tasks.Task.CompletedTask;
        },
        OnChallenge = ctx =>
        { 
            return Task.FromResult(0); 
        },
        OnMessageReceived = ctx =>
        { 
            return Task.CompletedTask;
        } 
    };    
});

builder.Services.AddControllersWithViews().AddJsonOptions(v => {
    v.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
});
 
builder.Services.Configure<EShopSystemConfig>(builder.Configuration.GetSection("EShopSystemConfig"));
 
builder.Services.AddHttpContextAccessor(); 
builder.Services.AddControllersWithViews().AddJsonOptions(y => y.JsonSerializerOptions.ReferenceHandler = System.Text.Json.JsonSerializerOptions.Default.ReferenceHandler);

builder.Services.AddSingleton<Microsoft.AspNetCore.Mvc.Infrastructure.IActionContextAccessor, Microsoft.AspNetCore.Mvc.Infrastructure.ActionContextAccessor>();
builder.Services.AddSingleton<Microsoft.AspNetCore.Mvc.Routing.IUrlHelperFactory, Microsoft.AspNetCore.Mvc.Routing.UrlHelperFactory>();

builder.Services.Configure<EShopWeb.Common.CustomFileLoggerOptions>(builder.Configuration.GetSection("Logging:CustomLoggingFile:Options"));
builder.Services.AddSingleton<ILoggerProvider, EShopWeb.Common.CustomFileLoggerProvider>();

builder.Services.AddScoped<IInventoryRepository,InventoryRepository>();
builder.Services.AddScoped<IUnitTypeRepository,UnitTypeRepository>();
builder.Services.AddScoped<IProductSubCategoryRepository, ProductSubCategoryRepository>();
builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>(); 
builder.Services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
builder.Services.AddScoped<IShoppingCartItemRepository,ShoppingCartItemRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddSingleton<IEShopUserRepository,EShopUserRepository>();

builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddSingleton<IEShopUserService, EShopUserService>();
builder.Services.AddScoped<IUnitTypeService, UnitTypeService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductSubCategoryService, ProductSubCategoryService>();
builder.Services.AddScoped<IProductCategoryService, ProductCategoryService>(); 
builder.Services.AddScoped<IShoppingCartService, ShoppingCartService>();
builder.Services.AddScoped<IShoppingCartItemService, ShoppingCartItemService>();
builder.Services.AddSingleton<IDefaultUsers, DefaultUsers>();
builder.Services.AddTransient<EmailService>();

builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(Microsoft.AspNetCore.Identity.IdentityConstants.ApplicationScheme, options =>
{
    options.LoginPath = "/LoginUser";
    options.AccessDeniedPath = "/AccessDenied";
});

builder.Services.AddProblemDetails();
var app = builder.Build(); 

 
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            var exceptionHandlerPathFeature =
                context.Features.Get<IExceptionHandlerPathFeature>();

            // Use exceptionHandlerPathFeature to process the exception (for example, 
            // logging), but do NOT expose sensitive error information directly to 
            // the client.
            if (exceptionHandlerPathFeature.RouteValues["area"] != null && (string)exceptionHandlerPathFeature.RouteValues["area"] == "Admin")
            {
                context.Response.Redirect("/Admin/Error");
            }

            if (exceptionHandlerPathFeature.RouteValues["area"] == null)
            {
            context.Response.Redirect("/Error/Error");
            }
        });
    });
 

app.MapControllerRoute(
    name: "Areas",
    pattern: "{area:exists}/{controller=Admin}/{action=Index}/{id?}"
);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization();
app.UseRouting();
app.UseCookiePolicy();
app.UseSession();

app.Use(async (context, next) =>
{
    string? JWToken = context.Session.GetString("JWToken");
    if (!string.IsNullOrEmpty(JWToken))
    {
        if (!context.Request.Headers.Where(x => x.Key == "Authorization").Any())
        {
            context.Request.Headers.Add("Authorization", "Bearer " + JWToken);
        }
    }
    await next();
});
 
app.UseAuthentication();
app.UseAuthorization();
 
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.MapControllerRoute(name: "default",pattern: "{controller=Home}/{action=Index}/{id?}"); 

app.Run();
