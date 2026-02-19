using Forum.Infrastructure;
using Forum.Infrastructure.Auth;
using Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dbPath = Path.Combine(AppContext.BaseDirectory, "forum.db");
builder.Services.AddDbContext<ForumDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));


builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredLength = 6;      
    options.User.RequireUniqueEmail = true;   
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<ForumDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtSection = builder.Configuration.GetSection("Jwt");


var keyBytes = Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "dev-secret-key-change-in-prod-32-bytes-minimum!!");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;


        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,                          
            ValidateAudience = true,                        
            ValidateIssuerSigningKey = true,               
            ValidIssuer = jwtSection["Issuer"],           
            ValidAudience = jwtSection["Audience"],       
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes) 
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});
builder.Services.AddScoped<JwtTokenService, JwtTokenService>();

var app = builder.Build();
await DataSeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.Run();

