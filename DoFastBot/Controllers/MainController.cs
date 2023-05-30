using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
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
        public async Task Post([FromBody] Update update)
        {
            var message = update.Message;
            try
            {

                if (message.Text == "/start")
                {
                    SendMsg(message.Chat.Id);
                }
            }
            catch (Exception ex)
            {

            }
        }
      
        private async void SendMsg(long chatId)
        {
            TelegramBotClient client = new TelegramBotClient(token);
            await client.SendTextMessageAsync(chatId, "*Авторизация в систему*\n\nВведите логин своей учетной записи "+chatId.ToString(), null,ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { Selective = true }); ;
        }
    }
}
