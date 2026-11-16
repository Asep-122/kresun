using System;
using System.IO;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

public static class ReportHelper
{
    // public static void ExportPdfInline(ReportDocument report, string exportFileName, HttpResponse response)
    // {
        // using (var stream = report.ExportToStream(ExportFormatType.PortableDocFormat))
        // {
            // byte[] buffer = new byte[stream.Length];
            // stream.Read(buffer, 0, buffer.Length);

            // response.Clear();
            // response.ContentType = "application/pdf";
            // response.AddHeader("content-disposition", "inline;filename=" + exportFileName + ".pdf");
            // response.BinaryWrite(buffer);
            // response.Flush();

            // HttpContext.Current.ApplicationInstance.CompleteRequest();
        // }
    // }
	
    // public static void ExportPdfInline(
        // ReportDocument report,
        // string exportFileName,
        // HttpResponse response)
    // {
        // using (Stream stream = report.ExportToStream(ExportFormatType.PortableDocFormat))
        // using (MemoryStream ms = new MemoryStream())
        // {
            // stream.CopyTo(ms);

            // byte[] buffer = ms.ToArray();

            // response.Clear();
            // response.ClearHeaders();
            // response.ClearContent();

            // response.Buffer = true;
            // response.BufferOutput = true;

            // response.ContentType = "application/pdf";

            // response.AddHeader(
                // "Content-Disposition",
                // "inline; filename=\"" + exportFileName + ".pdf\"; filename*=UTF-8''" + exportFileName + ".pdf"
            // );

            // response.AddHeader("Content-Length", buffer.Length.ToString()); 
            // response.BinaryWrite(buffer); 
            // response.Flush();

            // HttpContext.Current.ApplicationInstance.CompleteRequest();
        // }
    // }
	
    public static void ExportPdfInline(ReportDocument report, string exportFileName, HttpResponse response)
    {
        response.Clear();
        response.ClearHeaders();
        response.ClearContent();
        response.ContentType = "application/pdf";

        report.ExportToHttpResponse(ExportFormatType.PortableDocFormat, response, false, exportFileName);
    }
}
