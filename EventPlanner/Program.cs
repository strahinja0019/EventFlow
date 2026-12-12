using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using EventPlanner.Services.DocumentGeneration;
using EventPlanner.Services.DocumentGeneration.Implementations;
using EventPlanner.Services.DocumentStorage.Implementations;
using EventPlanner.Services.DocumentStorage.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<EventContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<EventContext>();
builder.Services.AddControllersWithViews();






string storageImplementation = builder.Configuration["CurrentDocumentStorageImp"].ToString();

if (storageImplementation == "Hosted")
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else if (storageImplementation == "NoSave")
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}

builder.Services.AddScoped<IEventRepository, EventDbRepository>();
builder.Services.AddScoped<ProgrammeGenerator>();
builder.Services.AddScoped<DocumentGenerationService>();
builder.Services.AddScoped<EventDocumentFactory>();






var app = builder.Build();

// Configure the HTTP request pipeline.
/*
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}*/
app.UseMigrationsEndPoint();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
