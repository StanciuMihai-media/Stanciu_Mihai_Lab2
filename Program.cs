using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Stanciu_Mihai_Lab2.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<Stanciu_Mihai_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Stanciu_Mihai_Lab2Context")
        ?? throw new InvalidOperationException("Connection string 'Stanciu_Mihai_Lab2Context' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();


app.MapGet("/", context =>
{
    context.Response.Redirect("/Books/Index");
    return Task.CompletedTask;
});

app.Run();
