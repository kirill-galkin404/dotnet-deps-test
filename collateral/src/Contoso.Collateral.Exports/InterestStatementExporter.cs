using System.Collections.Generic;
using Contoso.Collateral.Contracts;
#if NETSTANDARD2_0
using GemBox.Spreadsheet;
#endif

namespace Contoso.Collateral.Exports
{
    public static class InterestStatementExporter
    {
#if NETSTANDARD2_0
        public static void Save(IReadOnlyList<PledgeResource> pledges, string path)
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
            var workbook = new ExcelFile();
            ExcelWorksheet sheet = workbook.Worksheets.Add("Pledges");
            for (int i = 0; i < pledges.Count; i++)
            {
                sheet.Cells[i, 0].Value = pledges[i].AgreementCode;
                sheet.Cells[i, 1].Value = (double)pledges[i].Amount;
            }

            workbook.Save(path);
        }
#else
        public static void Save(IReadOnlyList<PledgeResource> pledges, string path)
        {
            throw new System.PlatformNotSupportedException("The net48 build loads GemBox from packages/ at deploy time.");
        }
#endif
    }
}
