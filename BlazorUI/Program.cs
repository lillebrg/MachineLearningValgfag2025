using BlazorUI.Components;
using BlazorUI.Services;
using ChatBot.Interfaces;
using ChatBot.Repositories;
using Models;
using NLG;
using NLU;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<IDialogManager, DialogManager>();
builder.Services.AddScoped<INLGRepository, NLGRepository>();
builder.Services.AddScoped<INLURepository, NLURepository>();
builder.Services.AddScoped<IFAQRepository, FAQRepository>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<ChatSession>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
