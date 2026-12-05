namespace CafeOrders.Services;

// =====================================================================
//  KitchenTimerService — ფონური სერვისი თაიმერით („სამზარეულო“).
//
//  BackgroundService — ASP.NET Core-ის საბაზო კლასი (ლექცია 2 —
//  მემკვიდრეობა): ჩვენ მხოლოდ ExecuteAsync-ს ვწერთ (override),
//  დანარჩენს (გაშვება/გაჩერება) ფრეიმვორკი აკეთებს.
//
//  რატომ PeriodicTimer და არა System.Timers.Timer?
//    • System.Timers.Timer ისვრის Elapsed ევენთს — callback შეიძლება
//      ერთმანეთს გადაეფაროს, თუ ერთი ტიკი დიდხანს მუშაობს.
//    • PeriodicTimer (.NET 6+) მუშაობს async/await-ით: ტიკები
//      ყოველთვის რიგრიგობით, არასოდეს ერთდროულად. და ადვილად
//      ჩერდება CancellationToken-ით.
//  (ორივე ვარიანტი პრეზენტაციაშია ნაჩვენები.)
// =====================================================================
public class KitchenTimerService : BackgroundService
{
    // რამდენ ხანში ერთხელ „ტიკავს“ სამზარეულო.
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private readonly IOrderService _orders;
    private readonly ILogger<KitchenTimerService> _logger;

    // Singleton სერვისის მიღება კონსტრუქტორში — უსაფრთხოა.
    // (Scoped სერვისი, მაგ. DbContext, აქ პირდაპირ არ შეიძლება —
    //  BackgroundService თავად Singleton-ია; იქ IServiceScopeFactory გვჭირდება.)
    public KitchenTimerService(IOrderService orders, ILogger<KitchenTimerService> logger)
    {
        _orders = orders;
        _logger = logger;
    }

    // stoppingToken „გაუქმდება“, როცა აპლიკაცია ჩერდება (Ctrl+C).
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("👨‍🍳 სამზარეულო გაიხსნა. ტიკი ყოველ {Sec} წამში.", Interval.TotalSeconds);

        // using — თაიმერი სისტემურ რესურსს იკავებს, ბოლოს უნდა გათავისუფლდეს.
        using var timer = new PeriodicTimer(Interval);

        try
        {
            // WaitForNextTickAsync ელოდება შემდეგ ტიკს და აბრუნებს true-ს.
            // ნაკადი ლოდინის დროს არ იბლოკება (await!) — ის სხვა
            // მოთხოვნებს ემსახურება.
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    _orders.Tick();   // ← აქედან ისვრის StatusChanged ევენთებს
                }
                catch (Exception ex)
                {
                    // ერთი ცუდი ტიკი მთელ სერვისს არ უნდა „კლავდეს“.
                    _logger.LogError(ex, "ტიკის შეცდომა");
                }
            }
        }
        catch (OperationCanceledException)
        {
            // ნორმალური გაჩერება (Ctrl+C) — შეცდომა არ არის.
        }

        _logger.LogInformation("სამზარეულო დაიკეტა.");
    }
}
