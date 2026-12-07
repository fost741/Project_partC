# Проєкт (частина C): Делегати. Події

## Предметна область

Програма моделює предметну область **«Мережа кавових кіосків самообслуговування»** (`CoffeeNetwork` / `CoffeeKiosk`), розширену подієво-орієнтованою взаємодією та використанням делегатів .NET.

### Основні сутності предметної області:

* **Мережа кав'ярень (`CoffeeNetwork`)**: об'єднує кавові кіоски (`Kiosks`), забезпечує додавання нових точок продажу (`AddKiosk`) та підрахунок сумарної денної виручки мережі (`GetTotalDailyRevenue`).
* **Кавовий кіоск (`CoffeeKiosk`)**: описується ідентифікатором (`KioskId`), адресою (`Address`), складом інгредієнтів (`Stock`), списком виконаних замовлень (`CompletedOrders`), поточним станом (`KioskStatus`: *Active, OutOfIngredients, Manintenance, Offline*) та подіями `OrderCompleted` і `KioskOutOfIngredients`.
* **Склад інгредієнтів (`IngredientStock`)**: зберігає залишки інгредієнтів (`IngredientsMap`), перевіряє їхню достатність і списує за рецептом (`CheckAndDeduct`), а також підтримує поповнення запасів (`RefillStock`).
* **Напої (`Beverage` та похідні класи `Espresso`, `Americano`, `Cappuccino`, `Latte`, `Matcha`)**: класифікуються за назвою (`Name`), категорією (`Category`: *Coffee, Tea*), ціною (`Price`), допустимим об'ємом (`VolumeMl`: *50, 250, 500 мл*), рецептом інгредієнтів (`Recipe`) та часом приготування (`GetPreparationTimeSec`).
* **Замовлення (`Order`)**: містить перелік обраних напоїв (`Items`), загальну вартість (`TotalPrice`), статус (`OrderStatus`: *Waiting, Paid, Preparing, Ready, Completed, Canceled*), інформацію про транзакцію оплати (`PaymentType`: *Card, QRCode, Bonuses, Cash*) та події `OrderPaid` і `OrderRefunded`.
* **Клієнт (`Customer`)**: представляє користувача програми лояльності з унікальним кодом (`CustomerId`), повним ім'ям (`FullName`) та бонусним балансом (`BonusBalance`).

## **Мета роботи**

* Навчитися використовувати в класах власні та стандартні делегати .NET (`Action`, `Func`, `Predicate`), а також реалізовувати події (`events`) для сповіщення про зміну стану об'єктів у предметній області.

## Основні вимоги та їх реалізація

1. **Використання делегатів .NET та власного делегата**:
   * **Власний делегат (`OrderPaymentHandler`)**: оголошено делегат `OrderPaymentHandler(Order order, PaymentType paymentType, decimal amount)` для обробки події оплати замовлення.
   * **`Action<...>`**: використано як основу для подій (`Action<CoffeeKiosk, Order>`, `Action<CoffeeKiosk, string>`, `Action<Order, string>`) та як делегат сповіщень `Action<string> Notify` у `CoffeeKioskApp`.
   * **`Func<...>`**: використано у допоміжних методах `CreateNew<T>`, `AddItem<T>`, `SelectItem<T>` та `ReadString` для передачі логіки створення, валідації та форматування об'єктів.
   * **`Predicate<Beverage>`**: використано у методі `FilterBeverage` через `beverages.FindAll(predicate)` для фільтрації напоїв за ціною.

2. **Реалізація подій (`events`)**:
   * У класі `Order` реалізовано події `OrderPaid` (спрацьовує у `ProcessPayment` після успішної оплати) та `OrderRefunded` (спрацьовує у `Refund` після повернення коштів).
   * У класі `CoffeeKiosk` реалізовано події `OrderCompleted` (спрацьовує у `ProcessOrder` після завершення замовлення) та `KioskOutOfIngredients` (спрацьовує при нестачі інгредієнтів на складі перед переведенням кіоску у стан `OutOfIngredients`).
   * У `CoffeeKioskApp` виконано підписку (`+=`) на всі події з виведенням сповіщень через `Notify`, а також коректну відписку (`-=`) при виході з меню замовлення.

3. **Успадкування, абстрактний клас та інтерфейси (збереження архітектури попередніх частин)**:
   * Абстрактний клас `Beverage` реалізує `IRecipePreparable`, `ICloneable`, `IComparable<Beverage>` і є базовим для 5 видів напоїв.
  
## Структура Unit-тестів та функціонального тестування

* **Unit-тестування (MSTest, `TestProject1`)**:
  * Перевіряється збереження коректної роботи всіх методів  класів (`Beverage`, `Order`, `CoffeeKiosk`, `CoffeeNetwork`, `IngredientStock`, `Customer`), включно з методами, у які додано виклики подій (`ProcessPayment`, `Refund`, `ProcessOrder`), та граничними випадками.
* **Функціональне тестування (`CoffeeKioskApp`)**:
  * Перевіряється робота фільтрації напоїв через `Predicate<Beverage>`, спрацювання подій `OrderPaid`, `OrderRefunded`, `OrderCompleted` та `KioskOutOfIngredients` під час роботи з консольного меню, а також підрахунок добової виручки кіоску й мережі.
