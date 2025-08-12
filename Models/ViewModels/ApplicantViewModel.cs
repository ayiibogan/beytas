using AspnetCoreMvcFull.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.Models.ViewModels
{
  public class ApplicantViewModel
  {
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string IdentityNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? CvFileName { get; set; }
    public string? CvFilePath { get; set; }
    public ApplicantStatus Status { get; set; }
    public string StatusText => Status switch
    {
      ApplicantStatus.Pending => "Beklemede",
      ApplicantStatus.Approved => "Onaylandı",
      ApplicantStatus.Rejected => "Reddedildi",
      _ => "Bilinmiyor"
    };
    public string? Notes { get; set; }
    public DateTime ApplicationDate { get; set; }
    public DateTime? StatusUpdateDate { get; set; }
    public int JobApplicationId { get; set; }
    public string JobApplicationTitle { get; set; } = string.Empty;
    public bool HasCvFile => !string.IsNullOrEmpty(CvFilePath);
  }

  public class ApplicantCreateViewModel
  {
    [Required(ErrorMessage = "Ad zorunludur")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "T.C. Kimlik No zorunludur")]
    [StringLength(11, MinimumLength = 11)]
    public string IdentityNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur")]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    public IFormFile? CvFile { get; set; }

    [Required]
    public int JobApplicationId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
  }

  public class ApplicantFilterViewModel
  {
    public int? JobApplicationId { get; set; }
    public ApplicantStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
  }
}
