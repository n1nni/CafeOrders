namespace CafeOrders.Models;

// შეკვეთის მდგომარეობა. enum = დასახელებული მუდმივების ნაკრები.
public enum OrderStatus
{
    New,      // ახალი — ახლახან შეიქმნა
    Cooking,  // მზადდება — თაიმერმა აიღო
    Ready     // მზადაა — შეიძლება გატანა
}

// =====================================================================
//  MODEL (M) — შეკვეთა. ეს არის „დომენის“ მოდელი: ასე ინახება
//  შეკვეთა სისტემაში. ფორმისთვის ცალკე კლასს ვიყენებთ —
//  იხ. ViewModels/CreateOrderViewModel.cs (რატომ — იქ წერია).
// =====================================================================
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public MenuItem Item { get; set; } = null!;
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // რამდენი ტიკი დარჩა მომზადებამდე (თაიმერი ამცირებს).
    public int TicksLeft { get; set; }

    // გამოთვლადი თვისება — ბაზაში/მეხსიერებაში არ ინახება,
    // ყოველ ჯერზე ითვლება. ხედს შეუძლია პირდაპირ გამოიყენოს.
    public decimal Total => Item.Price * Quantity;
}
