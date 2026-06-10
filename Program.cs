using Blazored.LocalStorage;
using RpgBlazor.Components;
using RpgBlazor.Services;

var builder = WebApplication.CreateBuilder(args);
//configurar httpclient com a base da api
builder.Services.AddScoped(sp => new HttpClient
{
    //xyz --> seu endereço base da api com / no final
    BaseAddress = new Uri("http://luizfernando.somee.com/RpgApi/")
});

//inicialização da classe para uso em outras classes
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddBlazoredLocalStorage();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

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

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
