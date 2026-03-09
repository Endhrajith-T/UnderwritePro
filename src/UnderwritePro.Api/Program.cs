using Microsoft.EntityFrameworkCore;
using UnderwritePro.Modules.PolicyManagement.Infrastructure;
using UnderwritePro.Modules.PolicyManagement.Application.Interfaces;
using UnderwritePro.Modules.PolicyManagement.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// --- SERVICES SECTION ---

// 1. Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PolicyDbContext>(options =>
	options.UseSqlServer(connectionString));

// 2. Dependency Injection for your Module
builder.Services.AddScoped<IPolicyService, PolicyService>();

// 3. API Essentials (Don't forget these!)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

// --- MIDDLEWARE SECTION ---

// 4. Enable Swagger for testing
 

app.UseHttpsRedirection();
app.UseAuthorization();

// 5. Map your PolicyController endpoints
app.MapControllers();

app.Run();