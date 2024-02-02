using Newtonsoft.Json;
using RestSharp;
using WBApiWorker.Classes;

namespace WBApiWorker
{
    public class WBFunctions
    {
        public static List<WBOrder> GetWBOrders(string token, DateTime lastDate)
        {
            var client = new RestClient("https://statistics-api.wildberries.ru/");
            var request = new RestRequest("api/v1/supplier/orders", Method.Get);
            request.AddHeader("Authorization", token);
            request.AddQueryParameter("dateFrom", lastDate.ToString("yyyy-MM-ddTHH:mm:ss"));
            request.AddQueryParameter("flag", "0");
            try
            {
                var Exec = client.Execute(request);
                if (Exec.StatusCode!=System.Net.HttpStatusCode.OK)
                {
                    throw new Exception(Exec.ErrorMessage);
                }
                var queryContent = Exec.Content;
                if (queryContent != null)
                {
                    var myOrders = JsonConvert.DeserializeObject<List<WBOrder>>(queryContent);
                    return myOrders;
                }
                else
                {
                    throw new Exception("No Content");
                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }
    }
}