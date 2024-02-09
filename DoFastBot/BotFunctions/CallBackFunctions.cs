using Core.Classes;
using DoFastBot.Classes;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PgData.DataBase;
using PgData.DataBase.Class;
using System.Collections.Generic;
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
                case "Edit":
                    return await EditButton(callbackQuery);
                case "EditName":
                    return await EditShopName(callbackQuery);
                case "EditKey":
                    return await EditAPIKeyButton(callbackQuery);
                default: break;
                    
            }
            return true;
        }

        public static async Task<bool> CreateButton(CallbackQuery callbackQuery)
        {
            var msg=await client.SendTextMessageAsync(callbackQuery.Message.Chat.Id, "*Регистрация магазина*\n\nВведите API-Key статистики",null, Telegram.Bot.Types.Enums.ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { InputFieldPlaceholder="Вставьте API-Key аналитики", Selective = true }); ;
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
        public static async Task<bool> EditButton(CallbackQuery callbackQuery)
        {
            ButtonCallback buttonCallback = JsonConvert.DeserializeObject<ButtonCallback>(callbackQuery.Data);

            List<List<InlineKeyboardButton>> rowList = new List<List<InlineKeyboardButton>>();

            List<InlineKeyboardButton> keyboardButtonsRow = new List<InlineKeyboardButton>();
            var button = new InlineKeyboardButton("Изменить название");
            var Data = JsonConvert.SerializeObject(new ButtonCallback { Action = "EditName", ID=buttonCallback.ID });
            button.CallbackData = Data;
            keyboardButtonsRow.Add(button);
            rowList.Add(keyboardButtonsRow);

            keyboardButtonsRow = new List<InlineKeyboardButton>();
            button = new InlineKeyboardButton("Задать новый API-Key");
            Data = JsonConvert.SerializeObject(new ButtonCallback { Action = "EditKey", ID = buttonCallback.ID });
            button.CallbackData = Data;
            keyboardButtonsRow.Add(button);
            rowList.Add(keyboardButtonsRow);
            var keyboard = new InlineKeyboardMarkup(rowList);


            client.EditMessageReplyMarkupAsync(callbackQuery.Message.Chat.Id, callbackQuery.Message.MessageId,
                         replyMarkup: keyboard);
            return true;
        }
        public static async Task<bool> EditShopName(CallbackQuery callbackQuery)
        {
            
            var msg = await client.SendTextMessageAsync(callbackQuery.Message.Chat.Id, "*Новое название*\n\nВведите новое название (максимум 10 символов)", null,
                Telegram.Bot.Types.Enums.ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { InputFieldPlaceholder = "Новое название", Selective = true }); ;
            var dbMessage = new DBMessage()
            {
                TelegramId = msg.MessageId,
                ChatId = msg.Chat.Id,
                MessageTypeId = MessageType.EditShopName,
                Text = msg.Text,
                AdditionalInfo= callbackQuery.Data
            };
            DataAccess.InsertMessage(dbMessage);
            return true;
        }
        public static async Task<bool> EditAPIKeyButton(CallbackQuery callbackQuery)
        {
            var msg = await client.SendTextMessageAsync(callbackQuery.Message.Chat.Id, "*Изменение API-Key*\n\nВведите новый API-Key статистики",
                null, Telegram.Bot.Types.Enums.ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { InputFieldPlaceholder = "Вставьте API-Key аналитики", Selective = true }); ;
            var dbMessage = new DBMessage()
            {
                TelegramId = msg.MessageId,
                ChatId = msg.Chat.Id,
                MessageTypeId = MessageType.RequestAnaliticApiKey,
                Text = msg.Text,
                AdditionalInfo = callbackQuery.Data
            };
            DataAccess.InsertMessage(dbMessage);
            return true;
        }
    }
}
