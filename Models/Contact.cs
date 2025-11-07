using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PhoneBookApp.Utilities;

namespace PhoneBookApp.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        // -------------------- فیلدهای اصلی --------------------
        [Required(ErrorMessage = "نام اجباری است")]
        [Display(Name = "نام")]
        public string Name { get; set; } = string.Empty;   // جلوگیری از CS8618

        [Required(ErrorMessage = "شماره همراه اجباری است")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره همراه باید 11 رقمی و با 09 شروع شود")]
        [Display(Name = "شماره همراه")]
        public string Mobile { get; set; } = string.Empty; // جلوگیری از CS8618

        [Display(Name = "تاریخ تولد")]
        [Column(TypeName = "date")]
        public DateTime? BirthDate { get; set; }

        // -------------------- تصویر --------------------
        public virtual ContactImage? Image { get; set; }


        // -------------------- فیلدهای جستجو (NotMapped) --------------------
        [NotMapped]
        [Display(Name = "تاریخ تولد از")]
        public string? BirthDateFromPersian { get; set; }

        [NotMapped]
        [Display(Name = "تاریخ تولد تا")]
        public string? BirthDateToPersian { get; set; }


        // -------------------- فیلد برای ورودی تاریخ شمسی --------------------
        [NotMapped]
        [Display(Name = "تاریخ تولد (شمسی)")]
        public string? BirthDatePersian { get; set; }


        // -------------------- خروجی تاریخ شمسی برای نمایش در ویو --------------------
        [NotMapped]
        public string PersianBirthDate =>
            BirthDate.HasValue
                ? PersianDateConverter.ToPersianDate(BirthDate.Value)
                : string.Empty;
    }
}
