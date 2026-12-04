using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductShowcase.Api.Data;
using ProductShowcase.Api.DTOs;
using ProductShowcase.Api.Entities;
using ProductShowcase.Api.Services;

namespace ProductShowcase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiteSettingsController(
    ApplicationDbContext dbContext,
    IFileStorageService fileStorageService) : ControllerBase
{
    private const string DefaultKey = "default";
    private const int MinLogoSizePx = 12;
    private const int MaxLogoSizePx = 80;
    private const int DefaultLogoSizePx = 18;
    private const int MinFontSizePx = 10;
    private const int MaxFontSizePx = 32;
    private const int DefaultFontSizePx = 13;

    [HttpGet]
    public async Task<ActionResult<SiteSettingDto>> GetSettings(CancellationToken cancellationToken)
    {
        var setting = await dbContext.SiteSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Key == DefaultKey, cancellationToken);

        var visibleSocialLinks = await dbContext.FooterSocialLinks
            .AsNoTracking()
            .Where(f => f.IsVisible)
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .Select(f => MapSocialToDto(f))
            .ToListAsync(cancellationToken);

        if (setting is null)
        {
            return Ok(new SiteSettingDto(
                LogoUrl: "images/LOGO.png",
                LogoZoomPercent: 100,
                HeaderBannerText: null,
                FooterText: "Yenilikçi dijital çözümlerle geleceği inşa ediyoruz.\nSizlerle birlikte büyümeye ve üretmeye devam ediyoruz.",
                HomeIsPublished: true,
                UpdatedAt: DateTime.UtcNow,
                FooterSocialLinks: visibleSocialLinks));
        }

        return Ok(MapToDto(setting, visibleSocialLinks));
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<SiteSettingDto>> UpdateSettings(
        [FromForm] UpdateSiteSettingRequest request,
        CancellationToken cancellationToken)
    {
        var setting = await dbContext.SiteSettings
            .FirstOrDefaultAsync(s => s.Key == DefaultKey, cancellationToken);

        if (setting is null)
        {
            setting = new SiteSetting
            {
                Key = DefaultKey,
                LogoUrl = "images/LOGO.png",
                LogoZoomPercent = 100,
                HomeIsPublished = true
            };
            dbContext.SiteSettings.Add(setting);
        }

        string? oldUploadedLogo = null;
        if (request.LogoFile is not null && request.LogoFile.Length > 0)
        {
            var (newLogoUrl, _) = await fileStorageService.SaveMediaFileAsync(request.LogoFile, cancellationToken);
            if (!string.IsNullOrWhiteSpace(setting.LogoUrl) &&
                (setting.LogoUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase) ||
                 setting.LogoUrl.Contains("res.cloudinary.com/", StringComparison.OrdinalIgnoreCase)))
            {
                oldUploadedLogo = setting.LogoUrl;
            }
            setting.LogoUrl = newLogoUrl;
        }
        else if (request.LogoUrl is not null)
        {
            setting.LogoUrl = string.IsNullOrWhiteSpace(request.LogoUrl) ? null : request.LogoUrl.Trim();
        }

        if (request.LogoZoomPercent.HasValue)
        {
            if (request.LogoZoomPercent.Value < 20 || request.LogoZoomPercent.Value > 200)
            {
                throw new ArgumentException("Logo boyutu %20 ile %200 arasında olmalıdır.");
            }
            setting.LogoZoomPercent = request.LogoZoomPercent.Value;
        }

        // ASP.NET Core [FromForm] boş string'i null'a çevirebildiği için form alanının gönderilip gönderilmediğini doğrudan Request.Form ile kontrol et
        if (Request.HasFormContentType && Request.Form.ContainsKey("headerBannerText"))
        {
            var rawBanner = Request.Form["headerBannerText"].ToString();
            setting.HeaderBannerText = string.IsNullOrWhiteSpace(rawBanner) ? null : rawBanner.Trim();
        }
        else if (request.HeaderBannerText is not null)
        {
            setting.HeaderBannerText = string.IsNullOrWhiteSpace(request.HeaderBannerText) ? null : request.HeaderBannerText.Trim();
        }

        if (Request.HasFormContentType && Request.Form.ContainsKey("footerText"))
        {
            var rawFooter = Request.Form["footerText"].ToString();
            setting.FooterText = string.IsNullOrWhiteSpace(rawFooter) ? null : rawFooter.Trim();
        }
        else if (request.FooterText is not null)
        {
            setting.FooterText = string.IsNullOrWhiteSpace(request.FooterText) ? null : request.FooterText.Trim();
        }

        if (request.HomeIsPublished.HasValue)
        {
            setting.HomeIsPublished = request.HomeIsPublished.Value;
        }

        setting.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        if (oldUploadedLogo is not null)
        {
            fileStorageService.DeleteFileIfExists(oldUploadedLogo);
        }

        var visibleSocialLinks = await dbContext.FooterSocialLinks
            .AsNoTracking()
            .Where(f => f.IsVisible)
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .Select(f => MapSocialToDto(f))
            .ToListAsync(cancellationToken);

        return Ok(MapToDto(setting, visibleSocialLinks));
    }

    // =========================================================================
    // FOOTER SOSYAL MEDYA HESAPLARI YÖNETİMİ (ADMIN CRUD + SIRALAMA + GİZLEME)
    // =========================================================================

    [HttpGet("social-links")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<FooterSocialLinkDto>>> GetAllSocialLinks(CancellationToken cancellationToken)
    {
        var items = await dbContext.FooterSocialLinks
            .AsNoTracking()
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .Select(f => MapSocialToDto(f))
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("social-links")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FooterSocialLinkDto>> CreateSocialLink(
        [FromBody] CreateFooterSocialLinkRequest? request,
        CancellationToken cancellationToken)
    {
        var req = request ?? new CreateFooterSocialLinkRequest();
        var logoSize = ValidateSize(req.LogoSizePx ?? DefaultLogoSizePx, MinLogoSizePx, MaxLogoSizePx, "Logo boyutu");
        var fontSize = ValidateSize(req.FontSizePx ?? DefaultFontSizePx, MinFontSizePx, MaxFontSizePx, "Yazı boyutu");
        var cleanUrl = NormalizeAndValidateUrl(req.Url);
        var cleanTransform = NormalizeAndValidateTransformJson(req.MediaTransformJson);

        var maxOrder = await dbContext.FooterSocialLinks
            .Select(f => (int?)f.DisplayOrder)
            .MaxAsync(cancellationToken) ?? 0;

        var now = DateTime.UtcNow;
        var entity = new FooterSocialLink
        {
            Label = string.IsNullOrWhiteSpace(req.Label) ? null : req.Label.Trim(),
            Url = cleanUrl,
            LogoUrl = string.IsNullOrWhiteSpace(req.LogoUrl) ? null : req.LogoUrl.Trim(),
            IconHtml = null,
            MediaTransformJson = cleanTransform,
            LogoSizePx = logoSize,
            FontSizePx = fontSize,
            DisplayOrder = maxOrder + 10,
            IsVisible = req.IsVisible ?? true,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.FooterSocialLinks.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAllSocialLinks), new { id = entity.Id }, MapSocialToDto(entity));
    }

    [HttpPut("social-links/{id:int}")]
    [Authorize(Roles = "Admin")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FooterSocialLinkDto>> UpdateSocialLink(
        int id,
        [FromForm] UpdateFooterSocialLinkRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await dbContext.FooterSocialLinks
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound(new { message = "Sosyal medya hesabı bulunamadı." });
        }

        if (request.LogoSizePx.HasValue)
        {
            entity.LogoSizePx = ValidateSize(request.LogoSizePx.Value, MinLogoSizePx, MaxLogoSizePx, "Logo boyutu");
        }

        if (request.FontSizePx.HasValue)
        {
            entity.FontSizePx = ValidateSize(request.FontSizePx.Value, MinFontSizePx, MaxFontSizePx, "Yazı boyutu");
        }

        if (Request.HasFormContentType && Request.Form.ContainsKey("label"))
        {
            var rawLabel = Request.Form["label"].ToString();
            entity.Label = string.IsNullOrWhiteSpace(rawLabel) ? null : rawLabel.Trim();
        }
        else if (request.Label is not null)
        {
            entity.Label = string.IsNullOrWhiteSpace(request.Label) ? null : request.Label.Trim();
        }

        if (Request.HasFormContentType && Request.Form.ContainsKey("url"))
        {
            entity.Url = NormalizeAndValidateUrl(Request.Form["url"].ToString());
        }
        else if (request.Url is not null)
        {
            entity.Url = NormalizeAndValidateUrl(request.Url);
        }

        if (request.IsVisible.HasValue)
        {
            entity.IsVisible = request.IsVisible.Value;
        }

        if (request.LogoFile is not null && request.LogoFile.Length > 0)
        {
            var (newLogoUrl, mediaType) = await fileStorageService.SaveMediaFileAsync(request.LogoFile, cancellationToken);
            if (!string.Equals(mediaType, "image", StringComparison.OrdinalIgnoreCase))
            {
                fileStorageService.DeleteFileIfExists(newLogoUrl);
                throw new ArgumentException("Sosyal medya logosu için yalnızca görsel dosyaları yüklenebilir.");
            }
            entity.LogoUrl = newLogoUrl;
            entity.IconHtml = null;
        }
        else if (request.ClearLogo == true)
        {
            entity.LogoUrl = null;
            entity.IconHtml = null;
            entity.MediaTransformJson = null;
        }
        else if (Request.HasFormContentType && Request.Form.ContainsKey("logoUrl"))
        {
            var rawLogoUrl = Request.Form["logoUrl"].ToString().Trim();
            if (!string.IsNullOrWhiteSpace(rawLogoUrl))
            {
                entity.LogoUrl = rawLogoUrl;
                entity.IconHtml = null;
            }
        }
        else if (!string.IsNullOrWhiteSpace(request.LogoUrl))
        {
            entity.LogoUrl = request.LogoUrl.Trim();
            entity.IconHtml = null;
        }

        if (request.ClearLogo != true)
        {
            if (Request.HasFormContentType && Request.Form.ContainsKey("mediaTransformJson"))
            {
                entity.MediaTransformJson = NormalizeAndValidateTransformJson(Request.Form["mediaTransformJson"].ToString());
            }
            else if (request.MediaTransformJson is not null)
            {
                entity.MediaTransformJson = NormalizeAndValidateTransformJson(request.MediaTransformJson);
            }
        }

        entity.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(MapSocialToDto(entity));
    }

    [HttpPatch("social-links/{id:int}/visibility")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FooterSocialLinkDto>> UpdateSocialLinkVisibility(
        int id,
        [FromBody] UpdateFooterSocialLinkVisibilityRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await dbContext.FooterSocialLinks
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound(new { message = "Sosyal medya hesabı bulunamadı." });
        }

        entity.IsVisible = request.IsVisible;
        entity.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(MapSocialToDto(entity));
    }

    [HttpPost("social-links/reorder")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<FooterSocialLinkDto>>> ReorderSocialLinks(
        [FromBody] ReorderFooterSocialLinksRequest request,
        CancellationToken cancellationToken)
    {
        if (request.OrderedIds is null || request.OrderedIds.Count == 0)
        {
            throw new ArgumentException("Sıralama listesi boş olamaz.");
        }

        var allLinks = await dbContext.FooterSocialLinks
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .ToListAsync(cancellationToken);

        var byId = allLinks.ToDictionary(f => f.Id);
        var seen = new HashSet<int>();
        var order = 10;
        var now = DateTime.UtcNow;

        foreach (var id in request.OrderedIds)
        {
            if (byId.TryGetValue(id, out var item) && seen.Add(id))
            {
                item.DisplayOrder = order;
                item.UpdatedAt = now;
                order += 10;
            }
        }

        foreach (var remaining in allLinks.Where(f => !seen.Contains(f.Id)))
        {
            remaining.DisplayOrder = order;
            remaining.UpdatedAt = now;
            order += 10;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var orderedDtos = allLinks
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .Select(MapSocialToDto)
            .ToList();

        return Ok(orderedDtos);
    }

    [HttpDelete("social-links/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSocialLink(int id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.FooterSocialLinks
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound(new { message = "Sosyal medya hesabı bulunamadı." });
        }

        dbContext.FooterSocialLinks.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private static int ValidateSize(int value, int min, int max, string fieldName)
    {
        if (value < min || value > max)
        {
            throw new ArgumentException($"{fieldName} {min}px ile {max}px arasında olmalıdır.");
        }
        return value;
    }

    private static string? NormalizeAndValidateUrl(string? rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl)) return null;
        var trimmed = rawUrl.Trim();
        if (trimmed == "#") return null;

        if (trimmed.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Geçersiz bağlantı protokolü. Lütfen https:// veya http:// ile başlayan bir URL girin.");
        }

        if (trimmed.Length > 500)
        {
            throw new ArgumentException("Bağlantı adresi en fazla 500 karakter olabilir.");
        }

        return trimmed;
    }

    private static string? NormalizeAndValidateTransformJson(string? rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson)) return null;
        var trimmed = rawJson.Trim();
        if (trimmed.Length > 1000)
        {
            throw new ArgumentException("Görsel düzenleme verisi çok uzun.");
        }

        try
        {
            using var doc = JsonDocument.Parse(trimmed);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Geçersiz görsel düzenleme JSON formatı.");
            }
            return trimmed;
        }
        catch (JsonException)
        {
            throw new ArgumentException("Geçersiz görsel düzenleme JSON formatı.");
        }
    }

    private static FooterSocialLinkDto MapSocialToDto(FooterSocialLink f) => new(
        f.Id,
        f.Label,
        f.Url,
        f.LogoUrl,
        f.IconHtml,
        f.MediaTransformJson,
        Math.Clamp(f.LogoSizePx == 0 ? DefaultLogoSizePx : f.LogoSizePx, MinLogoSizePx, MaxLogoSizePx),
        Math.Clamp(f.FontSizePx == 0 ? DefaultFontSizePx : f.FontSizePx, MinFontSizePx, MaxFontSizePx),
        f.DisplayOrder,
        f.IsVisible,
        f.UpdatedAt);

    private static SiteSettingDto MapToDto(SiteSetting s, IReadOnlyList<FooterSocialLinkDto> footerSocialLinks) => new(
        s.LogoUrl,
        Math.Clamp(s.LogoZoomPercent == 0 ? 100 : s.LogoZoomPercent, 20, 200),
        s.HeaderBannerText,
        s.FooterText,
        s.HomeIsPublished,
        s.UpdatedAt,
        footerSocialLinks);
}
