using Core.Classes;
using DoFastBot.Classes;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PgData.DataBase;
using PgData.DataBase.Class;
using System;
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
            if (await CalendarButtons(callbackQuery))
                return true;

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
                case "GetOrders":
                    return await GetOrdersCalendar(callbackQuery);
                default:
                    break;
            }
            return true;
        }
        public static async Task<bool> GetOrdersCalendar(CallbackQuery callbackQuery)
        {
            ButtonCallback buttonCallback = JsonConvert.DeserializeObject<ButtonCallback>(callbackQuery.Data);

            var newCalendar=MainFunctions.GenerateCalendarKeyboard(DateTime.Now.Year, DateTime.Now.Month, buttonCallback.ID);
            await client.EditMessageReplyMarkupAsync(callbackQuery.Message.Chat.Id, callbackQuery.Message.MessageId, newCalendar);
            return true;
        }

            public static async Task<bool> CalendarButtons(CallbackQuery callbackQuery)
        {
            var callbackData = callbackQuery.Data;
            var chatId = callbackQuery.Message.Chat.Id;
            var messageId = callbackQuery.Message.MessageId;

            if (callbackData.StartsWith("PREV_") || callbackData.StartsWith("NEXT_"))
            {
                // Extract year and month from the callback data
                var parts = callbackData.Split('_');
                var year = int.Parse(parts[1]);
                var month = int.Parse(parts[2]);
                var shopId = long.Parse(parts[3]);

                // Adjust month and year for previous or next month
                if (callbackData.StartsWith("PREV_"))
                {
                    month--;
                    if (month < 1)
                    {
                        month = 12;
                        year--;
                    }
                }
                else if (callbackData.StartsWith("NEXT_"))
                {
                    month++;
                    if (month > 12)
                    {
                        month = 1;
                        year++;
                    }
                }
                // Generate a new calendar keyboard for the adjusted month and year
                var newCalendar = MainFunctions.GenerateCalendarKeyboard(year, month,shopId);

                // Edit the message with the new calendar
                //await client.EditMessageTextAsync(chatId, messageId, $"Месяц:{month} Год: {year}");
                await client.EditMessageReplyMarkupAsync(chatId, messageId, newCalendar);
                return true;
            }
            else if (callbackData.StartsWith("SELECT_"))
            {
                try
                {
                    var parts = callbackData.Split('_');
                    var year = int.Parse(parts[1]);
                    var month = int.Parse(parts[2]);
                    var day = int.Parse(parts[3]);
                    var shopId = long.Parse(parts[4]);
                    var selectedDate = new DateTime(year, month, day);
                    var msg = await client.EditMessageReplyMarkupAsync(chatId: chatId, messageId: messageId, replyMarkup: (InlineKeyboardMarkup)null);
                    await client.EditMessageTextAsync(chatId, messageId, "Загрузка заказов за " + selectedDate.ToString("dd.MM.yyyy") + "...");

                    await MainFunctions.SendOreders(chatId, selectedDate, shopId);
                    await client.EditMessageTextAsync(chatId, messageId, "Заказы за " + selectedDate.ToString("dd.MM.yyyy") + " выгружены");
                }
                catch (Exception ex)
                {
                    await client.EditMessageTextAsync(chatId, messageId, "Ошибка выгрузки заказов");
                }
                return true;
            }
            return false;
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
