using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
// MVC servislerini ekle
builder.Services.AddControllersWithViews();

var app = builder.Build();
// wwwroot içindeki statik dosyalarýn kullanýlmasýný saðla
app.UseStaticFiles();
// Routing konfigürasyonu
app.UseRouting();
// Varsayýlan routing
app.MapControllerRoute(
    name: "default",
    pattern:"{controller=Home}/{action=Index}"
    );

app.Run();

//Controller: MVC yapýsýnda, kullanýcýdan gelen istekleri(request) karþýlayan ve cevaplarý (response) hazýrlayan sýnýflardýr.
//Action: Controller içindeki metotlardýr. Belirli bir isteðe karþýlýk çalýþýr ve veri/ekran döndürür.
//Model: Uygulamadaki verileri ve bu verilerle ilgili iþ kurallarýný temsil eden yapýlardýr.
//View: Kullanýcýya gösterilecek olan, HTML + Razor içeren sayfalardýr.
//Razor: C# kodunu HTML içinde yazmamýzý saðlayan sözdizimidir.
//RazorView: Razor ile hazýrlanmýþ, dinamik içerik oluþturabilen view dosyalarýdýr (.cshtml).
//wwwroot: Statik dosyalarýn(css, js, resim vb.) saklandýðý kök klasördür.
//builder.Build(): Uygulama yapýlandýrmasýný tamamlayýp çalýþtýrýlabilir hale getirir.
//app.Run(): Uygulamayý baþlatýr ve gelen HTTP isteklerini dinlemeye baþlar.
