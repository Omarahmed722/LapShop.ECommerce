using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
///////////////////////////////////////////////////////
#region JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(ctr =>
{
ctr.TokenValidationParameters = new TokenValidationParameters
{
     ValidIssuer = builder.Configuration["Jwt:Issuer"],
     ValidAudience = builder.Configuration["Jwt:Audience"],
     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),

     ValidateIssuer = true,
     ValidateAudience = true,
     ValidateLifetime = false,
     ValidateIssuerSigningKey = true
};
}); 
#endregion
///////////////////////////////////////////////////////
#region Swagger

builder.Services.AddSwaggerGen(Options =>
{
    Options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Lap Shop Api",
        Description = "api to access items and related categories",
        TermsOfService = new Uri("https://OmarAh.net/"),
        Contact = new OpenApiContact
        {
            Email = "info@OmarAh.net",
            Name = "Omar Ahmed",
            Url = new Uri("https://OmarAh.net/")
        },
        License = new OpenApiLicense
        {
            Name = "It OmarEng Licence",
            Url = new Uri("https://OmarAh.net/")
        }
    });
    var xmlComments = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var fullPath = Path.Combine(AppContext.BaseDirectory, xmlComments);
    Options.IncludeXmlComments(fullPath);
});
#endregion
///////////////////////////////////////////////////////
#region Custem Services
builder.Services.AddDbContext<LapShopContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddBussinesInBll();

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache(); 
#endregion
///////////////////////////////////////////////////////
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/error");

    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(Options =>
{
    Options.SwaggerEndpoint("/Swagger/v1/swagger.json", "v1");
    Options.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// مسار الـ Areas (المناطق) - تمت إضافة {id?} في النهاية
app.MapControllerRoute(
    name: "LandingPages",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}").RequireAuthorization(); // <--- التعديل هنا

// المسار الافتراضي (Default Route)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}").RequireAuthorization();

app.Run();

