using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Mappers.Profiles;
using AlibabaClone.Application.Services;
using AlibabaClone.Domain.Framework.Interfaces;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountsRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.CompanyRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.LocationRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.VehicleRepositories;
using AlibabaClone.Infrastructure;
using AlibabaClone.Infrastructure.Framework.Base;
using AlibabaClone.Infrastructure.Services;
using AlibabaClone.Infrastructure.Services.AccountsServices;
using AlibabaClone.Infrastructure.Services.CompanyServices;
using AlibabaClone.Infrastructure.Services.LocationServices;
using AlibabaClone.Infrastructure.Services.TransactionServices;
using AlibabaClone.Infrastructure.Services.TransportationServices;
using AlibabaClone.Infrastructure.Services.VehicleServices;
using AlibabaClone.Infrastructure.Seeders;
using AlibabaClone.WebAPI.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AlibabaCloneDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Development")));

#region [ - Repositories - ]

builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountRoleRepository, AccountRoleRepository>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();
builder.Services.AddScoped<IGenderRepository, GenderRepository>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();

builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationTypeRepository, LocationTypeRepository>();

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ITransactionTypeRepository, TransactionTypeRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();

builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketOrderRepository, TicketOrderRepository>();
builder.Services.AddScoped<ITicketStatusRepository, TicketStatusRepository>();
builder.Services.AddScoped<ITransportationRepository, TransportationRepository>();

builder.Services.AddScoped<ISeatRepository, SeatRepository>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();

#endregion

#region [ - Unit of Work - ]

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

#endregion

#region [ - Services - ]

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddScoped<ICityService, CityService>();

builder.Services.AddScoped<ITransportationService, TransportationService>();
builder.Services.AddScoped<ITransportationLockService, TransportationLockService>();
builder.Services.AddScoped<ITicketOrderService, TicketOrderService>();
builder.Services.AddScoped<ICouponService, CouponService>();

builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddScoped<IPdfGenerator, PdfGenerator>();

#endregion

#region [ - AutoMapper - ]
builder.Services.AddAutoMapper(typeof(MappingProfile));
#endregion

#region [ - Cors - ]
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
#endregion

#region [ - JWT - ]
builder.Services.AddScoped<IJWTGenerator, JWTGenerator>();
builder.Services.Configure<JWTSettings>(builder.Configuration.GetSection("JWT"));

var jWTSetting = builder.Configuration.GetSection("JWT").Get<JWTSettings>();
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jWTSetting.Issuer,

            ValidateAudience = true,
            ValidAudience = jWTSetting.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jWTSetting.Key)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();
#endregion

var app = builder.Build();

//// Seed the database
//using (var scope = app.Services.CreateScope())
//{
//    var dbContext = scope.ServiceProvider.GetRequiredService<AlibabaCloneDbContext>();
//    await DbInitializer.SeedAsync(dbContext);
//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.UseCors("Frontend");

app.Run();
