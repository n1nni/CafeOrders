namespace CafeOrders.Models;

// =====================================================================
//  MODEL (M) — მენიუს ერთი პოზიცია.
//  მოდელი არის უბრალო C# კლასი: მხოლოდ მონაცემები, HTML-ისა და HTTP-ის
//  შესახებ არაფერი იცის. ეს არის MVC-ის მთავარი იდეა — პასუხისმგებლობის
//  გაყოფა (Separation of Concerns).
// =====================================================================
public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public int CookTicks { get; set; } = 1;
}
