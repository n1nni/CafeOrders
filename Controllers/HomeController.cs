using System.Diagnostics;
using CafeOrders.Models;
using CafeOrders.Services;
using CafeOrders.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CafeOrders.Controllers;

// =====================================================================
//  CONTROLLER (C) — მოთხოვნის „დისპეჩერი“.
//
//  წესები, რის მიხედვითაც ASP.NET Core ამ კლასს კონტროლერად ცნობს:
//    • სახელი მთავრდება "Controller"-ით  → URL-ში: /Home
//    • მემკვიდრეობს Controller საბაზო კლასს (აძლევს View(), NotFound()...)
//  ყოველი public მეთოდი = action  → URL-ში: /Home/Index
//
//  Primary constructor (C# 12): (IOrderService orders, ActivityLog activity)
//  DI კონტეინერი თავად გადმოგვცემს ამ ობიექტებს — new არსად ვწერთ.
// =====================================================================
public class HomeController(IOrderService orders, ActivityLog activity) : Controller
{
    // GET /   ან   GET /Home   ან   GET /Home/Index
    public IActionResult Index()
    {
        // 1) Model-იდან მონაცემების აღება
        var all = orders.GetOrders();

        // 2) ViewModel-ის აწყობა — ზუსტად ის, რაც ხედს სჭირდება
        var vm = new HomeViewModel
        {
            Menu = orders.GetMenu(),
            Activity = activity.GetRecent(),
            TotalOrders = all.Count,
            ReadyOrders = all.Count(o => o.Status == OrderStatus.Ready)
        };

        // 3) ხედის არჩევა და მოდელის გადაცემა.
        //    View() ეძებს: Views/Home/Index.cshtml
        //    (კონტროლერის სახელი / action-ის სახელი)
        return View(vm);
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
