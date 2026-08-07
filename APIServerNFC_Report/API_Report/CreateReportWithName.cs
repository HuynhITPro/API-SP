using DevExpress.XtraReports.UI;
using System.Reflection;
using System;

namespace APIServerNFC_Report.Api_Report
{
    public static class CreateReportWithName
    {
        public static object CreateReportInstance(string reportName, string module = null)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var query = assembly.GetTypes().Where(t => t.Name == reportName);

            if (!string.IsNullOrEmpty(module))
                query = query.Where(t => t.Namespace != null && t.Namespace.Contains(module));

            var matchedTypes = query.ToList();

            if (matchedTypes.Count == 0)
                throw new InvalidOperationException($"Không tìm thấy report '{reportName}'" +
                    (module != null ? $" trong module '{module}'." : "."));

            if (matchedTypes.Count > 1)
                throw new InvalidOperationException($"Tìm thấy {matchedTypes.Count} report trùng tên '{reportName}'.");

            return Activator.CreateInstance(matchedTypes[0]);
        }
    }
}
