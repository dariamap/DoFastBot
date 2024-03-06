using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBApiWorker.Classes
{
    public class WBOrder: Order
    {
        public DateTime date { get; set; }
        public DateTime lastChangeDate { get; set; }
        public string warehouseName { get; set; }
        public string countryName { get; set; }
        public string oblastOkrugName { get; set; }
        public string regionName { get; set; }
        public string supplierArticle { get; set; }
        public int nmId { get; set; }
        public string barcode { get; set; }
        public string category { get; set; }
        public string subject { get; set; }
        public string brand { get; set; }
        public string techSize { get; set; }
        public int incomeID { get; set; }
        public bool isSupply { get; set; }
        public bool isRealization { get; set; }
        public decimal totalPrice { get; set; }
        public decimal discountPercent { get; set; }
        public decimal spp { get; set; }
        public decimal finishedPrice { get; set; }
        public decimal priceWithDisc { get; set; }
        public bool isCancel { get; set; }
        public DateTime cancelDate { get; set; }
        public string orderType { get; set; }
        public string sticker { get; set; }
        public string gNumber { get; set; }
        public string srid { get; set; }
        public string ImageUrl { get; set; }
    }
}
