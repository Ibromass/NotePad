using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NotePad.Context;
using NotePad.Implementation.Repositories;
using NotePad.Interface.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();
builder.Services.AddDbContext<NoteDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("NoteDbContext"),
        new MySqlServerVersion(new Version(8, 0, 34))
    ));


builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<NoteDbContext>();

builder.Services.AddScoped<INoteRepository, NoteRepository>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
