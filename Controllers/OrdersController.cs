using CafeOrders.Models;
using CafeOrders.Services;
using CafeOrders.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeOrders.Controllers;

// =====================================================================
//  OrdersController — შეკვეთების CRUD-ის ნაწილი (სია, დეტალები, შექმნა).
//  URL-ის პრეფიქსი: /Orders
//
//  კონტროლერი „თხელი“ (thin) უნდა იყოს: იღებს მოთხოვნას, იძახებს
//  სერვისს, ირჩევს ხედს. ბიზნეს ლოგიკა (ფასი, სტატუსები, ივენთები)
//  სერვისშია და არა აქ.
// =====================================================================
public class OrdersController(IOrderService orders) : Controller
{
    // -----------------------------------------------------------------
    //  GET /Orders            → ყველა შეკვეთა
    //  GET /Orders?status=Ready → მხოლოდ მზა
    //
    //  Model binding: პარამეტრი `status` ავტომატურად ივსება query
    //  string-იდან (?status=Ready). enum-ში გადაყვანასაც თავად აკეთებს.
    //  არასწორი მნიშვნელობა (?status=abc) → null → ყველა შეკვეთა.
    // -----------------------------------------------------------------
    public IActionResult Index(OrderStatus? status)
    {
        // ViewData — პატარა „ჩანთა“ დამატებითი ინფოსთვის (აქ: აქტიური ფილტრი).
        // მთავარი მონაცემი მაინც მოდელით გადაეცემა.
        ViewData["Status"] = status;
        return View(orders.GetOrders(status));   // Views/Orders/Index.cshtml
    }

    // -----------------------------------------------------------------
    //  GET /Orders/Details/5
    //  `id` მოდის მარშრუტიდან: {controller}/{action}/{id?}
    // -----------------------------------------------------------------
    public IActionResult Details(int id)
    {
        var order = orders.GetOrder(id);
        if (order is null)
            return NotFound();       // HTTP 404

        return View(order);          // Views/Orders/Details.cshtml
    }

    // -----------------------------------------------------------------
    //  GET /Orders/Create — ცარიელი ფორმის ჩვენება
    //  ?menuItemId=3 — მთავარი გვერდიდან „შეკვეთა“ ღილაკი წინასწარ
    //  ირჩევს კერძს.
    // -----------------------------------------------------------------
    [HttpGet]
    public IActionResult Create(int? menuItemId)
    {
        var vm = new CreateOrderViewModel { MenuItemId = menuItemId };
        FillMenu(vm);
        return View(vm);
    }

    // -----------------------------------------------------------------
    //  POST /Orders/Create — ფორმის მიღება
    //
    //  [HttpPost] — ეს action მხოლოდ POST მოთხოვნაზე მუშაობს
    //
    //  Model binding: ფორმის ველები (name="CustomerName", ...) ავტომატურად
    //  ივსება vm ობიექტის თვისებებში. იგივე სახელები = იგივე მნიშვნელობები.
    // -----------------------------------------------------------------
    [HttpPost]
    public IActionResult Create(CreateOrderViewModel vm)
    {
        // დამატებითი შემოწმება, რომელსაც ატრიბუტი ვერ გააკეთებს:
        // ვინმემ DevTools-ით შეიძლება გამოგზავნოს MenuItemId=999.
        if (vm.MenuItemId is int id && orders.GetMenuItem(id) is null)
            ModelState.AddModelError(nameof(vm.MenuItemId), "ასეთი კერძი არ არსებობს");

        // ModelState.IsValid — ყველა [Required], [Range]... წესი შესრულდა?
        // ⚠ ყოველთვის შეამოწმე სერვერზე! ბრაუზერის ვალიდაციის გამორთვა ადვილია.
        if (!ModelState.IsValid)
        {
            FillMenu(vm);            // სია ფორმიდან არ მოდის — თავიდან ვავსებთ
            return View(vm);         // იგივე ფორმა, შეცდომებით და შეყვანილი მნიშვნელობებით
        }

        // აქ სერვისი ისვრის OrderPlaced ივენთს → ActivityLog ჩაიწერს.
        var order = orders.PlaceOrder(vm.CustomerName.Trim(), vm.MenuItemId!.Value, vm.Quantity);

        // TempData — ცოცხლობს ზუსტად ერთ შემდეგ მოთხოვნამდე.
        // იდეალურია „წარმატებით შეიქმნა“ შეტყობინებისთვის redirect-ის შემდეგ.
        TempData["Message"] = $"შეკვეთა #{order.Id} მიღებულია! სამზარეულო მალე დაიწყებს.";


        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    // დამხმარე მეთოდი (private → action არ არის, URL-ით ვერ გამოიძახებ).
    private void FillMenu(CreateOrderViewModel vm)
    {
        vm.MenuItems = orders.GetMenu().Select(m => new SelectListItem
        {
            Value = m.Id.ToString(),
            Text = $"{m.Name} — {m.Price:0.00} ₾"
        });
    }
}
