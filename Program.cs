using AssetManagement_FrontEnd;
using AssetManagement_FrontEnd.AssetBackUp;
using AssetManagement_FrontEnd.Auth;
using AssetManagement_FrontEnd.Services;
using AssetManagement_FrontEnd.Services.Account;
using AssetManagement_FrontEnd.Services.Category;
using AssetManagement_FrontEnd.Services.Report;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. HTTP CLIENT CHO AUTH (KHÔNG có interceptor - tránh circular dependency)
builder.Services.AddHttpClient("AuthAPI", client =>
{
    client.BaseAddress = new Uri("https://saturable-subfalciform-elayne.ngrok-free.dev/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
});

// 2. HTTP CLIENT CHO API (CÓ interceptor)
builder.Services.AddTransient<JwtInterceptor>();
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("https://saturable-subfalciform-elayne.ngrok-free.dev/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
})
.AddHttpMessageHandler<JwtInterceptor>();

// 3. Default HttpClient (dùng cho injection trực tiếp)
builder.Services.AddScoped(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return factory.CreateClient("API");
});

// 4. SERVICES
builder.Services.AddScoped<AuthService>();
builder.Services.AddAuthorizationCore();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();
builder.Services.AddMudServices();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<AssetService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<HandoverService>();
builder.Services.AddScoped<RecoveryService>();
builder.Services.AddScoped<TransferService>();
builder.Services.AddScoped<KivaHandoverService>();
builder.Services.AddScoped<KivaRecoveryService>();
builder.Services.AddScoped<KivaTransferService>();
builder.Services.AddScoped<HistoryService>();
builder.Services.AddScoped<InventoryService>();

// 5. AUTHORIZATION POLICIES
builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("GrantPermissionOnly", policy =>
    {
        policy.RequireRole("Admin");
        policy.RequireClaim("permission", "GrantPermission");
    });
});

await builder.Build().RunAsync();