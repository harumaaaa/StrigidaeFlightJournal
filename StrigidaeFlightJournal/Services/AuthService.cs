using System.Linq;
using StrigidaeFlightJournal.Data;
using StrigidaeFlightJournal.Models;

namespace StrigidaeFlightJournal.Services
{
    public class AuthService
    {
        /// <summary>
        /// Регистрация нового пилота.
        /// Возвращает true, если успешно, иначе false и текст ошибки в errorMessage.
        /// </summary>
        public bool Register(string login, string password, string fullName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName))
            {
                errorMessage = "Все поля должны быть заполнены.";
                return false;
            }

            using (var db = new AppDbContext())
            {
                // Проверяем, нет ли уже такого логина
                var existing = db.Pilots.FirstOrDefault(p => p.Login == login);
                if (existing != null)
                {
                    errorMessage = "Пилот с таким логином уже существует.";
                    return false;
                }

                var pilot = new Pilot
                {
                    Login = login,
                    PasswordHash = password, // для простоты без шифрования
                    FullName = fullName
                };

                db.Pilots.Add(pilot);
                db.SaveChanges();
            }

            return true;
        }

        /// <summary>
        /// Попытка входа.
        /// Возвращает найденного пилота или null.
        /// </summary>
        public Pilot? Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            using (var db = new AppDbContext())
            {
                return db.Pilots.FirstOrDefault(p =>
                    p.Login == login && p.PasswordHash == password);
            }
        }
    }
}
