namespace SportInMe.Logic.Media;

public enum LegacyImageSize
{
    AvatarTiny,
    AvatarSmall,
    AvatarMedium,
    AvatarLarge,
    PhotoPreview,
    PhotoMedium,
    GallaryImage,
    PhotoLarge
}

public static class LegacyImageSizeExtensions
{
    public static (int Width, int Height) GetMaxSize(this LegacyImageSize size) => size switch
    {
        LegacyImageSize.AvatarTiny => (18, 18),
        LegacyImageSize.AvatarSmall => (32, 32),
        LegacyImageSize.AvatarMedium => (64, 64),
        LegacyImageSize.AvatarLarge => (200, 200),
        LegacyImageSize.PhotoPreview => (100, 100),
        LegacyImageSize.PhotoMedium => (640, 480),
        LegacyImageSize.GallaryImage => (940, 300),
        LegacyImageSize.PhotoLarge => (1024, 768),
        _ => (1024, 768)
    };

    public static bool TryParse(string? value, out LegacyImageSize size)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            size = LegacyImageSize.PhotoMedium;
            return true;
        }

        return Enum.TryParse(value, ignoreCase: true, out size);
    }
}
