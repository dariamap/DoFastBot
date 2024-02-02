using DoFastBot.Classes;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace DoFastBot.BotFunctions
{
    public static class CallBackFunctions
    {

        public static TelegramBotPro client;
        private static string token { get; set; } = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("BotSetting")["BotToken"];
        static CallBackFunctions()
        {
            client = new TelegramBotPro(token);
        }
        public static async Task<bool> CallBackExecute(CallbackQuery callbackQuery)
        {
            ButtonCallback buttonCallback = JsonConvert.DeserializeObject<ButtonCallback>(callbackQuery.Data);
            switch (buttonCallback.Action)
            {
                case "Create":
                    return await CreateButton(callbackQuery);
                    break;
                default: break;
                    
            }
            return true;
        }

        public static async Task<bool> CreateButton(CallbackQuery callbackQuery)
        {
            var msg=await client.SendTextMessageAsync(callbackQuery.Message.Chat.Id, "*Регистрация магазина*\n\nВведите API-Key вашей статистики",null, Telegram.Bot.Types.Enums.ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { InputFieldPlaceholder="Вставьте API-Key аналитики", Selective = true }); ;
            return true;
        }
    }
}
