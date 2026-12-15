using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Lab1
{
    /// <summary>
    /// "Серверная" (локальная) часть: чтение/запись users.json,
    /// проверка учётных данных, регистрация, обновление профиля.
    /// </summary>
    public static class UserRepository
    {
        // Файл лежит рядом с exe: bin\Debug\net8.0-windows\users.json
        private static readonly string FilePath =
            Path.Combine(AppContext.BaseDirectory, "users.json");

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            // чтобы русские буквы в файле выглядели нормально, а не \u0410\u0411...
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static string StoragePath => FilePath;

        public static List<User> LoadAll()
        {
            if (!File.Exists(FilePath))
                return new List<User>();

            string json = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<User>();

            try
            {
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch (JsonException)
            {
                // файл повреждён — считаем, что данных нет
                return new List<User>();
            }
        }

        public static void SaveAll(List<User> users)
        {
            string json = JsonSerializer.Serialize(users, JsonOptions);
            File.WriteAllText(FilePath, json);
        }

        public static bool LoginExists(string login)
        {
            return LoadAll().Any(u =>
                string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Проверка логина/пароля по users.json. null — если не найден.</summary>
        public static User Authorize(string login, string password)
        {
            return LoadAll().FirstOrDefault(u =>
                string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }

        public static void Register(User user)
        {
            var users = LoadAll();
            users.Add(user);
            SaveAll(users);
        }

        public static void Update(User user)
        {
            var users = LoadAll();
            int index = users.FindIndex(u =>
                string.Equals(u.Login, user.Login, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                users[index] = user;
                SaveAll(users);
            }
        }
    }
}