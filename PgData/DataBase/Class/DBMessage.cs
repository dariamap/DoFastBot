using Core.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PgData.DataBase.Class
{
    public class DBMessage
    {
        public long Id { get; set; }
        public long ChatId { get; set; }
        public long TelegramId { get; set; }
        public MessageType MessageTypeId { get; set; }
        public string Text { get; set; }
        public string AdditionalInfo { get; set; }
        public int IsAnswered { get; set; }
    }
}
