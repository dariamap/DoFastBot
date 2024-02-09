using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PgData.DataBase.Class
{
    public class DBShop
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public long UserID { get; set; }
        public long IsDeleted { get; set; }
    }
}
