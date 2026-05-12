using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Allow public access
//builder.WebHost.UseUrls("http://192.168.33.170:5000");
//builder.WebHost.UseUrls("http://192.168.33.184:2001");
builder.WebHost.UseUrls("http://192.168.33.105:2001");


//string pathToKey = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "healthcare-d1ae0-firebase-adminsdk-fbsvc-cc0e14d720.json");

//var credential = GoogleCredential.FromFile("healthcare-d1ae0-firebase-adminsdk-fbsvc-cc0e14d720.json");
//var token = await credential.UnderlyingCredential
//    .GetAccessTokenForRequestAsync();

// Firebase initialization (RUN ONCE)
if (FirebaseApp.DefaultInstance == null && File.Exists("serviceAccountKey.json"))
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("serviceAccountKey.json")
    });
}
//var credential = GoogleCredential
//    .FromFile("healthcare-d1ae0-firebase-adminsdk-fbsvc-a1a37650d7.json")
//    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

//FirebaseApp.Create(new AppOptions
//{
//    Credential = credential
//});


//Console.WriteLine(credential);


//FirebaseApp.Create(new AppOptions()
//{
//    //Credential = GoogleCredential.GetApplicationDefault(),
//    ProjectId = "healthcare-d1ae0",
//    Credential = GoogleCredential.FromFile(pathToKey).CreateScoped("https://www.googleapis.com/auth/firebase.messaging"),
//});

//var jsonPath = Path.Combine(AppContext.BaseDirectory, "healthcare-d1ae0-firebase-adminsdk-fbsvc-ffd09bb334.json");

//if (!File.Exists(jsonPath))
//{
//    throw new FileNotFoundException("Firebase service account JSON not found", jsonPath);
//}

//// Create credential with explicit FCM scope
//var credential = GoogleCredential
//    .FromFile(jsonPath)
//    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

//// Initialize FirebaseApp once
//FirebaseApp.Create(new AppOptions
//{
//    Credential = credential,
//    ProjectId = "healthcare-d1ae0"
//});

//FirebaseInitializer.Init();
// 🔴 Firebase INIT (ត្រូវមាន!)
//var firebasePath = Path.Combine(
//    AppContext.BaseDirectory,
//    "healthcare-d1ae0-firebase-adminsdk-fbsvc-a1a37650d7.json"
//);

//if (!File.Exists(firebasePath))
//{
//    throw new Exception("Firebase service account NOT FOUND");
//}

//FirebaseApp.Create(new AppOptions
//{
//    Credential = GoogleCredential.FromFile(firebasePath)
//});

// 🔥 Explicit OAuth scope (THIS FIXES YOUR ERROR)
//var credential = GoogleCredential
//    .FromFile("healthcare-d1ae0-firebase-adminsdk-fbsvc-ffd09bb334.json")
//    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

//FirebaseApp.Create(new AppOptions
//{
//    Credential = credential,
//    ProjectId = "healthcare-d1ae0"
//});



//var credentialPath = Path.Combine(
//    AppContext.BaseDirectory,
//    "healthcare-d1ae0-firebase-adminsdk-fbsvc-ffd09bb334.json"
//);

//// 🔥 IMPORTANT: force Google SDK to use this file
//Environment.SetEnvironmentVariable(
//    "GOOGLE_APPLICATION_CREDENTIALS",
//    credentialPath
//);

//FirebaseApp.Create(new AppOptions
//{
//    Credential = GoogleCredential.GetApplicationDefault()
//});



//FirebaseApp.Create(new AppOptions()
//{
//    Credential = GoogleCredential.FromFile("healthcare-d1ae0-firebase-adminsdk-fbsvc-a1a37650d7.json")
//});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddScoped<IPropertyService, PropertyService>();
//builder.Services.AddScoped<NotificationService>();
//builder.Services.AddScoped<BadgeService>();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")!, x => x.UseNetTopologySuite()));

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<RoleManager<IdentityRole>>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

// Configure ASP.NET Identity
//builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
//{
//    // Optional: Configure Identity options (e.g., password requirements)
//    options.Password.RequireDigit = true;
//    options.Password.RequiredLength = 6;
//    options.Password.RequireNonAlphanumeric = false;
//    options.Password.RequireUppercase = false;
//    options.Password.RequireLowercase = false;
//})
//.AddEntityFrameworkStores<ApplicationDbContext>()
//.AddDefaultTokenProviders();

// Add JWT Authentication
// Configure JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
           
            ClockSkew = TimeSpan.Zero, // 👈 no extra time allowance (default is 5 min)
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Console.WriteLine("❌ JWT Auth failed: " + ctx.Exception.Message);
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                Console.WriteLine("⚠️ JWT Challenge: " + ctx.ErrorDescription);
                return Task.CompletedTask;
            }
        };

    });

builder.Services.AddAuthorization(); // Enable [Authorize]
// Add services to the container.
builder.Services.AddHttpClient();

//builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Upload API", Version = "v1" });
});



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Admin", "Doctor", "Patient", "Nurse","User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles(); // default wwwroot

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.WebRootPath, "uploads")),
    RequestPath = "/uploads"
});


// ✅ Custom API key middleware runs BEFORE authentication
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value;

    // Allow static files without API Key
    if (path!.StartsWith("/uploads") || path.StartsWith("/images"))
    {
        await next();
        return;
    }

    if (!context.Request.Headers.TryGetValue("X-Api-Key", out var extractedApiKey))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("API Key is missing");
        return;
    }

    var configuredApiKey = builder.Configuration["Jwt:Key"];
    if (!string.Equals(extractedApiKey, configuredApiKey))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Invalid API Key");
        return;
    }

    await next(); // pass to JWT auth
});

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthentication();  // JWT authentication
app.UseAuthorization();

app.MapControllers();



app.Run();

public partial class Program { }




