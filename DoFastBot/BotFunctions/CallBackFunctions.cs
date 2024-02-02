using Core.Classes;
using DoFastBot.Classes;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PgData.DataBase;
using PgData.DataBase.Class;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace DoFastBot.BotFunctions
{
    public static class CallBackFunctions
    {

        private static TelegramBotPro client;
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
            var dbMessage = new DBMessage()
            {
                TelegramId = msg.MessageId,
                ChatId = msg.Chat.Id,
                MessageTypeId = MessageType.RequestAnaliticApiKey,
                Text = msg.Text
            };
            DataAccess.InsertMessage(dbMessage);
            return true;
        }
    }
}
