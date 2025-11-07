PhoneBook Project (PhoneBook App) :
A complete contact management application with features to create, edit, delete, search, and store contact images directly inside the database.
The project is built with ASP.NET Core MVC, Entity Framework Core, and SQLite, and fully supports the Persian language.


Features :
Contact Management (CRUD),
Add new contact,
Edit existing contact,
Delete contact with confirmation,
View detailed contact information,
Advanced Search


Search contacts based on:
Name,
Mobile number,
Birthdate range,
Combined search across all fields (except image)


Date Handling (Persian ↔ Gregorian):
Dates are stored in the database as Gregorian,
Dates are displayed in the UI using PersianCalendar as Jalali,
Birthdate range search works with accurate conversion from Jalali to Gregorian


Data Validation:
Name : Required,
Mobile Number : Required :
  Must be 11 digits and valid
  Unique (both in the application and the database) ,
Birthdate : Optional,
Stored as DateTime


Contact Image Management :
Images are stored as byte[] inside the SQLite database,
No file path or physical storage is used,
Optional: images can be stored in a separate table if needed



Quick Start :
git clone https://github.com/sajadcheraghali/phonebook-app,
cd phonebook-app,
dotnet restore,
dotnet ef database update,
dotnet run
