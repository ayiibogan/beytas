using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.Models.ViewModels
{
  public class JobApplicationViewModel
  {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ApplicationDeadline { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ApprovedApplications { get; set; }
  }

  public class JobApplicationCreateViewModel
  {
    [Required(ErrorMessage = "Başlık zorunludur")]
    [StringLength(200)]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur")]
    [StringLength(2000)]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Son başvuru tarihi zorunludur")]
    [Display(Name = "Son Başvuru Tarihi")]
    [DataType(DataType.DateTime)]
    public DateTime ApplicationDeadline { get; set; } = DateTime.Now.AddMonths(1);

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
  }
}
