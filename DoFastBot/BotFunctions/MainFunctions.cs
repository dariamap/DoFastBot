using Microsoft.VisualBasic;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using PgData.DataBase;
using System.Collections.Generic;
using Telegram.Bot.Types.ReplyMarkups;
using Newtonsoft.Json;
using DoFastBot.Classes;
using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Newtonsoft.Json.Linq;
using WBApiWorker.Classes;
using WBApiWorker;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PgData.DataBase.Class;
using Core.Classes;
using System.IO;
using System.Net.Http;
using System.Data.SqlTypes;
using System.Globalization;

namespace DoFastBot.BotFunctions
{
    public static class MainFunctions
    {
        public static TelegramBotPro client;
        private static string token { get; set; } = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("BotSetting")["BotToken"];
        static MainFunctions()
        {
            client = new TelegramBotPro(token);
        }
            
        public static async Task<bool> Update(Update update)
        {
            if (update == null) return true;
            switch (update.Type)
            {
                case UpdateType.Message:
                    return await RecieveMessage(update.Message);
                case UpdateType.CallbackQuery:
                    return await CallBackFunctions.CallBackExecute(update.CallbackQuery);
                default: 
                    return true;
            }
        }
        public static async Task<bool> RecieveMessage(Message msg)
        {
            if (msg.Text.LastIndexOf("/") == -1) //не команда, а обычное сообщение
            {
                return GetTextMessage(msg);
            }
            switch (msg.Text)
            {
                case "/start":

                    bool isExistUser= DataAccess.CheckUser(msg.Chat.Id);
                    if (!isExistUser)
                    {
                        var usr = DataFunctions.CastUserToDB(msg.From, msg.Chat.Id);
                        DataAccess.InsertUser(usr);
                    }
                    GenerateWelcomeMessage(msg, isExistUser);
                    break;
                case "/getorders":
                    await GetOrdersFirst(msg);
                    //SendOreders(msg);
                    break;
                default:
                    return true;
            }
            return true;
        }
        public static async Task<bool> GetOrdersFirst(Message msg)
        {
            string msgText = $"{msg.From.FirstName}, по какому кабинету прислать заказы?";
            List<List<InlineKeyboardButton>> rowList = new List<List<InlineKeyboardButton>>();

            var shops = DataAccess.GetShopsByChatId(msg.Chat.Id);
            if (shops.Count < 2)
            {
                await MakeCalendar(msg, -1);
            }
            else
            {
                foreach (var shop in shops)
                {
                    List<InlineKeyboardButton> keyboardButtonsRow = new List<InlineKeyboardButton>();
                    var buttonEdit = new InlineKeyboardButton(char.ConvertFromUtf32(0x270F) + " " + shop.Name);
                    var editData = JsonConvert.SerializeObject(new ButtonCallback { Action = "GetOrders", ID = shop.ID });
                    buttonEdit.CallbackData = editData;
                    keyboardButtonsRow.Add(buttonEdit);
                    rowList.Add(keyboardButtonsRow);
                }
                List<InlineKeyboardButton> keyboardButtonsRow1 = new List<InlineKeyboardButton>();
                var buttonCreate = new InlineKeyboardButton("По всем");
                var createData = JsonConvert.SerializeObject(new ButtonCallback { Action = "GetOrders", ID=-1 });
                buttonCreate.CallbackData = createData;
                keyboardButtonsRow1.Add(buttonCreate);
                rowList.Add(keyboardButtonsRow1);
                var keyboard = new InlineKeyboardMarkup(rowList);
                var msgSend = await client.SendTextMessageAsync(msg.Chat.Id, msgText, replyMarkup: keyboard);
            }
            return true;
        }
        public static void GenerateWelcomeMessage(Message msg, bool isExistUser)
        {
            if (DataAccess.GetShopsByChatId(msg.Chat.Id).Count == 0)
            {
                string msgText = $"Добро пожаловать, {msg.From.FirstName}!";
                List<List<InlineKeyboardButton>> rowList = new List<List<InlineKeyboardButton>>();
                List<InlineKeyboardButton> keyboardButtonsRow1 = new List<InlineKeyboardButton>();
                var buttonCreate = new InlineKeyboardButton(char.ConvertFromUtf32(0x2705) + "Добавить кабинет");
                var createData = JsonConvert.SerializeObject(new ButtonCallback { Action = "Create" });
                buttonCreate.CallbackData = createData;
                keyboardButtonsRow1.Add(buttonCreate);
                rowList.Add(keyboardButtonsRow1);
                var keyboard = new InlineKeyboardMarkup(rowList);
                var msgSend = client.SendTextMessageAsync(msg.Chat.Id, msgText, replyMarkup: keyboard);
            }
            else
            {
                string msgText = $"{msg.From.FirstName}, что будем делать?";
                List<List<InlineKeyboardButton>> rowList = new List<List<InlineKeyboardButton>>();

                var shops = DataAccess.GetShopsByChatId(msg.Chat.Id);
                foreach ( var shop in shops )
                {
                    List<InlineKeyboardButton> keyboardButtonsRow = new List<InlineKeyboardButton>();
                    var buttonEdit = new InlineKeyboardButton(char.ConvertFromUtf32(0x270F) + " Изменить "+shop.Name);
                    var editData = JsonConvert.SerializeObject(new ButtonCallback { Action = "Edit", ID=shop.ID });
                    buttonEdit.CallbackData = editData;
                    keyboardButtonsRow.Add(buttonEdit);
                    rowList.Add(keyboardButtonsRow);
                }
                List<InlineKeyboardButton> keyboardButtonsRow1 = new List<InlineKeyboardButton>();
                var buttonCreate = new InlineKeyboardButton(char.ConvertFromUtf32(0x2705) + " Добавить новый кабинет");
                var createData = JsonConvert.SerializeObject(new ButtonCallback { Action = "Create" });
                buttonCreate.CallbackData = createData;
                keyboardButtonsRow1.Add(buttonCreate);
                rowList.Add(keyboardButtonsRow1);
                var keyboard = new InlineKeyboardMarkup(rowList);
                var msgSend = client.SendTextMessageAsync(msg.Chat.Id, msgText, replyMarkup: keyboard);
            }
        }

