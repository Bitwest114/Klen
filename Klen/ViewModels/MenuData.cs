namespace Klen.ViewModels;

public static class MenuData
{
    public static readonly List<Product> Items = new()
    {
        // Ціни кави з меню Klen.
        new("Еспресо", "Кава", 50, "espresso"),
        new("Допіо", "Кава", 60, "doppio"),
        new("Американо", "Кава", 50, "americano"),
        new("Американо з молоком", "Кава", 55, ""),
        new("Капучино", "Кава", 70, "cappuccino"),
        new("Раф", "Кава", 75, "raf"),
        new("Флет вайт", "Кава", 75, "flat-white"),
        new("Лате", "Кава", 70, "latte"),
        new("Айс-лате", "Кава", 70, "iced-latte"),
        new("Бамблбі", "Кава", 70, ""),
        new("Глясе", "Кава", 80, "glace"),
        new("М'ятний чай", "Чай", 65, "mint-tea"),
        new("Чорний чай", "Чай", 60, "black-tea"),
        new("Чизкейк", "Десерти", 110, "cheesecake"),
        new("Брауні", "Десерти", 95, "brownie")
    };
}
