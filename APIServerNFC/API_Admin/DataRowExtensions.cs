using System;
using System.Data;

namespace APIServerNFC
{
    public static class DataRowExtensions
    {
        public static T SafeField<T>(this DataRow row, string columnName)
        {
            object value = row[columnName];
            if (value == DBNull.Value || value == null)
                return default!;  // Trả về 0 cho số, null cho reference/nullable

            return (T)value; // cast trực tiếp, nhanh hơn Convert.ChangeType
        }
    }
}
