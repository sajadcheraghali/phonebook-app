using PhoneBookApp.Models;

namespace PhoneBookApp.Services
{
    public interface IContactService
    {
        Task<IEnumerable<Contact>> SearchContactsAsync(Contact searchModel);
        Task<bool> CreateContactAsync(Contact contact, IFormFile? imageFile);
        Task<Contact?> GetContactByIdAsync(int id);
        Task<bool> UpdateContactAsync(Contact contact, IFormFile? imageFile);
        Task<bool> DeleteContactAsync(int id);
        Task<ContactImage?> GetContactImageAsync(int id);
    }
}
