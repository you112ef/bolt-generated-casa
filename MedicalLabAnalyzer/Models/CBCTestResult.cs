using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class CBCTestResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CBCTestResultId { get; set; }

        [Required]
        [Display(Name = "معرّف الفحص")]
        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        // Red Blood Cells
        [Display(Name = "RBC - عدد كريات الدم الحمراء (M/μL)")]
        public double? RBC { get; set; }

        [Display(Name = "Hemoglobin - الهيموجلوبين (g/dL)")]
        public double? Hemoglobin { get; set; }

        [Display(Name = "Hematocrit - الهيماتوكريت (%)")]
        public double? Hematocrit { get; set; }

        [Display(Name = "MCV - متوسط حجم الكريات الحمراء (fL)")]
        public double? MCV { get; set; }

        [Display(Name = "MCH - متوسط محتوى الهيموجلوبين في الكريات الحمراء (pg)")]
        public double? MCH { get; set; }

        [Display(Name = "MCHC - متوسط تركيز الهيموجلوبين في الكريات الحمراء (g/dL)")]
        public double? MCHC { get; set; }

        [Display(Name = "RDW - توزيع عرض الكريات الحمراء (%)")]
        public double? RDW { get; set; }

        [Display(Name = "RDW-CV - توزيع عرض الكريات الحمراء (%)")]
        public double? RDW_CV { get; set; }

        [Display(Name = "RDW-SD - توزيع عرض الكريات الحمراء (fL)")]
        public double? RDW_SD { get; set; }

        // White Blood Cells
        [Display(Name = "WBC - عدد كريات الدم البيضاء (K/μL)")]
        public double? WBC { get; set; }

        [Display(Name = "Neutrophils - العدلات (%)")]
        public double? Neutrophils { get; set; }

        [Display(Name = "Lymphocytes - اللمفاويات (%)")]
        public double? Lymphocytes { get; set; }

        [Display(Name = "Monocytes - الوحيدات (%)")]
        public double? Monocytes { get; set; }

        [Display(Name = "Eosinophils - الحمضيات (%)")]
        public double? Eosinophils { get; set; }

        [Display(Name = "Basophils - القاعدية (%)")]
        public double? Basophils { get; set; }

        [Display(Name = "Neutrophils_Abs - العدلات المطلقة (K/μL)")]
        public double? Neutrophils_Abs { get; set; }

        [Display(Name = "Lymphocytes_Abs - اللمفاويات المطلقة (K/μL)")]
        public double? Lymphocytes_Abs { get; set; }

        [Display(Name = "Monocytes_Abs - الوحيدات المطلقة (K/μL)")]
        public double? Monocytes_Abs { get; set; }

        [Display(Name = "Eosinophils_Abs - الحمضيات المطلقة (K/μL)")]
        public double? Eosinophils_Abs { get; set; }

        [Display(Name = "Basophils_Abs - القاعدية المطلقة (K/μL)")]
        public double? Basophils_Abs { get; set; }

        // Platelets
        [Display(Name = "Platelets - الصفائح (K/μL)")]
        public double? Platelets { get; set; }

        [Display(Name = "MPV - متوسط حجم الصفائح (fL)")]
        public double? MPV { get; set; }

        [Display(Name = "PDW - توزيع عرض الصفائح (%)")]
        public double? PDW { get; set; }

        [Display(Name = "PCT - حجم الصفائح (%)")]
        public double? PCT { get; set; }

        [Display(Name = "P-LCR - نسبة الصفائح الكبيرة (%)")]
        public double? P_LCR { get; set; }

        // RBC Morphology
        [Display(Name = "Anisocytosis - اختلاف الحجم")]
        public string? Anisocytosis { get; set; }

        [Display(Name = "Poikilocytosis - اختلاف الشكل")]
        public string? Poikilocytosis { get; set; }

        [Display(Name = "Target Cells - الخلايا المستهدفة")]
        public string? TargetCells { get; set; }

        [Display(Name = "Schistocytes - الخلايا المنشقة")]
        public string? Schistocytes { get; set; }

        [Display(Name = "Sickle Cells - الخلايا المنجلية")]
        public string? SickleCells { get; set; }

        [Display(Name = "Howell-Jolly Bodies - أجسام جولي")]
        public string? HowellJollyBodies { get; set; }

        [Display(Name = "Nucleated RBCs - كريات دم حمراء نواة")]
        public string? NucleatedRBCs { get; set; }

        // WBC Morphology
        [Display(Name = "Toxic Granulation - التسمم الحبيبي")]
        public string? ToxicGranulation { get; set; }

        [Display(Name = "Dohle Bodies - أجسام دولي")]
        public string? DohleBodies { get; set; }

        [Display(Name = "Vacuoles - الفراغات")]
        public string? Vacuoles { get; set; }

        [Display(Name = "Atypical Lymphocytes - لمفاويات غير نمطية")]
        public string? AtypicalLymphocytes { get; set; }

        [Display(Name = "Blasts - الخلايا الأولية")]
        public string? Blasts { get; set; }

        [Display(Name = "Metamyelocytes - الخلايا المتعاقبة")]
        public string? Metamyelocytes { get; set; }

        [Display(Name = "Myelocytes - الخلايا النخاعية")]
        public string? Myelocytes { get; set; }

        [Display(Name = "Promyelocytes - الخلايا ما قبل النخاعية")]
        public string? Promyelocytes { get; set; }

        [Display(Name = "Platelet Morphology - شكل الصفائح")]
        public string? PlateletMorphology { get; set; }

        [Display(Name = "RBC Aggregation - تجمع كريات الدم الحمراء")]
        public string? RBC_Aggregation { get; set; }

        [Display(Name = "RBC Rouleaux - تجمع كريات الدم الحمراء")]
        public string? RBC_Rouleaux { get; set; }

        [Display(Name = "RBC Agglutination - تجمع كريات الدم الحمراء")]
        public string? RBC_Agglutination { get; set; }

        [Display(Name = "RBC Fragmentation - تفتت كريات الدم الحمراء")]
        public string? RBC_Fragmentation { get; set; }

        [Display(Name = "RBC Inclusions - شملات كريات الدم الحمراء")]
        public string? RBC_Inclusions { get; set; }

        [Display(Name = "RBC Nuclei - نوى كريات الدم الحمراء")]
        public string? RBC_Nuclei { get; set; }

        [Display(Name = "RBC Precursors - مسببات كريات الدم الحمراء")]
        public string? RBC_Precursors { get; set; }

        [Display(Name = "WBC Precursors - مسببات كريات الدم البيضاء")]
        public string? WBC_Precursors { get; set; }

        [Display(Name = "Platelet Precursors - مسببات الصفائح")]
        public string? Platelet_Precursors { get; set; }

        [Display(Name = "Other Findings - ملاحظات أخرى")]
        [StringLength(1000)]
        public string? OtherFindings { get; set; }

        [Display(Name = "Interpretation - التفسير")]
        [StringLength(1000)]
        public string? Interpretation { get; set; }

        [Display(Name = "Recommendations - التوصيات")]
        [StringLength(1000)]
        public string? Recommendations { get; set; }

        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; } = DateTime.Now;

        [Display(Name = "Technician")]
        public string? Technician { get; set; }

        [Display(Name = "Verified By")]
        public string? VerifiedBy { get; set; }

        [Display(Name = "Verification Date")]
        public DateTime? VerificationDate { get; set; }

        [Display(Name = "AI Analysis Score")]
        public double? AIAnalysisScore { get; set; }

        [Display(Name = "Processing Time (ms)")]
        public long ProcessingTime { get; set; }
    }
}
