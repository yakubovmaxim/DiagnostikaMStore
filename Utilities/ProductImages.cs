using DiagnostikaMStore.Models;

namespace DiagnostikaMStore.Utilities;

internal static class ProductImages
{
    public static string? Resolve(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Image))
        {
            return null;
        }

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "Products", product.Image),
            Path.Combine(Environment.CurrentDirectory, "Assets", "Products", product.Image),
            product.Image
        };

        return candidates.FirstOrDefault(File.Exists);
    }

    public static Image? Load(Product product)
    {
        var path = Resolve(product);
        return LoadPath(path);
    }

    public static Image? Load(string fileName)
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "Products", fileName),
            Path.Combine(Environment.CurrentDirectory, "Assets", "Products", fileName)
        };

        return LoadPath(candidates.FirstOrDefault(File.Exists));
    }

    private static Image? LoadPath(string? path)
    {
        if (path is null)
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
