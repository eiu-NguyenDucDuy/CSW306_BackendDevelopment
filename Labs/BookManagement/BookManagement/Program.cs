using BookManagement.Data;
using BookManagement.Handlers;
using BookManagement.Requirements;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Load JWT settings from configuration
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

// Ensure key is not null or empty to avoid CS8604
if (string.IsNullOrEmpty(key))
{
    throw new InvalidOperationException("JWT SecretKey is not configured.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options =>
       {
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidateAudience = true,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               ValidIssuer = issuer,
               ValidAudience = audience,
               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
           };
       });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ActiveUserOnly", policy =>
    policy.RequireClaim("IsActive", "True"));
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOrLibrarian", policy =>
    policy.RequireRole("Admin", "Librarian"));
});

builder.Services.AddSingleton<IAuthorizationHandler, MinimumMembershipHandler>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MinimumMembership",
        policy => policy.Requirements.Add(new MinimumMembershipRequirement(30)));
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageActiveCategories", policy =>
    policy.RequireRole("Admin")
    .RequireClaim("CanManageCategories", "True"));
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedEmailOnly", policy =>
        policy.RequireClaim("EmailVerified", "True"));
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
