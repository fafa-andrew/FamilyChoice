using Domain.Entities.Products;

namespace Application.Features.Products;

public static class CategoryIconResolver
{
    public const string DefaultIconPath = "~/images/products/sack.svg";

    public static string PathFor(Category category) => category switch
    {
        Category.FishAndMeat => "~/images/products/fish.svg",
        Category.Vegetables => "~/images/products/leaf.svg",
        Category.GrainsAndNuts => "~/images/products/sack.svg",
        Category.Staples => "~/images/products/yam.svg",
        Category.Spices => "~/images/products/spice.svg",
        Category.Oils => "~/images/products/bottle.svg",
        _ => DefaultIconPath
    };
}
