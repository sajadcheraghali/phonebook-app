using Microsoft.EntityFrameworkCore;
using PhoneBookApp.Data;
using PhoneBookApp.Models;
using PhoneBookApp.Utilities;

namespace PhoneBookApp.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------- Search ----------------------
        public async Task<IEnumerable<Contact>> SearchContactsAsync(Contact searchModel)
        {
            var query = _context.Contacts.Include(c => c.Image).AsQueryable();

            if (!string.IsNullOrEmpty(searchModel.Name))
                query = query.Where(c => c.Name.Contains(searchModel.Name));

            if (!string.IsNullOrEmpty(searchModel.Mobile))
                query = query.Where(c => c.Mobile.Contains(searchModel.Mobile));

            // تاریخ شمسی — تبدیل به میلادی
            if (!string.IsNullOrEmpty(searchModel.BirthDateFromPersian))
            {
                if (PersianDateConverter.TryParse(searchModel.BirthDateFromPersian, out var dateFrom))
                    query = query.Where(c => c.BirthDate >= dateFrom);
            }

            if (!string.IsNullOrEmpty(searchModel.BirthDateToPersian))
            {
                if (PersianDateConverter.TryParse(searchModel.BirthDateToPersian, out var dateTo))
                    query = query.Where(c => c.BirthDate <= dateTo);
            }

            return await query.ToListAsync();
        }

        // ---------------------- Create ----------------------
        public async Task<bool> CreateContactAsync(Contact contact, IFormFile? imageFile)
        {
            // تبدیل تاریخ شمسی
            if (!string.IsNullOrEmpty(contact.BirthDatePersian))
            {
                if (PersianDateConverter.TryParse(contact.BirthDatePersian, out var date))
                    contact.BirthDate = date;
            }

            // جلوگیری از شماره تکراری
            if (await _context.Contacts.AnyAsync(c => c.Mobile == contact.Mobile))
                throw new InvalidOperationException("این شماره قبلاً ثبت شده است");

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            // ذخیره عکس
            if (imageFile != null)
            {
                await SaveImage(contact.Id, imageFile);
            }

            return true;
        }

        // ---------------------- Get By Id ----------------------
        public async Task<Contact?> GetContactByIdAsync(int id)
        {
            return await _context.Contacts
                .Include(c => c.Image)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // ---------------------- Update ----------------------
        public async Task<bool> UpdateContactAsync(Contact contact, IFormFile? imageFile)
        {
            // تبدیل تاریخ شمسی
            if (!string.IsNullOrEmpty(contact.BirthDatePersian))
            {
                if (PersianDateConverter.TryParse(contact.BirthDatePersian, out var date))
                    contact.BirthDate = date;
            }

            // جلوگیری از شماره تکراری
            if (await _context.Contacts.AnyAsync(c => c.Mobile == contact.Mobile && c.Id != contact.Id))
                throw new InvalidOperationException("این شماره قبلاً ثبت شده است");

            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();

            // ذخیره تصویر
            if (imageFile != null)
            {
                await SaveImage(contact.Id, imageFile);
            }

            return true;
        }

        // ---------------------- Delete ----------------------
        public async Task<bool> DeleteContactAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------------------- Get Image ----------------------
        public async Task<ContactImage?> GetContactImageAsync(int id)
        {
            return await _context.ContactImages
                .FirstOrDefaultAsync(i => i.ContactId == id);
        }

        // ---------------------- Save Image Helper ----------------------
        private async Task SaveImage(int contactId, IFormFile file)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var image = await _context.ContactImages.FirstOrDefaultAsync(x => x.ContactId == contactId);

            if (image == null)
            {
                image = new ContactImage
                {
                    ContactId = contactId,
                    ImageData = ms.ToArray(),
                    ContentType = file.ContentType
                };
                _context.ContactImages.Add(image);
            }
            else
            {
                image.ImageData = ms.ToArray();
                image.ContentType = file.ContentType;
            }

            await _context.SaveChangesAsync();
        }
    }
}
