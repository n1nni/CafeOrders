using CafeOrders.Models;

namespace CafeOrders.ViewModels;

// მთავარი გვერდის ViewModel: ერთ ხედს ერთდროულად სჭირდება მენიუ,
// აქტივობის ჟურნალი და მცირე სტატისტიკა. ViewBag-ის ნაცვლად ვიყენებთ
// ტიპიზებულ კლასს — კომპილატორი შეცდომას დაგვიჭერს და IntelliSense მუშაობს.
public class HomeViewModel
{
    public IReadOnlyList<MenuItem> Menu { get; init; } = [];
    public IReadOnlyList<string> Activity { get; init; } = [];
    public int TotalOrders { get; init; }
    public int ReadyOrders { get; init; }
}
