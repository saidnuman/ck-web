using System.ComponentModel.DataAnnotations;

namespace ProductShowcase.Api.DTOs;

public record PageSnapshotSummaryDto(
    int Id,
    string PageKey,
    string PageTitle,
    int? CategoryId,
    string? CategorySlug,
    bool IsPublished,
    string? Summary,
    DateTime CreatedAt
);

public record PageSnapshotDetailDto(
    int Id,
    string PageKey,
    string PageTitle,
    int? CategoryId,
    string? CategorySlug,
    bool IsPublished,
    string SnapshotJson,
    string? Summary,
    DateTime CreatedAt
);

public class CreatePageSnapshotRequest
{
    [Required]
    [MaxLength(120)]
    public string PageKey { get; set; } = "index.html";

    [Required]
    [MaxLength(150)]
    public string PageTitle { get; set; } = "Ana Sayfa";

    public int? CategoryId { get; set; }

    [MaxLength(120)]
    public string? CategorySlug { get; set; }

    public bool IsPublished { get; set; } = true;

    [Required]
    public string SnapshotJson { get; set; } = "[]";

    [MaxLength(250)]
    public string? Summary { get; set; }
}

public record FooterSocialLinkDto(
    int Id,
    string? Label,
    string? Url,
    string? LogoUrl,
    string? IconHtml,
    string? MediaTransformJson,
    int LogoSizePx,
    int FontSizePx,
    int DisplayOrder,
    bool IsVisible,
    DateTime UpdatedAt
);

public class CreateFooterSocialLinkRequest
{
    [MaxLength(120)]
    public string? Label { get; set; }

    [MaxLength(500)]
    public string? Url { get; set; }

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    [MaxLength(1000)]
    public string? MediaTransformJson { get; set; }

    [Range(12, 80, ErrorMessage = "Logo boyutu 12px ile 80px arasında olmalıdır.")]
    public int? LogoSizePx { get; set; }

    [Range(10, 32, ErrorMessage = "Yazı boyutu 10px ile 32px arasında olmalıdır.")]
    public int? FontSizePx { get; set; }

    public bool? IsVisible { get; set; }
}

public class UpdateFooterSocialLinkRequest
{
    [MaxLength(120)]
    public string? Label { get; set; }

    [MaxLength(500)]
    public string? Url { get; set; }

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    public bool? ClearLogo { get; set; }

    [MaxLength(1000)]
    public string? MediaTransformJson { get; set; }

    [Range(12, 80, ErrorMessage = "Logo boyutu 12px ile 80px arasında olmalıdır.")]
    public int? LogoSizePx { get; set; }

    [Range(10, 32, ErrorMessage = "Yazı boyutu 10px ile 32px arasında olmalıdır.")]
    public int? FontSizePx { get; set; }

    public bool? IsVisible { get; set; }

    public IFormFile? LogoFile { get; set; }
}

public class ReorderFooterSocialLinksRequest
{
    [Required]
    public List<int> OrderedIds { get; set; } = [];
}

public class UpdateFooterSocialLinkVisibilityRequest
{
    public bool IsVisible { get; set; }
}

public record SiteSettingDto(
    string? LogoUrl,
    int LogoZoomPercent,
    string? HeaderBannerText,
    string? FooterText,
    bool HomeIsPublished,
    DateTime UpdatedAt,
    IReadOnlyList<FooterSocialLinkDto> FooterSocialLinks
);

public class UpdateSiteSettingRequest
{
    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    [Range(20, 200, ErrorMessage = "Logo boyutu %20 ile %200 arasında olmalıdır.")]
    public int? LogoZoomPercent { get; set; }

    [MaxLength(500)]
    public string? HeaderBannerText { get; set; }

    [MaxLength(2000)]
    public string? FooterText { get; set; }

    public bool? HomeIsPublished { get; set; }

    public IFormFile? LogoFile { get; set; }
}
