using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBApiWorker
{
    public static class WBHelper
    {
        public static string GenerateImgUrl(int nmId, string photoSize= "c246x328", int photoNumber=1, string format="jpg")
            
        {
            if (nmId < 0)
            {
                throw new ArgumentException("Invalid nmId value");
            }


            photoSize = photoSize ?? "big"; //"c246x328";
            photoNumber = photoNumber > 0 ? photoNumber : 1;
            format = format ?? "webp"; //"jpg";
            var vol= int.Parse(nmId.ToString().Substring(0, nmId.ToString().Length - 5));
            var part = int.Parse(nmId.ToString().Substring(0, nmId.ToString().Length - 3));
            string host = GetHost(vol);
            return $"https:{host}/vol{vol}/part{part}/{nmId}/images/{photoSize}/{photoNumber}.{format}";
        }




        public static string GetHost(int id)
        {
            var urlParts = new (int[] range, string url)[]
            {
            (new int[] {0, 143}, "//basket-01.wbbasket.ru"),
            (new int[] {144, 287}, "//basket-02.wbbasket.ru"),
            (new int[] {288, 431}, "//basket-03.wbbasket.ru"),
            (new int[] {432, 719}, "//basket-04.wbbasket.ru"),
            (new int[] {720, 1007}, "//basket-05.wbbasket.ru"),
            (new int[] {1008, 1061}, "//basket-06.wbbasket.ru"),
            (new int[] {1062, 1115}, "//basket-07.wbbasket.ru"),
            (new int[] {1116, 1169}, "//basket-08.wbbasket.ru"),
            (new int[] {1170, 1313}, "//basket-09.wbbasket.ru"),
            (new int[] {1314, 1601}, "//basket-10.wbbasket.ru"),
            (new int[] {1602, 1655}, "//basket-11.wbbasket.ru"),
            (new int[] {1656, 1919}, "//basket-12.wbbasket.ru"),
            (new int[] {1920, 2045}, "//basket-13.wbbasket.ru"),
            (new int[] {2046, int.MaxValue}, "//basket-14.wbbasket.ru")
            };

            var selectedPart = urlParts.First(part => id >= part.range[0] && id <= part.range[1]);

            return selectedPart.url;
        }
       
    }
}
