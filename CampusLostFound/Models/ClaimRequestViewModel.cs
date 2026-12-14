using System.ComponentModel.DataAnnotations;

namespace CampusLostFound.Models;

public class ClaimRequestViewModel
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Lütfen adınızı ve soyadınızı girin.")]
    [StringLength(80, ErrorMessage = "Ad soyad en fazla 80 karakter olabilir.")]
    public string ClaimantName { get; set; } = string.Empty;

    [Display(Name = "Kampüs E-posta veya Telefon")]
    [Required(ErrorMessage = "Size ulaşabilmemiz için iletişim bilgisi girin.")]
    [StringLength(100, ErrorMessage = "İletişim bilgisi en fazla 100 karakter olabilir.")]
    public string ContactInfo { get; set; } = string.Empty;

    [Display(Name = "Doğrulama Sorusu Yanıtı")]
    [Required(ErrorMessage = "Lütfen sahiplik doğrulama sorusunu yanıtlayın.")]
    [StringLength(300, ErrorMessage = "Yanıt en fazla 300 karakter olabilir.")]
    public string VerificationAnswer { get; set; } = string.Empty;

    [Display(Name = "Ek Açıklama (İsteğe Bağlı)")]
    [StringLength(500, ErrorMessage = "Ek açıklama en fazla 500 karakter olabilir.")]
    public string? AdditionalNote { get; set; }
}
