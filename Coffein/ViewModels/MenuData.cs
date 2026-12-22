namespace Coffein.ViewModels;

public static class MenuData
{
    public static readonly List<Product> Items = new()
    {
        // Ціни кави з меню Coffein.
        new("Еспресо", "Кава", 50, "coffee-espresso"),
        new("Допіо", "Кава", 60, "coffee-doppio"),
        new("Американо", "Кава", 50, "coffee-americano"),
        new("Американо з молоком", "Кава", 55, "coffee-americano-milk"),
        new("Капучино", "Кава", 70, "coffee-cappuccino"),
        new("Раф", "Кава", 75, "coffee-raf"),
        new("Флет вайт", "Кава", 75, "coffee-flat-white"),
        new("Лате", "Кава", 70, "coffee-latte"),
        new("Айс-лате", "Кава", 70, "coffee-iced-latte"),
        new("Бамблбі", "Кава", 70, "coffee-bumblebee"),
        new("Глясе", "Кава", 80, "coffee-glace"),
        // Ціни чаю та десертів — навчальні приклади.
        new("Чорний чай", "Чай", 60, "tea-black"),
        new("Зелений чай", "Чай", 60, "tea-green"),
        new("М’ятний чай", "Чай", 65, "tea-mint"),
        new("Ромашковий чай", "Чай", 65, "tea-chamomile"),
        new("Жасминовий чай", "Чай", 70, "tea-jasmine"),
        new("Каркаде", "Чай", 65, "tea-hibiscus"),
        new("Імбирний з лемонграсом", "Чай", 75, "tea-ginger"),
        new("Чай з лимоном", "Чай", 70, "tea-lemon"),
        new("Чизкейк", "Десерти", 110, "dessert-cheesecake"),
        new("Брауні", "Десерти", 95, "dessert-brownie"),
        new("Тірамісу", "Десерти", 125, "dessert-tiramisu"),
        new("Шоколадний фондан", "Десерти", 120, "dessert-lava"),
        new("Морквяний торт", "Десерти", 105, "dessert-carrot"),
        new("Червоний оксамит", "Десерти", 115, "dessert-red-velvet"),
        new("Полуничний торт", "Десерти", 115, "dessert-strawberry"),
        new("Круасан", "Десерти", 70, "dessert-croissant"),
        new("Бельгійські вафлі", "Десерти", 110, "dessert-waffles"),
        new("Печиво з шоколадом", "Десерти", 55, "dessert-cookie"),
        // Натуральні чаї та десерти з меню «Шамі».
        new("Снікерс", "Десерти", 120, "dessert-snickers"),
        new("Наполеон", "Десерти", 120, "dessert-napoleon"),
        new("Чай малина-порічка", "Чай", 80, "tea-raspberry-currant"),
        new("Чай імбир-лимон", "Чай", 80, "tea-ginger-lemon"),
        new("Чай обліпиха-апельсин", "Чай", 80, "tea-sea-buckthorn"),
        new("Чай манго-маракуйя", "Чай", 80, "tea-mango-passion"),
    };
}
