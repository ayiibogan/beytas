using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.Models.Entities
{
  public class JobApplication
  {
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Son Başvuru Tarihi")]
    public DateTime ApplicationDeadline { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Oluşturma Tarihi")]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? UpdatedDate { get; set; }

    // Navigation Property
    public virtual ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();
  }
}
