using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspnetCoreMvcFull.Models.Entities
{
  public enum ApplicantStatus
  {
    [Display(Name = "Beklemede")]
    Pending = 0,

    [Display(Name = "Onaylandı")]
    Approved = 1,

    [Display(Name = "Reddedildi")]
    Rejected = 2
  }

  public class Applicant
  {
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Ad")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Soyad")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(11)]
    [Display(Name = "T.C. Kimlik No")]
    public string IdentityNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(15)]
    [Display(Name = "Telefon")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "CV Dosyası")]
    public string? CvFilePath { get; set; }

    [Display(Name = "CV Dosya Adı")]
    public string? CvFileName { get; set; }

    [Display(Name = "Durum")]
    public ApplicantStatus Status { get; set; } = ApplicantStatus.Pending;

    [StringLength(1000)]
    [Display(Name = "Notlar")]
    public string? Notes { get; set; }

    [Display(Name = "Başvuru Tarihi")]
    public DateTime ApplicationDate { get; set; } = DateTime.Now;

    [Display(Name = "Durum Güncelleme Tarihi")]
    public DateTime? StatusUpdateDate { get; set; }

    // Foreign Key
    [Required]
    public int JobApplicationId { get; set; }

    // Navigation Property
    [ForeignKey("JobApplicationId")]
    public virtual JobApplication JobApplication { get; set; } = null!;

    [NotMapped]
    [Display(Name = "Ad Soyad")]
    public string FullName => $"{FirstName} {LastName}";
  }
}
