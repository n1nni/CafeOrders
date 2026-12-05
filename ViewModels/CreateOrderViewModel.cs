using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeOrders.ViewModels;

// =====================================================================
//  VIEW MODEL — მოდელი, რომელიც სპეციალურად ერთი ხედისთვისაა.
//
//  რატომ არა პირდაპირ Order?
//    • ფორმას სჭირდება ის, რაც Order-ს არ აქვს (ჩამოსაშლელი სია MenuItems)
//    • Order-ს აქვს ის, რაც ფორმაში არ უნდა იყოს (Id, Status, CreatedAt) —
//      თუ პირდაპირ Order-ს მივიღებთ, მომხმარებელს შეუძლია ხელით
//      გამოგზავნოს Status=Ready (overposting — ლექცია 9-ის „ჰაკერი“!)
//
//  Data Annotations — ატრიბუტები (ლექცია 3), რომლებითაც ვალიდაციის
//  წესებს ვწერთ. ისინი მოქმედებს ორივე მხარეს:
//    ბრაუზერში (jQuery validation) და სერვერზე (ModelState.IsValid).
// =====================================================================
public class CreateOrderViewModel
{
    [Required(ErrorMessage = "სახელი სავალდებულოა")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "სახელი: 2–30 სიმბოლო")]
    [Display(Name = "სტუმრის სახელი")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "აირჩიეთ კერძი")]
    [Display(Name = "კერძი")]
    public int? MenuItemId { get; set; }   

    [Range(1, 10, ErrorMessage = "რაოდენობა: 1-დან 10-მდე")]
    [Display(Name = "რაოდენობა")]
    public int Quantity { get; set; } = 1;

    // ჩამოსაშლელი სიის ელემენტები. ფორმიდან არ მოდის — კონტროლერი
    // ავსებს ყოველ ჯერზე, სანამ ხედს აჩვენებს.
    public IEnumerable<SelectListItem> MenuItems { get; set; } = [];
}
