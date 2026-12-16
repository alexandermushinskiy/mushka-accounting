namespace Mushka.Domain.Catalog.Products;

public enum ProductType
{
    // Носки
    Socks = 1,
    // Гольфы
    KneeHighs = 2,
    // Чулки
    Stockings = 3,
    // Упаковка (коробки, пакеты, банки, наклейки)
    Packaging = 4,
    // Вспомогательные (открытки, визитки, сувениры): не продаются отдельно, но могут лежать в упаковке
    Auxiliary = 101
}
