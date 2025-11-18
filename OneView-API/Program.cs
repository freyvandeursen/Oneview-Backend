using BusinessLogic;
using DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBusinessLogicServices();
builder.Services.AddDataAccessServices();
builder.Services.SetupDatabase(builder.Configuration);
builder.Services.SetupRedis(builder.Configuration);
builder.Services.SetupAWS(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.EnableAnnotations());


// En random key til signing af token!
// TODO: Skal selvfølgelig flyttes til appsettings eller .env eller noget
const string JwtKey = "this_is_a_super_secret_key_12345678";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = "OneViewAPI",
        ValidAudience = "OneViewClient",
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey))
    });

// Add CORS
builder.Services.AddCors(options => options.AddPolicy("AllowFrontend", policy => policy
        .WithOrigins("https://vitanioneview.duckdns.org", "https://www.vitanioneview.duckdns.org") // frontend URL
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithExposedHeaders("Content-Disposition")));

var app = builder.Build();

// Run the Database updater
DataAccess.DependencyInjection.ApplyDatabaseUpdates(app.Services);

if (app.Environment.IsDevelopment() || app.Environment.IsProduction()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// IMPORTANT: CORS must come before authorization and endpoints
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// This ensures OPTIONS requests are allowed (if you’re not already handling them in controllers)
app.Use(async (context, next) => {
    if (context.Request.Method == "OPTIONS") {
        context.Response.StatusCode = 200;
        return;
    }
    await next();
});

app.Run();