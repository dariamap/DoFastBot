using System;

namespace PgData.DataBase.Class
{
    public class DBUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public long ChatId { get; set; }
    }
}
