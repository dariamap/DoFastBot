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
                case "/getOrders":
                    SendOreders(msg);
                    break;
                default:
                    return true;
            }
            return true;
        }
        public static void GenerateWelcomeMessage(Message msg, bool isExistUser)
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

        public static void SendOreders(Message msg)
        {
            string token = "eyJhbGciOiJFUzI1NiIsImtpZCI6IjIwMjMxMjI1djEiLCJ0eXAiOiJKV1QifQ.eyJlbnQiOjEsImV4cCI6MTcyMjExOTMzNCwiaWQiOiI0N2FlMTg5MS1iOTk3LTQ1MGQtYjliNC1jY2JkNDYzZjU4NDEiLCJpaWQiOjExMjk2NzA2LCJvaWQiOjY4OTc1MSwicyI6MTA3Mzc0MTg1Niwic2lkIjoiNWQxODg3OGMtYzA0MS00YzBhLTkwZDktMzdlN2E1MjBmZTEyIiwidCI6ZmFsc2UsInVpZCI6MTEyOTY3MDZ9.cq24uityXcXTVjjLVg9xvq5egq5xhGFaC2ilXousU-pWk08RIumO190TpeTwyyLNAbsX8Vc7mPCoqr2tCe518Q";
            var lastDate = DateTime.Now.AddDays(-1);
            List<WBOrder> wBOrders = WBFunctions.GetWBOrders(token, lastDate);
            foreach (WBOrder bOrder in wBOrders)
            {
                if (bOrder == null) continue;

                client.SendTextMessageAsync(msg.Chat.Id, JsonConvert.SerializeObject(bOrder), null, ParseMode.Markdown, replyMarkup: new ForceReplyMarkup { Selective = true });
            }
        }

        /*public static bool CheckReplyMessageText(Message msg)
        {
            switch (msg.ReplyToMessage.Text)
            {
                case "/start":

                    bool isExistUser = DataAccess.checkUser(msg.Chat.Id);
                    if (!isExistUser)
                    {
                        var usr = DataFunctions.castUserToDB(msg.From, msg.Chat.Id);
                        DataAccess.insertUser(usr);
                    }
                    GenerateWelcomeMsg(msg, isExistUser);
                    break;
                case "/getOrders":
                    SendOreders(msg);
                    break;
                default:
                    return true;
            }

            return true;
        }*/

    }
}
