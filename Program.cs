using Microsoft.EntityFrameworkCore;
using AdSoyad_Sinav;

var builder = WebApplication.CreateBuilder(args);

// MVC Servislerini Ekle
builder.Services.AddControllersWithViews();

// Veritabanı Context Bağlantısı
builder.Services.AddDbContext<KampusContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SomeeBaglantisi")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Standart MVC Rota Şeması (Sonsuz döngü yaratan ekstra yönlendirmeler tamamen temizlendi)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();