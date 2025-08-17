using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class ExamFile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FileId { get; set; }

        [Required]
        [Display(Name = "معرّف الفحص")]
        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "اسم الملف")]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "نوع الملف")]
        public string FileType { get; set; } = string.Empty; // Image, Video, Document

        [Required]
        [StringLength(50)]
        [Display(Name = "امتداد الملف")]
        public string FileExtension { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "مسار الملف")]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [Display(Name = "حجم الملف (بايت)")]
        public long FileSize { get; set; }

        [Display(Name = "نوع المحتوى")]
        [StringLength(100)]
        public string? ContentType { get; set; }

        [Display(Name = "الوصف")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "تاريخ التحميل")]
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        [Display(Name = "معرف المستخدم")]
        public int? UserId { get; set; }

        [Display(Name = "معالج")]
        public bool Processed { get; set; } = false;

        [Display(Name = "نتائج المعالجة")]
        [StringLength(2000)]
        public string? ProcessingResults { get; set; }
    }
}
