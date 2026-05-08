using APID01.Configurations;
using APID01.Filters;
using APID01.MiddleWares;
using APID01.Model;
using APID01.Model.Seeding;
using APID01.Repo;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MySol.Models.Middlewares;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


#region configure Service API  and Filters

builder.Services.AddControllers(options =>
{
    //options.Filters.Add<CustomExceptionFilter>();
    //options.Filters.Add<CustomResultFilter>();
})
.AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

#endregion
#region AddCors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

#endregion
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
#region Apply Swagger Generetion
builder.Services.AddSwaggerGen();
#endregion
#region Register DbContext
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion
#region Register Identity and JWT Token
    builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDBContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(o =>
{
    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(op =>
{

    op.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateAudience = true,
        ValidAudience ="http://localhost:5015/",
        ValidateIssuer = true,
        ValidIssuer = "http://localhost:5011/",
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("This is my secret key for JWT token generation")),
    };

});

#region Role



#endregion

#endregion
#region  Register Custom Service
builder.Services.AddScoped<IGenericRepo<Student>, StudentRepo>();
builder .Services.AddScoped<IDepartmentRepo,DepartmentRepo>();
builder.Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
#endregion
#region Register Logging


Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

#endregion

var app = builder.Build();
app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
#region Applying MiddleWares

app.UseCustomLoggingMiddleware();
//app.UseCustomExceptionMiddleware();
#endregion


app.MapGet("/hello", () => "Hello EveryOne ");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    await SeedRoles.SeedRolesAsync(services);
}

app.Run();
