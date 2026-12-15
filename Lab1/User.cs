using System;
using System.Text.Json.Serialization;

namespace Lab1
{
    /// <summary>
    /// Модель пользователя. Именно в таком виде объект сохраняется в users.json.
    /// </summary>
    public class User
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = "";
        public string Faculty { get; set; } = "";
        public string Email { get; set; } = "";
        public bool Subscribe { get; set; }

        /// <summary>
        /// Возраст рассчитывается автоматически из даты рождения.
        /// В файл не пишется (JsonIgnore).
        /// </summary>
        [JsonIgnore]
        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}