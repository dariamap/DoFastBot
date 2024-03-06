using Microsoft.Extensions.Configuration;
using Npgsql;
using Npgsql.NameTranslation;
using PgData.DataBase.Class;
using System;
using System.Collections.Generic;
using Telegram.Bot.Types;
using Core.Classes;
using System.Security.AccessControl;

namespace PgData.DataBase
{
    public static class DataAccess
    {
        public static PostgreDB pgDB;
        static DataAccess()
        {
        }
        public static void SetConnection(IConfiguration configuration)
        {
            pgDB = new PostgreDB(configuration);
        }
        public static bool CheckUser(long chatId)
        {
            var query = "SELECT count(1) FROM reports_obj.wbtg_users WHERE chat_id=@chat_id";
            long cnt = (long)pgDB.GetValue(query, new NpgsqlParameter("chat_id", chatId));
            if (cnt > 0)
            {
                return true;
            }
            return false;
        }
        public static bool InsertUser(DBUser user)
        {

            var query = @"INSERT INTO reports_obj.wbtg_users (username,first_name,last_name,registration_date,chat_id) 
                                            values (@username,@first_name,@last_name,@registration_date,@chat_id)";
            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("username", user.Username));
            par.Add(new NpgsqlParameter("first_name", user.FirstName));
            par.Add(new NpgsqlParameter("last_name", user.LastName));
            par.Add(new NpgsqlParameter("registration_date", DateTime.Now));
            par.Add(new NpgsqlParameter("chat_id", user.ChatId));
            var insState = pgDB.ExecuteNonQuery(query, par);
            return insState;
        }
        public static bool CheckOrInsUser(DBUser user)
        {
            if (CheckUser(user.ChatId))
                return true;
            return InsertUser(user);
        }

        public static bool InsertMessage(DBMessage msg)
        {

            var query = @"INSERT INTO reports_obj.wbtg_messages(chat_id,telegram_id,send_date,message_type_id,text,additional_info) 
                                            values (@chat_id,@telegram_id,@send_date,@message_type_id,@text,@additional_info)";
            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("chat_id", msg.ChatId));
            par.Add(new NpgsqlParameter("telegram_id", msg.TelegramId));
            par.Add(new NpgsqlParameter("send_date", DateTime.Now));
            par.Add(new NpgsqlParameter("message_type_id", ((int)msg.MessageTypeId)));
            par.Add(new NpgsqlParameter("text", msg.Text.Truncate(4000)));
            if (msg.AdditionalInfo != null)
            { par.Add(new NpgsqlParameter("additional_info", msg.AdditionalInfo.Truncate(4000)));
            }
            else
            {
                par.Add(new NpgsqlParameter("additional_info", ""));
            }
            var insState = pgDB.ExecuteNonQuery(query, par);
            return insState;
        }

        public static DBMessage GetLastMessage(long chatId)
        {
            var query = @"select * from reports_obj.wbtg_messages where chat_id=@chat_id ORDER BY send_date desc fetch first 1 rows only";
            var msg = pgDB.GetData(query, new NpgsqlParameter("chat_id", chatId));
            var dbMsg=DataFunctions.BindDataFirstRow<DBMessage>(msg);
            return dbMsg;
        }
        public static DBMessage GetMessageById(long msgId)
        {
            var query = @"select * from reports_obj.wbtg_messages where telegram_id=@msgId ORDER BY send_date desc fetch first 1 rows only";
            var msg = pgDB.GetData(query, new NpgsqlParameter("msgId", msgId));
            var dbMsg = DataFunctions.BindDataFirstRow<DBMessage>(msg);
            return dbMsg;
        }

        public static bool SetMessageAnswered(long msgId)
        {

            var query = @"UPDATE reports_obj.wbtg_messages SET is_answered=1 WHERE id=@msgId";

            var updState = pgDB.ExecuteNonQuery(query, new NpgsqlParameter("msgId", msgId));
            return updState;
        }


        public static bool InsertOrUpdateApiKey(DBApiKey dBApiKey)
        {
            if (dBApiKey.ShopId == 0)
            {
                var shops = GetShopsByChatId(dBApiKey.ChatId);
                DBShop shop = new DBShop()
                { Name = "Кабинет " + (shops.Count() + 1).ToString(),
                  UserID = GetUser(dBApiKey.ChatId).Id  
                };
                var shopId = InsertNewShop(shop);
                if (shopId <= 0) {
                    throw new Exception("Не удалось добавить кабинет");
                }
                dBApiKey.ShopId = shopId;
            }
            var query = @"INSERT INTO reports_obj.wbtg_api_keys(api_type_id, chat_id, value,shop_id)
                            VALUES(@api_type_id, @chat_id, @value, @shop_id)
                            ON CONFLICT(api_type_id, chat_id, shop_id)
                            DO UPDATE SET value = @value2";

            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("api_type_id", ((int)dBApiKey.APITypeId)));
            par.Add(new NpgsqlParameter("chat_id", dBApiKey.ChatId));
            par.Add(new NpgsqlParameter("value", dBApiKey.Value));
            par.Add(new NpgsqlParameter("shop_id", dBApiKey.ShopId));
            par.Add(new NpgsqlParameter("value2", dBApiKey.Value));
           
            var insState = pgDB.ExecuteNonQuery(query, par);
            return insState;
        }
        public static List<DBApiKey> GetTokenByChatId(long chatId, APITypes apiType, long shopId=-1)
        {
            var query = "SELECT * FROM reports_obj.wbtg_api_keys WHERE chat_id=@chat_id AND api_type_id=@api_type_id AND (shop_id=@shop_id or -1=@shop_id2)";
            var tokens = pgDB.GetData(query, new NpgsqlParameter("chat_id", chatId), new NpgsqlParameter("api_type_id", (int)apiType), new NpgsqlParameter("shop_id", shopId), new NpgsqlParameter("shop_id2", shopId));
            var dbtokens = DataFunctions.BindDataList<DBApiKey>(tokens);
            return dbtokens;
        }

        public static List<DBShop> GetShopsByChatId(long chatId)
        {
            var query = @"SELECT shop.* from reports_obj.wbtg_shops shop, reports_obj.wbtg_users users 
                                where shop.user_id=users.id AND shop.is_deleted=0
	                            and users.chat_id=@chat_id";
            var msg = pgDB.GetData(query, new NpgsqlParameter("chat_id", chatId));
            var dbShops = DataFunctions.BindDataList<DBShop>(msg);
            return dbShops;
        }

        public static long InsertNewShop(DBShop shop)
        {
            var query = @"INSERT INTO reports_obj.wbtg_shops (name,user_id) VALUES (@name,@user_id) RETURNING id";
            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("user_id", shop.UserID));
            par.Add(new NpgsqlParameter("name", shop.Name));
            var insState = pgDB.ExecuteNonQueryInsert(query, par);
            return insState;
        }

        public static bool UpdateShopName(string name,long shopId)
        {
            var query = @"Update reports_obj.wbtg_shops SET NAME=@name WHERE id=@shopId";
            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("name", name));
            par.Add(new NpgsqlParameter("shopId", shopId));
            var insState = pgDB.ExecuteNonQuery(query, par);
            return insState;
        }
        public static DBUser GetUser(long chatId)
        {
            var query = "SELECT * FROM reports_obj.wbtg_users WHERE chat_id=@chat_id";
            var DBUser = pgDB.GetData(query, new NpgsqlParameter("chat_id", chatId));
            var user = DataFunctions.BindDataFirstRow<DBUser>(DBUser);
            return user;
        }
    }
}
