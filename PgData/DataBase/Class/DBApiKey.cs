using Core.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PgData.DataBase.Class
{
    public class DBApiKey
    {
        public long Id { get; set; }
        public APITypes APITypeId { get; set; }
        public long ChatId { get; set; }
        public string Value { get; set; }
        public long ShopId { get; set; }
    }
}
