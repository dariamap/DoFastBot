using Microsoft.Extensions.Configuration;
using Npgsql;
using Npgsql.NameTranslation;
using PgData.DataBase.Class;
using System;
using System.Collections.Generic;
using Telegram.Bot.Types;
using Core.Classes;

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
            par.Add(new NpgsqlParameter("additional_info", ""));
            var insState = pgDB.ExecuteNonQuery(query, par);
            return insState;
        }

    }
}
