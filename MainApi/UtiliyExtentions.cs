using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainApi
{
    public static class UtiliyExtentions
    {

        public static bool isAssigned(this string tmp)
        {
            if (tmp == null || tmp == string.Empty || tmp.Trim().Length == 0)
                return false;
            else
                return true;
        }
        public static bool isAssigned(this object tmp)
        {
            if (tmp == null || tmp is DBNull)
                return false;
            else
                return true;
        }
        public static bool HasItems(this DataTable dt)
        {
            return dt.isAssigned() && dt.Rows.Count > 0;
        }
        public static bool isNotAssigned(this string tmp)
        {
            if (tmp == null || tmp == string.Empty || tmp.Trim().Length == 0)
                return true;
            else
                return false;
        }

    }
}
