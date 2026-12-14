using System.ComponentModel.DataAnnotations;

namespace CampusLostFound.Models;

public class CreateItemViewModel
{
    [Display(Name = "İlan Başlığı")]
    [Required(ErrorMessage = "Lütfen kısa ve anlaşılır bir başlık girin.")]
    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "İlan Türü")]
    [Required(ErrorMessage = "Lütfen ilan türünü seçin.")]
    public ItemType? Type { get; set; }

    [Display(Name = "Kategori")]
    [Required(ErrorMessage = "Lütfen bir kategori seçin.")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Kampüs Konumu")]
    [Required(ErrorMessage = "Lütfen kampüs konumunu seçin.")]
    public string CampusLocation { get; set; } = string.Empty;

    [Display(Name = "Tarih")]
    [Required(ErrorMessage = "Lütfen eşyanın kaybolduğu veya bulunduğu tarihi girin.")]
    [DataType(DataType.Date)]
    public DateTime? ItemDate { get; set; } = DateTime.Today;

    [Display(Name = "Açıklama")]
    [Required(ErrorMessage = "Lütfen eşyayı tanımlayan kısa bir açıklama yazın.")]
    [StringLength(600, ErrorMessage = "Açıklama en fazla 600 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Gizli Doğrulama Sorusu")]
    [Required(ErrorMessage = "Sahiplik doğrulaması için bir soru belirleyin.")]
    [StringLength(200, ErrorMessage = "Doğrulama sorusu en fazla 200 karakter olabilir.")]
    public string VerificationQuestion { get; set; } = string.Empty;

    public IReadOnlyList<string> Categories { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> CampusLocations { get; set; } = Array.Empty<string>();

    public bool IsSubmitted { get; set; }
    public Item? PreviewItem { get; set; }
}
