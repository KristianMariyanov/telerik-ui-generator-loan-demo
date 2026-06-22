using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.SignalR;
using BlazorWebApp.Components;
using BlazorWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddTelerikBlazor();

builder.Services.AddSingleton<ILoanDataService, LoanDataService>();

var chatApiConfig = builder.Configuration.GetSection("ChatApi");
builder.Services.AddHttpClient<IChatService, ChatService>(client =>
{
    client.BaseAddress = new Uri(chatApiConfig["BaseUrl"]!);
    var credentials = Convert.ToBase64String(
        Encoding.ASCII.GetBytes($"{chatApiConfig["Username"]}:{chatApiConfig["Password"]}"));
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Basic", credentials);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.MapStaticAssets();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();