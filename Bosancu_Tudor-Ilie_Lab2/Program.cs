using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy",
        policy => policy.RequireRole("Admin"));
});


// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Books");
    options.Conventions.AllowAnonymousToPage("/Books/Index");
    options.Conventions.AllowAnonymousToPage("/Books/Details");
    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
});


// DbContext pentru aplica?ia ta (Books, Publishers, Members etc.)
builder.Services.AddDbContext<Bosancu_Tudor_Ilie_Lab2Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Bosancu_Tudor_Ilie_Lab2Context")
        ?? throw new InvalidOperationException("Connection string 'Bosancu_Tudor_Ilie_Lab2Context' not found.")
    ));

// DbContext pentru Identity
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Bosancu_Tudor_Ilie_Lab2Context")
        ?? throw new InvalidOperationException("Connection string 'Bosancu_Tudor_Ilie_Lab2Context' not found.")
    ));

// Identity (O SINGUR? DAT?!)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    
})
    .AddRoles<IdentityRole>()
.AddEntityFrameworkStores<LibraryIdentityContext>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
