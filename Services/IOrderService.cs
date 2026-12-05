using CafeOrders.Models;

namespace CafeOrders.Services;

// =====================================================================
//  სერვისის ინტერფეისი 
//
//  კონტროლერი იცნობს მხოლოდ ამ ინტერფეისს და არა კონკრეტულ კლასს.
//  ხვალ InMemoryOrderService-ს თუ EfOrderService-ით შევცვლით,
//  კონტროლერში ერთი ხაზიც არ შეიცვლება — მხოლოდ Program.cs-ში რეგისტრაცია.
//
//  ინტერფეისში ევენთის გამოცხადებაც შეიძლება! ასე ვინც ამ სერვისს
//  იყენებს, იცის, რომ შეუძლია OrderPlaced-ზე გამოწერა.
// =====================================================================
public interface IOrderService
{
    // ---- ევენთები ----
    // EventHandler<T> — .NET-ის მზა დელეგატი:  void (object? sender, T e)
    event EventHandler<OrderPlacedEventArgs>? OrderPlaced;
    event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

    // ---- მონაცემები ----
    IReadOnlyList<MenuItem> GetMenu();
    MenuItem? GetMenuItem(int id);
    IReadOnlyList<Order> GetOrders(OrderStatus? status = null);
    Order? GetOrder(int id);
    Order PlaceOrder(string customerName, int menuItemId, int quantity);

    // თაიმერი იძახებს ყოველ ტიკზე: აწინაურებს შეკვეთების სტატუსს.
    void Tick();
}
