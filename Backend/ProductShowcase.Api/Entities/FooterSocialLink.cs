using System.ComponentModel.DataAnnotations;

namespace ProductShowcase.Api.Entities;

/// <summary>
/// Footer sağ bölümündeki dinamik sosyal medya hesapları (her hesap için bağımsız logo/yazı boyutu ve kadraj meta verisi).
/// </summary>
public class FooterSocialLink
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string? Label { get; set; }

    [MaxLength(500)]
    public string? Url { get; set; }

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    /// <summary>
    /// İlk geçişte eski statik FontAwesome / SVG ikonlarını korumak için kullanılır.
    /// Admin özel logo seçtiğinde veya logoyu kaldırdığında temizlenir.
    /// </summary>
    [MaxLength(1500)]
    public string? IconHtml { get; set; }

    /// <summary>
    /// Tahribatsız (Non-Destructive) görsel düzenleme meta verisi (JSON: fitMode, rotation, flipX, flipY, offsetX, offsetY, zoom).
    /// </summary>
    [MaxLength(1000)]
    public string? MediaTransformJson { get; set; }

    [Range(12, 80)]
    public int LogoSizePx { get; set; } = 18;

    [Range(10, 32)]
    public int FontSizePx { get; set; } = 13;

    public int DisplayOrder { get; set; } = 0;

    public bool IsVisible { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
