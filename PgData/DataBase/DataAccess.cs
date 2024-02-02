using Microsoft.Extensions.Configuration;
using Npgsql;
using Npgsql.NameTranslation;
using PgData.DataBase.Class;
using System;
using System.Collections.Generic;
using Telegram.Bot.Types;

namespace PgData.DataBase
{
    public static class DataAccess
    {
        public static PostgreDB pgDB;
        static DataAccess()
        {
        }
        public static void setConnection(IConfiguration configuration)
        {
            pgDB = new PostgreDB(configuration);
        }
        public static bool checkUser(long chatId)
        {
            var query = "SELECT count(1) FROM reports_obj.wbtg_users WHERE chat_id=@chat_id";
            long cnt = (long)pgDB.getValue(query, new NpgsqlParameter("chat_id", chatId));
            if (cnt > 0)
            {
                return true;
            }
            return false;
        }
        public static bool insertUser(DBUser user)
        {

            var query = @"INSERT INTO reports_obj.wbtg_users (username,first_name,last_name,registration_date,chat_id) 
                                            values (@username,@first_name,@last_name,@registration_date,@chat_id)";
            List<NpgsqlParameter> par = new List<NpgsqlParameter>();
            par.Add(new NpgsqlParameter("username", user.Username));
            par.Add(new NpgsqlParameter("first_name", user.FirstName));
            par.Add(new NpgsqlParameter("last_name", user.LastName));
            par.Add(new NpgsqlParameter("registration_date", DateTime.Now));
            par.Add(new NpgsqlParameter("chat_id", user.ChatId));
            var insState = pgDB.execNonQuery(query, par);
            return insState;
        }
        public static bool checkOrInsUser(DBUser user)
        {
            if (checkUser(user.ChatId))
                return true;
            return insertUser(user);
        }
    }
}
