using DoFastBot.BotFunctions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace DoFastBot.Controllers
{
    [ApiController]
    [Route("api/bot")]
    public class MainController : Controller
    {
        private static string token { get; set; } = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("BotSetting")["BotToken"];
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Update update)
        {
            try
            {
                var ret = MainFunctions.recUpdate(update);
                return Ok();
            }
            catch (Exception ex)
            {
                var errorResponse = new { message = ex.Message };
                return new ObjectResult(errorResponse)
                {
                    StatusCode = 200
                };
            }
        }
      
        private async void SendMsg(long chatId)
        {
            var client = new RestClient("https://statistics-api.wildberries.ru/");
            var request = new RestRequest("api/v1/supplier/orders", Method.Get);
            request.AddHeader("Authorization", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJhY2Nlc3NJRCI6ImU3NTA1Mjc0LTEyOTItNGI4MS1hMGZhLTkyMDVkMmJkM2YwZSJ9.axDwBYkyH8bGjUF1RT-2CuutcTcRm7dixNrQ7DcUc9Q");
            request.AddQueryParameter("dateFrom", "2023-05-30T00:59:59");
            request.AddQueryParameter("flag", "0");
            try
            {
                var queryContent = client.Execute(request).Content;

                TelegramBotClient clientBot = new TelegramBotClient(token); 
                await clientBot.SendTextMessageAsync(chatId, queryContent.Substring(1,300), null, ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { Selective = true }); 
            }
            catch (Exception ex)
            {


            }
        }
    }
}
