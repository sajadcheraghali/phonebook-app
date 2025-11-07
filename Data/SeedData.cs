using PhoneBookApp.Models;
using PhoneBookApp.Utilities;

namespace PhoneBookApp.Data
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext context)
        {
            // بررسی وجود داده
            if (context.Contacts.Any())
            {
                return; // دیتابیس قبلاً سید شده
            }

            var contacts = new List<Contact>
            {
                new Contact
                {
                    Name = "علی محمدی",
                    Mobile = "09123456789",
                    BirthDate = PersianDateConverter.ToGregorianDate("1370/02/15")
                },
                new Contact
                {
                    Name = "فاطمه احمدی",
                    Mobile = "09129876543",
                    BirthDate = PersianDateConverter.ToGregorianDate("1365/09/20")
                },
                new Contact
                {
                    Name = "محمد رضایی",
                    Mobile = "09351234567",
                    BirthDate = null
                },
                new Contact
                {
                    Name = "زهرا کریمی",
                    Mobile = "09157654321",
                    BirthDate = PersianDateConverter.ToGregorianDate("1375/11/10")
                },
                new Contact
                {
                    Name = "رضا حسینی",
                    Mobile = "09011223344",
                    BirthDate = PersianDateConverter.ToGregorianDate("1368/07/03")
                },
                new Contact
                {
                    Name = "سارا جعفری",
                    Mobile = "09101112233",
                    BirthDate = PersianDateConverter.ToGregorianDate("1372/06/25")
                },
                new Contact
                {
                    Name = "امیر کاظمی",
                    Mobile = "09399887766",
                    BirthDate = PersianDateConverter.ToGregorianDate("1366/04/18")
                },
                new Contact
                {
                    Name = "نازنین سبحانی",
                    Mobile = "09151234567",
                    BirthDate = null
                },
                new Contact
                {
                    Name = "حمید نوروزی",
                    Mobile = "09163459876",
                    BirthDate = PersianDateConverter.ToGregorianDate("1369/08/22")
                },
                new Contact
                {
                    Name = "مریم موسوی",
                    Mobile = "09177889900",
                    BirthDate = PersianDateConverter.ToGregorianDate("1374/03/08")
                }
            };

            await context.Contacts.AddRangeAsync(contacts);
            await context.SaveChangesAsync();

            // اضافه کردن تصاویر نمونه
            await AddSampleImages(context, contacts);
        }

        private static async Task AddSampleImages(ApplicationDbContext context, List<Contact> contacts)
        {
            try
            {
                // ایجاد یک تصویر نمونه ساده (یک پیکسل شفاف)
                var sampleImageData = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");
                
                var contactImages = new List<ContactImage>
                {
                    new ContactImage
                    {
                        ContactId = contacts[0].Id,
                        ImageData = sampleImageData,
                        ContentType = "image/png",
                        FileName = "sample1.png"
                    },
                    new ContactImage
                    {
                        ContactId = contacts[1].Id,
                        ImageData = sampleImageData,
                        ContentType = "image/png",
                        FileName = "sample2.png"
                    },
                    new ContactImage
                    {
                        ContactId = contacts[4].Id,
                        ImageData = sampleImageData,
                        ContentType = "image/png",
                        FileName = "sample3.png"
                    },
                    new ContactImage
                    {
                        ContactId = contacts[6].Id,
                        ImageData = sampleImageData,
                        ContentType = "image/png",
                        FileName = "sample4.png"
                    }
                };

                await context.ContactImages.AddRangeAsync(contactImages);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // اگر اضافه کردن تصاویر با خطا مواجه شد، برنامه ادامه پیدا کند
                Console.WriteLine($"Error adding sample images: {ex.Message}");
            }
        }
    }
}