namespace CafeOrders.Models;

// =====================================================================
//  ივენთის არგუმენტები (EventArgs)
//
//  .NET-ის კონვენცია: ივენთი გადასცემს ორ რამეს —
//    1) object? sender  — ვინ ისროლა ივენთი
//    2) TEventArgs e    — დამატებითი ინფორმაცია (ეს კლასები)
//
//  EventArgs-დან მემკვიდრეობა — კონვენციაა, რომ ყველა
//  ივენთის მონაცემი ერთი საერთო საბაზო ტიპიდან მოდიოდეს.
// =====================================================================

// „ახალი შეკვეთა შეიქმნა“
public class OrderPlacedEventArgs : EventArgs
{
    public OrderPlacedEventArgs(Order order) => Order = order;
    public Order Order { get; }
}

// „შეკვეთის სტატუსი შეიცვალა“ — ძველი და ახალი მნიშვნელობით
public class OrderStatusChangedEventArgs : EventArgs
{
    public OrderStatusChangedEventArgs(Order order, OrderStatus oldStatus)
    {
        Order = order;
        OldStatus = oldStatus;
    }

    public Order Order { get; }
    public OrderStatus OldStatus { get; }
    public OrderStatus NewStatus => Order.Status;
}
