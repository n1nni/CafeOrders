## სავარჯიშოები სტუდენტებისთვის
1. **მარტივი:** მენიუს დაამატეთ ახალი კერძი (`InMemoryOrderService._menu`). ნახეთ, რომ ხედში არაფერი შეგიცვლიათ.
2. **ივენთი:** შექმენით `StatisticsCounter` კლასი. გამოიწერეთ `OrderPlaced`, დაითვალეთ შემოსავალი (`Total`) და აჩვენეთ მთავარ გვერდზე.
3. **თაიმერი:** შეცვალეთ `Interval` 3 წამზე. დაამატეთ სტატუსი `PickedUp`: მზა შეკვეთა 30 წამის შემდეგ ავტომატურად „გაიტანება“.
4. **MVC:** დაამატეთ action `Cancel(int id)` (`[HttpPost]`). ის აუქმებს მხოლოდ `New` შეკვეთას, ისვრის `StatusChanged`-ს და აბრუნებს `RedirectToAction`-ს.
5. **ბონუსი:** `InMemoryOrderService` შეცვალეთ `EfOrderService`-ით (EF Core + SQLite). მინიშნებები: DbContext Scoped-ია, ამიტომ `KitchenTimerService`-ს დასჭირდება `IServiceScopeFactory`. ივენთები გაიტანეთ ცალკე Singleton კლასში, რადგან Scoped სერვისი ყოველ მოთხოვნაზე ახლიდან იქმნება და გამოწერები დაიკარგება.