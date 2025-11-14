using AutoMapper;
using Newtonsoft.Json;
using VirtualAccountPortal.API.MiddleWare;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Infrastructure.MappingProfile;
using VirtualAccountPortal.Infrastructure.Services.Persistence.UnitOfWork;
using VirtualAccountPortal.Shared.Models;
using VirtualAccountPortal.Shared.Services.ApiCaller;
using VirtualAccountPortal.Shared.Services.ApiCaller.Interface;
using VirtualAccountPortal.Shared.Services.BlobStorage;
using VirtualAccountPortal.Shared.Services.OneToken;
using static VirtualAccountPortal.API.MiddleWare.ShouldBeCorperateViewerRequirement;

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = builder.Configuration;

var hostEnvironment = builder.Environment;
builder.Host.UseSerilog((hostingContext, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(hostingContext.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j} {NewLine}{Exception}");
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

IConfigurationSection appSettingsSection = builder.Configuration.GetSection("AppSettings");
var jwtSettings = appSettingsSection.GetSection("JwtSettings");

builder.Services.Configure<AppSettings>(appSettingsSection);
// Add services to the container.
builder.Services.AddScoped<IDecryptEncryptService, DecryptEncryptService>();
builder.Services.AddScoped<IStaffAuthService, StaffAuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<UserManager<AccountUser>>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IHttpClientWrapper, HttpClientWrapper>();
builder.Services.AddScoped<IHttpClientService, HttpClientService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IMessenger, Messenger>();
builder.Services.AddScoped<IAzureStorage, AzureStorage>();
builder.Services.AddScoped<IUploadService, UploadService>();
builder.Services.AddScoped<IOneTokenService, OneTokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IVirtualAccountService, VirtualAccountService>();
builder.Services.AddScoped<IAccountGeneratedService, AccountGeneratedService>();
builder.Services.AddScoped<IPrefixService, PrefixService>();
builder.Services.AddScoped<ICustomerChargeService, CustomerChargeService>();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationExceptionFilter>();
}).AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Virtual Account Portal API V1",
        Description = "",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
        //Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
               new OpenApiSecurityScheme
                    {
                      Reference = new OpenApiReference
                      {
                          Type = ReferenceType.SecurityScheme,
                          Id = "Bearer"
                      },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                      Array.Empty<string>()
        }
    });
    c.EnableAnnotations();
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    var Key = Encoding.UTF8.GetBytes(jwtSettings.GetSection("SecretKey").Value);

    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.GetSection("SecretKey").Value))
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "CorsPolicy",
        builder => builder.WithOrigins("*")
                          .AllowAnyHeader().AllowAnyHeader()
                          .WithMethods("PUT", "DELETE", "GET", "OPTIONS", "POST")
        );
});

builder.Services.AddAuthorization(config =>
{
    // Add a new Policy with requirement to check for cooperate admin
    config.AddPolicy("ShouldBeCooperateAdmin", options =>
    {
        options.AddRequirements(new ShouldBeCorperateAdminRequirement());
    });

    // Add a new Policy with requirement to check for cooperate viewer
    config.AddPolicy("ShouldBeCooperateViewer", options =>
    {
        options.AddRequirements(new ShouldBeCorperateViewerRequirement());
    });

    // Add a new Policy with requirement to check for cooperate viewer or cooperate admin
    config.AddPolicy("ShouldBeCooperateAdminOrViewer", options =>
    {
        options.AddRequirements(new ShouldBeCorperateAdminOrViewerRequirement());
    });

    // Add a new Policy with requirement to check for initiator
    config.AddPolicy("ShouldBeInitiator", options =>
    {
        options.AddRequirements(new ShouldBeInitiatorRequirement());
    });

    // Add a new Policy with requirement to check for approver
    config.AddPolicy("ShouldBeApprover", options =>
    {
        options.AddRequirements(new ShouldBeApproverRequirement());
    });

    // Add a new Policy with requirement to check for admin
    config.AddPolicy("ShouldBeAdmin", options =>
    {
        options.AddRequirements(new ShouldBeAdminRequirement());
    });

    // Add a new Policy with requirement to check for root admin
    config.AddPolicy("ShouldBeRootAdmin", options =>
    {
        options.AddRequirements(new ShouldBeRootAdminRequirement());
    });

    // Add a new Policy with requirement to check for all admins
    config.AddPolicy("ShouldBeAdminOrInitiatorOrApprover", options =>
    {
        options.AddRequirements(new ShouldBeAdminOrInitiatorOrApproverRequirement());
    });

    // Add a new Policy with requirement to check for all admins
    config.AddPolicy("ShouldBeInitiatorOrApprover", options =>
    {
        options.AddRequirements(new ShouldBeInitiatorOrApproverRequirement());
    });
});

builder.Services.AddScoped<IAuthorizationHandler, ShouldBeCorperateAdminRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeCorperateViewerRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeApproverRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeInitiatorRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeCorperateAdminOrViewerRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeAdminRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeRootAdminRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeInitiatorOrApproverRequirementHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ShouldBeAdminOrInitiatorOrApproverRequirementHandler>();

builder.Services.AddIdentityCore<AccountUser>(opt =>
{
    opt.Password.RequiredLength = 8;
    opt.Password.RequireDigit = false;
    opt.Password.RequireUppercase = false;
    opt.User.RequireUniqueEmail = false;
    opt.Password.RequireNonAlphanumeric = false;
    opt.Lockout.AllowedForNewUsers = false;
})
 .AddEntityFrameworkStores<AppDbContext>()
 .AddDefaultTokenProviders();

var mappingConfiguration = new MapperConfiguration(mc =>
{
    mc.AddProfile(new AutoMapperProfile());
});
IMapper mapper = mappingConfiguration.CreateMapper();

builder.Services.AddSingleton(mapper);

var app = builder.Build();

//TODO: comment-out when going live
app.UseSwagger();
app.UseSwaggerUI(configuration =>
{
    configuration.SwaggerEndpoint("/swagger/v1/swagger.json", "Virtual Account Portal V1");
});

app.UseHttpsRedirection();
app.UseCors(configuration => configuration.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseRouting();
app.UseCors("CorsPolicy");

//app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();