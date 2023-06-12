using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class BllUtility
    {
        private static string ConvertToTr(this string txt)
        {
            string tmp = txt.Replace('Ð', 'Ğ');
            //tmp = tmp.Replace('Ü', 'Ü');
            tmp = tmp.Replace('Þ', 'Ş');
            tmp = tmp.Replace('Ý', 'İ');
            //tmp = tmp.Replace('Ö', 'Ö');
            //tmp = tmp.Replace('Ç', 'Ç');
            //tmp = tmp.Replace('I', 'I');
            tmp = tmp.Replace('ð', 'ğ');
            tmp = tmp.Replace('ü', 'ü');
            tmp = tmp.Replace('þ', 'ş');
            //tmp = tmp.Replace('i', 'i');
            //tmp = tmp.Replace('ö', 'ö');
            //tmp = tmp.Replace('ç', 'ç');
            tmp = tmp.Replace('ý', 'ı');
            return tmp;
        }

        public static dynamic GetValue(this object o)
        {
            if (o is string)
                return o.ToString().ConvertToTr();
            else if (o is bool || o is Nullable<bool>)
                return Convert.ToBoolean(o);
            else if (o is DateTime || o is Nullable<DateTime>)
                return Convert.ToDateTime(o);
            else if (o is double || o is decimal || o is Nullable<float> || o is Nullable<double>)
                return Convert.ToDouble(o);
            else if (o is int || o is Nullable<int> || o is Int16 || o is Int32 || o is Int64)
                return Convert.ToInt32(o);
            else if (o is byte[])
                return Convert.ToBase64String((byte[])o);
            else
                return o.ToString().ConvertToTr();
        }
    }
}
