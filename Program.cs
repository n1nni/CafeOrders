// =====================================================================
//  CafeOrders — ლექცია 10-ის სადემონსტრაციო პროექტი
//  თემა: MVC შაბლონი + ევენთები (event) + თაიმერი (PeriodicTimer)
//
//  რას აკეთებს აპლიკაცია?
//    • კაფეს მენიუ და შეკვეთების სია (MVC: Model–View–Controller)
//    • ახალი შეკვეთის შექმნა ფორმით (model binding + ვალიდაცია)
//    • შეკვეთის შექმნისას ისვრის ევენთს OrderPlaced → მას „უსმენს“ ActivityLog
//    • ფონური თაიმერი ყოველ 10 წამში „ამზადებს“ შეკვეთებს:
//        New → Cooking → Ready   (და ყოველ ცვლილებაზე ისვრის StatusChanged ევენთს)
//
//  გაშვება:  dotnet watch   (ან dotnet run)  →  http://localhost:5014
//
//  ფაილების რუკა:
//    1. Models/           — მონაცემები (M)
//    2. Services/         — ბიზნეს ლოგიკა, ივენთები, თაიმერი
//    3. Controllers/      — მოთხოვნის დამმუშავებელი (C)
//    4. Views/            — HTML შაბლონები (V)
//    5. Program.cs        — ყველაფერი ერთად აწყობილი (ეს ფაილი)
// =====================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using CafeOrders.Services;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// 1) სერვისების რეგისტრაცია (Dependency Injection კონტეინერი)
// ---------------------------------------------------------------------

// MVC-ის ჩართვა: კონტროლერები + Razor ხედები (Views).
// Razor Pages-ში იყო AddRazorPages(), აქ — AddControllersWithViews().
builder.Services.AddControllersWithViews();

// IOrderService → InMemoryOrderService.
// Singleton = მთელი აპლიკაციისთვის ერთი ობიექტი. ასე ვაკეთებთ, რადგან
// მონაცემები მეხსიერებაში (List-ში) ინახება — Scoped რომ ყოფილიყო,
// ყოველ მოთხოვნაზე ცარიელი სია დაგვხვდებოდა.
// (რეალურ პროექტში აქ იქნებოდა EF Core-ის DbContext — ლექცია 7.)
builder.Services.AddSingleton<IOrderService, InMemoryOrderService>();

// ActivityLog — ევენთების „მსმენელი“ (subscriber). ესეც Singleton,
// რადგან ერთხელ უნდა გამოიწეროს ევენთები და მთელი დრო იცოცხლოს.
builder.Services.AddSingleton<ActivityLog>();

// KitchenTimerService — ფონური სერვისი (BackgroundService).
// AddHostedService ნიშნავს: აპლიკაციის გაშვებისას ავტომატურად დაიწყოს
// და გაჩერებისას ავტომატურად გაჩერდეს.
builder.Services.AddHostedService<KitchenTimerService>();

// ქართული ტექსტი HTML-ში გამოვიდეს როგორც „კაფე“ და არა &#x10D9;...
// (იგივე ხრიკი, რაც Razor Pages-ის ლექციაზე გამოვიყენეთ.)
builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

var app = builder.Build();

// ActivityLog-ს კონსტრუქტორში ვიწერთ ივენთებზე, ამიტომ
// აქვე ვითხოვთ მას, რომ პირველივე შეკვეთიდან დაიწყოს მოსმენა.
app.Services.GetRequiredService<ActivityLog>();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();   // wwwroot/ ფაილები (css, js, სურათები)
app.UseRouting();       // URL → რომელი კონტროლერი/action?
app.UseAuthorization();

// ---------------------------------------------------------------------
// 4) მარშრუტიზაცია (Conventional routing)
// ---------------------------------------------------------------------
// შაბლონი: /{controller}/{action}/{id?}
//   /                    → HomeController.Index()
//   /Orders              → OrdersController.Index()
//   /Orders/Details/3    → OrdersController.Details(3)
//   /Orders/Create       → OrdersController.Create()
// "=Home" და "=Index" ნაგულისხმევი მნიშვნელობებია, "?" — არასავალდებულო.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
