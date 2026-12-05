using CafeOrders.Models;

namespace CafeOrders.Services;

// =====================================================================
//  IOrderService-ის რეალიზაცია, მონაცემები მეხსიერებაში (List).
//  ეს კლასი არის ევენთის „გამომცემი“ (publisher).
//
//  ⚠ ნაკადები (ლექცია 8 — მრავალამოცანიანობა):
//  ამ ობიექტს ერთდროულად იყენებს:
//    • ბევრი HTTP მოთხოვნა (თითოეული თავის ნაკადზე)
//    • KitchenTimerService (თავის ფონურ ნაკადზე)
//  ამიტომ ყველა წაკითხვა/ჩაწერა lock-ით არის დაცული.
// =====================================================================
public class InMemoryOrderService : IOrderService
{
    private readonly object _sync = new();          // lock-ის „გასაღები“
    private readonly List<Order> _orders = [];
    private int _nextId = 1;

    private readonly List<MenuItem> _menu =
    [
        new() { Id = 1, Name = "ესპრესო",          Price = 4.50m,  CookTicks = 1 },
        new() { Id = 2, Name = "კაპუჩინო",          Price = 6.00m,  CookTicks = 1 },
        new() { Id = 3, Name = "აჭარული ხაჭაპური",  Price = 18.00m, CookTicks = 3 },
        new() { Id = 4, Name = "ბლინები თაფლით",    Price = 9.50m,  CookTicks = 2 },
    ];

    // -----------------------------------------------------------------
    //  ევენთის გამოცხადება.
    //  `event` საკვანძო სიტყვა დელეგატს „იცავს“: გარედან შეიძლება
    //  მხოლოდ += (გამოწერა) და -= (გამოწერის გაუქმება).
    //  გარედან ვერავინ გამოიძახებს OrderPlaced(...) ან ვერ წაშლის
    //  სხვის გამოწერებს (OrderPlaced = null) — ეს მხოლოდ ამ კლასს შეუძლია.
    // -----------------------------------------------------------------
    public event EventHandler<OrderPlacedEventArgs>? OrderPlaced;
    public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

    public IReadOnlyList<MenuItem> GetMenu() => _menu;

    public MenuItem? GetMenuItem(int id) => _menu.FirstOrDefault(m => m.Id == id);

    public IReadOnlyList<Order> GetOrders(OrderStatus? status = null)
    {
        lock (_sync)
        {
            // LINQ: ფილტრი მხოლოდ მაშინ, თუ status მოცემულია.
            return _orders
                .Where(o => status == null || o.Status == status)
                .OrderByDescending(o => o.Id)
                .ToList();   // ასლი! lock-ის გარეთ სია უსაფრთხოდ რომ გამოვიყენოთ
        }
    }

    public Order? GetOrder(int id)
    {
        lock (_sync) { return _orders.FirstOrDefault(o => o.Id == id); }
    }

    public Order PlaceOrder(string customerName, int menuItemId, int quantity)
    {
        var item = GetMenuItem(menuItemId)
                   ?? throw new ArgumentException("ასეთი კერძი არ არსებობს", nameof(menuItemId));

        Order order;
        lock (_sync)
        {
            order = new Order
            {
                Id = _nextId++,
                CustomerName = customerName,
                Item = item,
                Quantity = quantity,
                TicksLeft = item.CookTicks
            };
            _orders.Add(order);
        }

        // ევენთს ვისვრით lock-ის გარეთ! მსმენელის კოდი ჩვენი კონტროლის
        // გარეშეა — თუ ის დიდხანს იმუშავებს, lock-ს ტყუილად არ დავიჭერთ.
        OnOrderPlaced(new OrderPlacedEventArgs(order));
        return order;
    }

    public void Tick()
    {
        // ჯერ lock-ის შიგნით ვაგროვებთ ცვლილებებს...
        var changes = new List<OrderStatusChangedEventArgs>();

        lock (_sync)
        {
            foreach (var order in _orders.Where(o => o.Status != OrderStatus.Ready))
            {
                var old = order.Status;

                if (order.Status == OrderStatus.New)
                {
                    order.Status = OrderStatus.Cooking;      // მზარეულმა აიღო
                }
                else if (--order.TicksLeft <= 0)
                {
                    order.Status = OrderStatus.Ready;        // მზადაა!
                }

                if (old != order.Status)
                    changes.Add(new OrderStatusChangedEventArgs(order, old));
            }
        }

        // ...და მერე, lock-ის გარეთ, ვისვრით ევენთებს.
        foreach (var change in changes)
            OnStatusChanged(change);
    }

    // -----------------------------------------------------------------
    //  .NET-ის კონვენცია: ევენთს ისვრის protected virtual On...() მეთოდი.
    //  virtual — მემკვიდრე კლასს შეუძლია ქცევის შეცვლა (override).
    //
    //  ?.Invoke — თუ არავინ არის გამოწერილი, ევენთი null-ია და
    //  უბრალოდ არაფერი მოხდება (NullReferenceException-ის ნაცვლად).
    //  `this` — sender: „მე ვისროლე“.
    // -----------------------------------------------------------------
    protected virtual void OnOrderPlaced(OrderPlacedEventArgs e)
        => OrderPlaced?.Invoke(this, e);

    protected virtual void OnStatusChanged(OrderStatusChangedEventArgs e)
        => StatusChanged?.Invoke(this, e);
}
