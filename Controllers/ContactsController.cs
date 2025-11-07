using Microsoft.AspNetCore.Mvc;
using PhoneBookApp.Models;
using PhoneBookApp.Services;
using PhoneBookApp.Utilities;

namespace PhoneBookApp.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        // صفحه لیست و جستجو
        public async Task<IActionResult> Index(Contact searchModel)
        {
            var contacts = await _contactService.SearchContactsAsync(searchModel);
            
            // تبدیل تاریخ‌های میلادی به شمسی برای نمایش در لیست
            foreach (var contact in contacts)
            {
                contact.BirthDatePersian = PersianDateConverter.ToPersianDate(contact.BirthDate);
            }
            
            ViewBag.SearchModel = searchModel;
            return View(contacts);
        }

        // صفحه ایجاد مخاطب جدید
        public IActionResult Create()
        {
            return View();
        }

        // عملیات ایجاد مخاطب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact, IFormFile? imageFile)
        {
            try
            {
                // اعتبارسنجی تاریخ شمسی
                if (!string.IsNullOrEmpty(contact.BirthDatePersian) && 
                    !PersianDateConverter.IsValidPersianDate(contact.BirthDatePersian))
                {
                    ModelState.AddModelError("BirthDatePersian", "تاریخ تولد وارد شده معتبر نیست");
                }

                if (ModelState.IsValid)
                {
                    var result = await _contactService.CreateContactAsync(contact, imageFile);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "مخاطب با موفقیت ایجاد شد";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Mobile", ex.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "خطایی در ایجاد مخاطب رخ داد: " + ex.Message);
            }

            return View(contact);
        }

        // صفحه ویرایش مخاطب
        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _contactService.GetContactByIdAsync(id);
            if (contact == null)
            {
                return NotFound();
            }
            return View(contact);
        }

        // عملیات ویرایش مخاطب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact, IFormFile? imageFile)
        {
            if (id != contact.Id)
            {
                return NotFound();
            }

            try
            {
                // اعتبارسنجی تاریخ شمسی
                if (!string.IsNullOrEmpty(contact.BirthDatePersian) && 
                    !PersianDateConverter.IsValidPersianDate(contact.BirthDatePersian))
                {
                    ModelState.AddModelError("BirthDatePersian", "تاریخ تولد وارد شده معتبر نیست");
                }

                if (ModelState.IsValid)
                {
                    var result = await _contactService.UpdateContactAsync(contact, imageFile);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "مخاطب با موفقیت ویرایش شد";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Mobile", ex.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "خطایی در ویرایش مخاطب رخ داد: " + ex.Message);
            }

            return View(contact);
        }

        // عملیات حذف با تاییدیه
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _contactService.DeleteContactAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "مخاطب با موفقیت حذف شد";
                }
                else
                {
                    TempData["ErrorMessage"] = "مخاطب پیدا نشد";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "خطایی در حذف مخاطب رخ داد: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // نمایش تصویر
        public async Task<IActionResult> GetImage(int id)
        {
            var image = await _contactService.GetContactImageAsync(id);
            if (image == null)
            {
                return NotFound();
            }

            return File(image.ImageData, image.ContentType);
        }
    }
}