        public static async Task<bool> MakeCalendar(Message msg, long shopId=-1)
        {
            var inlineKeyboard = GenerateCalendarKeyboard(DateTime.Now.Year,DateTime.Now.Month, shopId);
            await client.SendTextMessageAsync(msg.Chat.Id, "Выберите дату:", replyMarkup: inlineKeyboard);
            return true;
        }
        public static InlineKeyboardMarkup GenerateCalendarKeyboard(int year, int month, long shopId=-1)
        {
            var daysInMonth = DateTime.DaysInMonth(year, month);
            var firstDayOfMonth = new DateTime(year, month, 1).DayOfWeek;

            var keyboardInline = new List<List<InlineKeyboardButton>>();
            CultureInfo ci = new CultureInfo("ru-RU");
            var monthName = new DateTime(year, month, 1).ToString("MMM", ci);

            var infoRow = new List<InlineKeyboardButton>
                {   InlineKeyboardButton.WithCallbackData($"{monthName} {year}г.", "ignore")
                };
            keyboardInline.Add(infoRow);
            var daysOfWeekRow = new List<InlineKeyboardButton>
                {
                    InlineKeyboardButton.WithCallbackData("Пн", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Вт", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Ср", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Чт", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Пт", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Сб", "ignore"),
                    InlineKeyboardButton.WithCallbackData("Вс", "ignore")
                };
            keyboardInline.Add(daysOfWeekRow);

            var daysRow = new List<InlineKeyboardButton>();
            // Fill in the blanks for days before the first of the month
            for (int i = 1; i < (int)firstDayOfMonth; i++)
            {
                daysRow.Add(InlineKeyboardButton.WithCallbackData(" ", "ignore"));
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                daysRow.Add(InlineKeyboardButton.WithCallbackData(day.ToString(), $"SELECT_{year}_{month}_{day}_{shopId}"));
                if (((day + (int)firstDayOfMonth) % 7 == 1) || day == daysInMonth)
                {
                    if (day == daysInMonth)
                    {
                        while (daysRow.Count % 7 != 0)
                        {
                            daysRow.Add(InlineKeyboardButton.WithCallbackData(" ", "ignore"));
                        }
                    }
                    keyboardInline.Add(new List<InlineKeyboardButton>(daysRow));
                    
                    daysRow.Clear();
                }
            }

            var navigationRow = new List<InlineKeyboardButton>
                {
                    InlineKeyboardButton.WithCallbackData("<", $"PREV_{year}_{month}_{shopId}"),
                    InlineKeyboardButton.WithCallbackData(">", $"NEXT_{year}_{month}_{shopId}")
                };
            keyboardInline.Add(navigationRow);

            return new InlineKeyboardMarkup(keyboardInline);
        }

        public static async Task<bool> SendOreders(long chatId, DateTime selectedDate, long shopId=-1)
        {
            
            //string token = "eyJhbGciOiJFUzI1NiIsImtpZCI6IjIwMjMxMjI1djEiLCJ0eXAiOiJKV1QifQ.eyJlbnQiOjEsImV4cCI6MTcyMjExOTMzNCwiaWQiOiI0N2FlMTg5MS1iOTk3LTQ1MGQtYjliNC1jY2JkNDYzZjU4NDEiLCJpaWQiOjExMjk2NzA2LCJvaWQiOjY4OTc1MSwicyI6MTA3Mzc0MTg1Niwic2lkIjoiNWQxODg3OGMtYzA0MS00YzBhLTkwZDktMzdlN2E1MjBmZTEyIiwidCI6ZmFsc2UsInVpZCI6MTEyOTY3MDZ9.cq24uityXcXTVjjLVg9xvq5egq5xhGFaC2ilXousU-pWk08RIumO190TpeTwyyLNAbsX8Vc7mPCoqr2tCe518Q";
            var tokens= DataAccess.GetTokenByChatId(chatId, APITypes.Analitic, shopId);
            foreach (var dbToken in tokens)
            {
                token = dbToken.Value;
                if (token == "")
                {
                    client.SendTextMessageAsync(chatId, "Не удалось получить API-Key Аналитики");
                    return false;
                }
                var lastDate = selectedDate;
                List<WBOrder> wBOrders = WBFunctions.GetWBOrders(token, lastDate);
                foreach (WBOrder bOrder in wBOrders)
                {
                    
                    bool isSend = false;
                    if (bOrder == null) continue;
                    if (bOrder.ImageUrl != "")
                    {

                        try
                        {
                            var sentMsg = await client.SendPhotoAsync(chatId, InputFile.FromUri(bOrder.ImageUrl), caption: JsonConvert.SerializeObject(bOrder));
                            isSend = true;
                        }
                        catch
                        {
                            isSend = false;
                        }
                    }
                    if (!isSend)
                    {
                        client.SendTextMessageAsync(chatId, JsonConvert.SerializeObject(bOrder));
                    }
                }
            }
            return true;
        }

        public static bool GetTextMessage(Message msg)
        {
            DBMessage dBMessage = new DBMessage();
            if (msg.ReplyToMessage ==null)
            {
                dBMessage=DataAccess.GetLastMessage(msg.Chat.Id);
            }
            else
            {
                dBMessage=DataAccess.GetMessageById(msg.ReplyToMessage.MessageId);
            }
            if (dBMessage.Id==0||dBMessage.IsAnswered==1)
            {
                client.SendTextMessageAsync(msg.Chat.Id, "Повторите запрос");
                return false;
            }
            DoWorkWithTextMessage(msg, dBMessage);
            return true;
        }
        public static bool DoWorkWithTextMessage(Message msg, DBMessage lastMessage)
        {
            bool result = false;
            switch (lastMessage.MessageTypeId)
            {
                case Core.Classes.MessageType.RequestAnaliticApiKey:
                    result=SetAnaliticApiKey( msg,  lastMessage);
                    break;
                case Core.Classes.MessageType.EditShopName:
                    result = SetNewShopName(msg, lastMessage);
                    break;
                default:
                    break;
            }
            if (result)
            {
                SetMessageAnswered(lastMessage.Id);
            }
            return result;
        }
        public static bool SetMessageAnswered(long dbMsgId)
        {
            return DataAccess.SetMessageAnswered(dbMsgId); 
        }

        public static bool SetAnaliticApiKey(Message msg, DBMessage lastMessage)
        {
            if (msg.Text.IsJwt()==null) 
            {
                client.SendTextMessageAsync(msg.Chat.Id, "Формат API-Key не верен, попробуйте еще раз");
                return false;
            }
            DBApiKey dBApi = new DBApiKey { APITypeId = Core.Classes.APITypes.Analitic, ChatId = msg.Chat.Id, Value = msg.Text };
            if (lastMessage.AdditionalInfo != "")
            {
                ButtonCallback shopInfo = JsonConvert.DeserializeObject<ButtonCallback>(lastMessage.AdditionalInfo);
                dBApi.ShopId = shopInfo.ID;
            }
            
                
            var current = DataAccess.InsertOrUpdateApiKey(dBApi);
            if (current)
            {
                client.SendTextMessageAsync(msg.Chat.Id, "API-Key аналитики успешно установлен");
                return true;
            }
            
            return false;
        }
        public static bool SetNewShopName(Message msg, DBMessage lastMessage)
        {
            ButtonCallback shopInfo = JsonConvert.DeserializeObject<ButtonCallback>(lastMessage.AdditionalInfo);

            var current= DataAccess.UpdateShopName(msg.Text.Truncate(10), shopInfo.ID);

            if (current)
            {
                client.SendTextMessageAsync(msg.Chat.Id, $"Назавние {msg.Text.Truncate(10)} принято");
                return true;
            }
            return false;
        }


    }
}
