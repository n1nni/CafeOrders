using CafeOrders.Models;

namespace CafeOrders.Services;

// =====================================================================
//  ActivityLog — ივენთის „მსმენელი“ (subscriber).
//
//  ყურადღება: InMemoryOrderService-მა ActivityLog-ის შესახებ არაფერი
//  იცის! ის უბრალოდ „აცხადებს“: შეკვეთა შეიქმნა. ვინც დაინტერესებულია,
//  გამოიწერს. ხვალ შეგვიძლია დავამატოთ EmailNotifier, SmsNotifier,
//  StatisticsCounter... და სერვისში არაფერი შეიცვლება.
//  ეს არის Observer (დამკვირვებლის) შაბლონი — ევენთები მასზეა აგებული.
//
//  IDisposable — როცა აპლიკაცია ჩერდება, DI კონტეინერი გამოიძახებს
//  Dispose()-ს და ჩვენ გამოწერას ვაუქმებთ (-=). წესი: ვინც +=, ის -=.
// =====================================================================
public class ActivityLog : IDisposable
{
    private readonly IOrderService _orders;
    private readonly ILogger<ActivityLog> _logger;

    // ბოლო 15 ჩანაწერი. Queue = რიგი (FIFO)
    private readonly Queue<string> _entries = new();
    private readonly object _sync = new();

    public ActivityLog(IOrderService orders, ILogger<ActivityLog> logger)
    {
        _orders = orders;
        _logger = logger;

        // ---- გამოწერა (subscribe) ----
        // += ამატებს ჩვენს მეთოდს ევენთის „სიაში“.
        // მეთოდის სიგნატურა უნდა ემთხვეოდეს EventHandler<T>-ს:
        //   void Method(object? sender, T e)
        _orders.OrderPlaced += HandleOrderPlaced;
        _orders.StatusChanged += HandleStatusChanged;
    }

    // ---- ივენთის დამმუშავებლები (event handlers) ----
    private void HandleOrderPlaced(object? sender, OrderPlacedEventArgs e)
    {
        Add($"🧾 #{e.Order.Id} {e.Order.CustomerName}: {e.Order.Quantity} × {e.Order.Item.Name}");
    }

    private void HandleStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        var icon = e.NewStatus == OrderStatus.Ready ? "✅" : "🔥";
        Add($"{icon} #{e.Order.Id}: {e.OldStatus} → {e.NewStatus}");
    }

    private void Add(string text)
    {
        var line = $"{DateTime.Now:HH:mm:ss}  {text}";

        // ჩანაწერი კონსოლშიც გამოჩნდება (dotnet run ფანჯარაში).
        _logger.LogInformation("{Line}", line);

        // ევენთი შეიძლება მოვიდეს HTTP ნაკადიდანაც და თაიმერის ნაკადიდანაც.
        lock (_sync)
        {
            _entries.Enqueue(line);
            if (_entries.Count > 15) _entries.Dequeue();
        }
    }

    // უახლესი ზემოთ.
    public IReadOnlyList<string> GetRecent()
    {
        lock (_sync) { return _entries.Reverse().ToList(); }
    }

    // ---- გამოწერის გაუქმება (unsubscribe) ----
    public void Dispose()
    {
        _orders.OrderPlaced -= HandleOrderPlaced;
        _orders.StatusChanged -= HandleStatusChanged;
    }
}
