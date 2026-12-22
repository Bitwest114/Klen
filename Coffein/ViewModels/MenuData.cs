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
        new("М'ятний чай", "Чай", 65, "mint-tea"),
        new("Чорний чай", "Чай", 60, ""),
        new("Чизкейк", "Десерти", 110, "cheesecake"),
        new("Брауні", "Десерти", 95, "brownie")
    };
}
