using Splitwise.Repositories;
using Splitwise.Services;
using Splitwise.Strategies;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers(); 
builder.Services.AddControllersWithViews();

// ===============================
// Split Strategies
// ===============================

builder.Services.AddScoped<ISplitStrategy, EqualSplitStrategy>();
builder.Services.AddScoped<ISplitStrategy, ExactSplitStrategy>();
builder.Services.AddScoped<ISplitStrategy, PercentageSplitStrategy>();

builder.Services.AddScoped<ISplitStrategyFactory, SplitStrategyFactory>();


builder.Services.AddScoped<ISplitStrategy, EqualSplitStrategy>();
builder.Services.AddScoped<ISplitStrategy, ExactSplitStrategy>();
builder.Services.AddScoped<ISplitStrategy, PercentageSplitStrategy>();

builder.Services.AddScoped<SplitStrategyFactory>();

// ===============================
// Repositories
// ===============================

builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IGroupRepository, GroupRepository>();
builder.Services.AddSingleton<IExpenseRepository, ExpenseRepository>();

// ===============================
// Services
// ===============================

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddSingleton<IBalanceService, BalanceService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddSingleton<IBalanceService, BalanceService>();

// ===============================
// ID Generator
// ===============================

builder.Services.AddSingleton<IIdGenerator, IdGenerator>();

builder.Services.AddSingleton<IBalanceService, BalanceService>();

builder.Services.AddScoped<
    ISettlementService,
    SettlementService>();

var app = builder.Build();

app.UseHttpsRedirection();

//app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.Run();