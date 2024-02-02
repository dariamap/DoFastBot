using System.Collections.Generic;
using System.Data;
using System;
using PgData.DataBase.Class;
using Telegram.Bot.Types;

namespace PgData.DataBase
{
    public static class DataFunctions
    {
        public static List<T> BindDataList<T>(DataTable dt)
        {
            List<string> columns = new List<string>();
            foreach (DataColumn dc in dt.Columns)
            {
                columns.Add(dc.ColumnName.Replace("_",""));
            }

            var fields = typeof(T).GetFields();
            var properties = typeof(T).GetProperties();

            List<T> lst = new List<T>();

            foreach (DataRow dr in dt.Rows)
            {
                var ob = Activator.CreateInstance<T>();

                foreach (var fieldInfo in fields)
                {
                    if (columns.Contains(fieldInfo.Name))
                    {
                        fieldInfo.SetValue(ob, dr[fieldInfo.Name]);
                    }
                }

                foreach (var propertyInfo in properties)
                {
                    if (columns.Contains(propertyInfo.Name.ToUpper()))
                    {
                        if (dr[propertyInfo.Name].GetType().ToString() == "System.DBNull")
                        {
                            continue;
                        }
                        propertyInfo.SetValue(ob, Convert.ChangeType(dr[propertyInfo.Name], propertyInfo.PropertyType));
                    }
                }

                lst.Add(ob);
            }

            return lst;
        }
        public static T BindDataFirstRow<T>(DataTable dt)
        {
            List<string> columns = new List<string>();
            foreach (DataColumn dc in dt.Columns)
            {
                columns.Add(dc.ColumnName.Replace("_", ""));
            }
            var ob = Activator.CreateInstance<T>();

            var fields = typeof(T).GetFields();
            var properties = typeof(T).GetProperties();


            foreach (DataRow dr in dt.Rows)
            {


                foreach (var fieldInfo in fields)
                {
                    if (columns.Contains(fieldInfo.Name))
                    {
                        fieldInfo.SetValue(ob, dr[fieldInfo.Name]);
                    }
                }

                foreach (var propertyInfo in properties)
                {
                    if (columns.Contains(propertyInfo.Name.ToUpper()))
                    {
                        propertyInfo.SetValue(ob, Convert.ChangeType(dr[propertyInfo.Name], propertyInfo.PropertyType));
                    }
                }
                return ob;
            }
            return ob;
        }
        public static DBUser castUserToDB(User user, long ChatId)
        {
            DBUser dbUser = new DBUser()
            {
                ChatId = ChatId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                RegistrationDate = DateTime.Now
            };
            return dbUser;            
        }
    }
}
