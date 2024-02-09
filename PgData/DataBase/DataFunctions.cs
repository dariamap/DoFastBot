using System.Collections.Generic;
using System.Data;
using System;
using PgData.DataBase.Class;
using Telegram.Bot.Types;
using System.Security.Cryptography.X509Certificates;
using System.Reflection;

namespace PgData.DataBase
{
    public static class DataFunctions
    {
        public static List<T> BindDataList<T>(DataTable dt)
        {
            List<ColumnNames> columns = new List<ColumnNames>();
            foreach (DataColumn dc in dt.Columns)
            {
                var column = new ColumnNames()
                {
                    DbName = dc.ColumnName,
                    Name = dc.ColumnName.Replace("_", "").ToUpper()
                };
                columns.Add(column);
            }

            var fields = typeof(T).GetFields();
            var properties = typeof(T).GetProperties();

            List<T> lst = new List<T>();

            foreach (DataRow dr in dt.Rows)
            {
                var ob = Activator.CreateInstance<T>();

                foreach (var fieldInfo in fields)
                {
                    if (columns.Where(o=>o.Name==fieldInfo.Name.ToUpper()).First() != null)
                    {
                        fieldInfo.SetValue(ob, dr[fieldInfo.Name]);
                    }
                }

                foreach (var propertyInfo in properties)
                {
                    if (columns.Where(o => o.Name == propertyInfo.Name.ToUpper()).First() != null)
                    {
                        var colName = columns.Where(o => o.Name == propertyInfo.Name.ToUpper()).FirstOrDefault();
                        if (dr[colName.DbName].GetType().ToString() == "System.DBNull")
                        {
                            continue;
                        }
                        if (propertyInfo.PropertyType.IsEnum)
                        {
                            var convertedValue = Enum.Parse(propertyInfo.PropertyType, dr[colName.DbName].ToString());
                            propertyInfo.SetValue(ob, convertedValue);
                        }
                        else
                        {
                            propertyInfo.SetValue(ob, Convert.ChangeType(dr[colName.DbName], propertyInfo.PropertyType));
                        }
                    }
                }

                lst.Add(ob);
            }

            return lst;
        }
        public static T BindDataFirstRow<T>(DataTable dt)
        {
            List<ColumnNames> columns = new List<ColumnNames>();
            foreach (DataColumn dc in dt.Columns)
            {
                var column = new ColumnNames()
                {
                    DbName = dc.ColumnName,
                    Name = dc.ColumnName.Replace("_", "").ToUpper()
                };
                columns.Add(column);
            }
            var ob = Activator.CreateInstance<T>();

            var fields = typeof(T).GetFields();
            var properties = typeof(T).GetProperties();


            foreach (DataRow dr in dt.Rows)
            {


                foreach (var fieldInfo in fields)
                {
                    if (columns.Where(o => o.Name == fieldInfo.Name.ToUpper()).First() != null)
                    {
                        fieldInfo.SetValue(ob, dr[fieldInfo.Name]);
                    }
                }

                foreach (var propertyInfo in properties)
                {
                    if (columns.Where(o => o.Name == propertyInfo.Name.ToUpper()).First() != null)
                    {
                        try
                        {
                            var colName = columns.Where(o => o.Name == propertyInfo.Name.ToUpper()).FirstOrDefault();
                            if (dr[colName.DbName].GetType().ToString() == "System.DBNull")
                            {
                                continue;
                            }
                            if (propertyInfo.PropertyType.IsEnum)
                            {
                                var convertedValue = Enum.Parse(propertyInfo.PropertyType, dr[colName.DbName].ToString());
                                propertyInfo.SetValue(ob, convertedValue);
                            }
                            else
                            {
                                propertyInfo.SetValue(ob, Convert.ChangeType(dr[colName.DbName], propertyInfo.PropertyType));
                            }
                        }
                        catch (Exception ex)
                        {
                            
                            return ob;
                        }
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
    internal class ColumnNames
    {
        public string Name { get; set; }
        public string DbName { get; set; }
    }
}
