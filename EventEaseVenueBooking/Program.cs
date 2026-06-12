using EventEaseVenueBooking.Data;
using EventEaseVenueBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<EventEaseVenueBookingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EventEaseVenueBookingContext") ?? throw new InvalidOperationException("Connection string 'EventEaseVenueBookingContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EventEaseVenueBookingContext>();

    context.Database.Migrate();

    if (!context.EventType.Any())
    {
        context.EventType.AddRange(
            new EventType { TypeName = "Conference" },
            new EventType { TypeName = "Wedding" },
            new EventType { TypeName = "Concert" },
            new EventType { TypeName = "Corporate" },
            new EventType { TypeName = "Private Function" }
        );

        context.SaveChanges();
    }
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
