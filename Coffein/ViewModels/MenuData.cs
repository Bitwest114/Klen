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
        // Чаї та десерти за меню «Шамі».
        new("Чай заварний", "Чай", 49, "tea-brewed"),
        new("Чай малина-порічка", "Чай", 80, "tea-raspberry-currant"),
        new("Чай імбир-лимон", "Чай", 80, "tea-ginger-lemon"),
        new("Чай обліпиха-апельсин", "Чай", 80, "tea-sea-buckthorn"),
        new("Чай манго-маракуйя", "Чай", 80, "tea-mango-passion"),
        new("Снікерс", "Десерти", 120, "dessert-snickers"),
        new("Наполеон", "Десерти", 120, "dessert-napoleon"),
        new("Чізкейк", "Десерти", 120, "dessert-cheesecake"),
    };
}
