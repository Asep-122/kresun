using ClosedXML.Excel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AS_Report_Form_ReportPengajuanAsuransi : System.Web.UI.Page
{
    Global gb = new Global();
    GlobalEntities ge = new GlobalEntities();
    private string SessLoginID
    {
        get { return Session["SessLoginID"].ToString(); }
        set { ViewState["SessLoginID"] = value; }
    }

    private string SessBranchID
    {
        get { return Session["SessBranchID"].ToString(); }
        set { ViewState["SessBranchID"] = value; }
    }
    private string SessKdpersh
    {
        get { return Session["SessKdpersh"].ToString(); }
        set { ViewState["SessKdpersh"] = value; }
    } 
    private string SessSystemKurs
    {
        get { return Session["SessSystemKurs"].ToString(); }
        set { ViewState["SessSystemKurs"] = value; }
    }
    private string SessFiskalBi
    {
        get { return Session["SessFiskalBi"].ToString(); }
        set { ViewState["SessFiskalBi"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {


                DateTime now = DateTime.Now;
                txtStart.Text = now.ToString("yyyy-MM-dd");
                txtEnd.Text = now.ToString("yyyy-MM-dd");
                DateKurs.Text = now.ToString("yyyy-MM-dd");
                Txtkurs.Text = "0";
                BindGridEntity();

            }


        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportPengajuanAsuransi.aspx");
    }
    public void BindGridEntity()
    {
        ddlSP.SelectedValue = SessFiskalBi;
        DefaultClass.Global.SqlHelper[] Paramsx = new DefaultClass.Global.SqlHelper[2];
        Paramsx[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        Paramsx[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "GETKODECBG", typeof(String));
        ge.ListDataset = gb.GetDataJustOutPut("dbo.KP_REPORTING_ASURANSI", Paramsx, "constrmf");
        ge.ListDataset.Tables[0].DefaultView.Sort = "value asc";
        gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlkodecabang, "None", ""); 
        ddlkodecabang.Items.Insert(0, new ListItem("ALL", "ALL"));

        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[2];
        x[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        x[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "GETKODEASRN", typeof(String));
        ge.ListDataset = gb.GetDataJustOutPut("dbo.KP_REPORTING_ASURANSI", x, "constrmf");
        ge.ListDataset.Tables[0].DefaultView.Sort = "value asc";
        gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlkodeasuransi, "None", "");
        ddlkodeasuransi.Items.Insert(0, new ListItem("ALL", "ALL"));
         

        DefaultClass.Global.SqlHelper[] Paramt = new DefaultClass.Global.SqlHelper[1];
        Paramt[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        ge.ListDataset = gb.GetDataJustOutPut("dbo.GL_GetCurrencyReport", Paramt, "constrmf");
        ge.ListDataset.Tables[0].DefaultView.Sort = "value asc";
        gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlCurrency, "None", "");
        ddlCurrency.Items.Insert(0, new ListItem("-", "-"));
        if (SessSystemKurs == "False")
        {
            ddlCurrency.SelectedValue = "IDR";
            ddlCurrency.Enabled = false;
            Txtkurs.Text = "1";
            Txtkurs.Enabled = false;
            DateKurs.Enabled = false;
        }
        else
        {
            ddlCurrency.SelectedValue = "IDR";
            ddlCurrency.Enabled = true;
            Txtkurs.Text = "1";
            Txtkurs.Enabled = true;
            DateKurs.Enabled = true;
        }

        txtrpttitle.Text = "Report Pengajuan Asuransi"; 
        string nowx;
        nowx = gb.ReadOrderData();
        DateTime now = DateTime.Parse(nowx);
        int tahun;
        tahun = now.Year;
        DateTime date = new DateTime(now.Year, Int32.Parse(ddlSP.SelectedValue), 1);
        txtStart.Text = date.ToString("yyyy-MM-dd");
        DateTime xdate = new DateTime(now.Year, Int32.Parse(ddlSP.SelectedValue), 1);
        xdate = date.AddMonths(1);
        xdate = xdate.AddDays(-1);
        txtEnd.Text = xdate.ToString("yyyy-MM-dd");
        Txtrptperiode.Text = "Periode : " + date.ToString("dd-MM-yyyy") + " s/d " + xdate.ToString("dd-MM-yyyy");
        txtStart.Enabled = true;
        txtEnd.Enabled = true;
        Txtrptperiode.Enabled = true;
        ddlSP.Enabled = false;
        ddlCurrency.SelectedValue = "IDR";
        Txtkurs.Text = "1"; 
    }

    protected void ddlsp_SelectedIndexChanged(object sender, EventArgs e)
    {
        //DateTime now = DateTime.Now;
        string nowx;
        nowx = gb.ReadOrderData();
        DateTime now = DateTime.Parse(nowx);
        int tahun;
        tahun = now.Year;
        DateTime date = new DateTime(now.Year, Int32.Parse(ddlSP.SelectedValue), 1);
        txtStart.Text = date.ToString("yyyy-MM-dd");
        DateTime xdate = new DateTime(now.Year, Int32.Parse(ddlSP.SelectedValue), 1);
        xdate = date.AddMonths(1);
        xdate = xdate.AddDays(-1);
        txtEnd.Text = xdate.ToString("yyyy-MM-dd");
        Txtrptperiode.Text = "Periode : " + date.ToString("dd-MM-yyyy") + " s/d " + xdate.ToString("dd-MM-yyyy");

        txtrpttitle.Text = "Report Pengajuan Asuransi";

    }

    private void SetMergedHeader(IXLWorksheet ws, int r1, int c1, int r2, int c2, string teks, XLColor warnaHeader)
    {
        var rng = ws.Range(r1, c1, r2, c2);
        rng.Merge();
        rng.Value = teks;
        rng.Style.Font.Bold = true;
        rng.Style.Font.FontName = "Calibri";
        rng.Style.Font.FontSize = 9;
        rng.Style.Fill.BackgroundColor = warnaHeader;
        rng.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        rng.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        rng.Style.Alignment.WrapText = true;
        rng.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        rng.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
    }

    public void btnSerach_Click(object sender, EventArgs e)
    {


        ReportDocument rprt = new ReportDocument();
        try
        {




            DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[6];
            Paramsc[0] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
            Paramsc[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodecabang.SelectedValue, typeof(string));
            Paramsc[2] = gb.CreateSPParameter("@kodeasuransi", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodeasuransi.SelectedValue, typeof(string));
            Paramsc[3] = gb.CreateSPParameter("@tanggalAwal", ParameterDirection.Input, SqlDbType.SmallDateTime, 50, txtStart.Text, typeof(DateTime));
            Paramsc[4] = gb.CreateSPParameter("@tanggalAkhir", ParameterDirection.Input, SqlDbType.SmallDateTime, 50, txtEnd.Text, typeof(DateTime));
            Paramsc[5] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "REPORTPENGAJUANASURANSI", typeof(string));
 

            ge.ListDataTable = gb.GetDataJustOutPut("dbo.KP_REPORTING_ASURANSI", Paramsc, "constrmf").Tables[0];

            if (ge.ListDataTable.Rows.Count > 0)
            {


                rprt.Load(Server.MapPath("~/AS/Report/CR/PengajuanAsuransi/RptPengajuanAsuransi.rpt"));
                rprt.SetDataSource(ge.ListDataTable);
               // rprt.SetParameterValue("NamaPerusahaan", SessNamaProfil);
                rprt.SetParameterValue("tanggalawal", txtStart.Text);
                rprt.SetParameterValue("tanggalakhir", txtEnd.Text);
                rprt.SetParameterValue("cabang", ddlkodecabang.SelectedItem.Text);
                rprt.SetParameterValue("asuransi", ddlkodeasuransi.SelectedItem.Text);

                Response.ClearContent();
                Response.ClearHeaders();
                ExportFormatType formatType = ExportFormatType.NoFormat;
                switch (DdlReport.SelectedItem.Value)
                {
                    case "1":
                        Response.ContentType = "application/pdf";
                        rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");
                        break;
                    case "2":
                        formatType = ExportFormatType.WordForWindows;
                        rprt.ExportToHttpResponse(formatType, Response, true, "Daftarakunsaldoword");
                        break;
                    case "3":
                        formatType = ExportFormatType.PortableDocFormat;
                        rprt.ExportToHttpResponse(formatType, Response, true, "Daftarakunsaldopdf");
                        break;
                    case "4":
                        formatType = ExportFormatType.Excel;
                        rprt.ExportToHttpResponse(formatType, Response, true, "Daftarakunsaldoexcel");
                        break;
                    case "5":
                        formatType = ExportFormatType.CharacterSeparatedValues;
                        rprt.ExportToHttpResponse(formatType, Response, true, "Daftarakunsaldocsv");
                        break;
                    case "6":
                        XLWorkbook wbDeklarasi = new XLWorkbook();
                        var wsDek = wbDeklarasi.Worksheets.Add("Deklarasi Pertanggungan");
                        wsDek.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                        int totalKolom = 19; 

                        var rangeJudul = wsDek.Range(1, 3, 1, totalKolom);
                        rangeJudul.Merge();
                        rangeJudul.Value = "DEKLARASI PERTANGGUNGAN";
                        rangeJudul.Style.Font.Bold = true;
                        rangeJudul.Style.Font.FontSize = 14;
                        rangeJudul.Style.Font.FontName = "Calibri";
                        rangeJudul.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        wsDek.Range(3, 2, 3, 3).Merge(); 
                        wsDek.Cell(3, 2).Value = "PERIODE DEKLARASI :";
                        wsDek.Cell(3, 2).Style.Font.Bold = true;

                        wsDek.Range(4, 2, 4, 3).Merge();
                        wsDek.Cell(4, 2).Value = "DARI TANGGAL";
                        wsDek.Cell(4, 2).Style.Font.Bold = true;
                        wsDek.Cell(4, 4).Value = ": "+ DateTime.Parse(txtStart.Text).ToString("dd/MM/yyyy");
                        wsDek.Range(4, 5, 4, 6).Merge(); 

                        wsDek.Range(5, 2, 5, 3).Merge();
                        wsDek.Cell(5, 2).Value = "S/D TANGGAL";
                        wsDek.Cell(5, 2).Style.Font.Bold = true;
                        wsDek.Cell(5, 4).Value = ": "+ DateTime.Parse(txtEnd.Text).ToString("dd/MM/yyyy");
                        wsDek.Range(5, 5, 5, 6).Merge();

                        wsDek.Range(3, 8, 3, 9).Merge(); 
                        wsDek.Cell(3, 8).Value = "JUMLAH PESERTA";
                        wsDek.Cell(3, 8).Style.Font.Bold = true;
                        wsDek.Range(3, 10, 3, 11).Merge(); 
                        wsDek.Cell(3, 10).Value = ge.ListDataTable.Rows.Count + " PESERTA";
                        wsDek.Cell(3, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        wsDek.Range(4, 8, 4, 9).Merge();
                        wsDek.Cell(4, 8).Value = "TOTAL TSI";
                        wsDek.Cell(4, 8).Style.Font.Bold = true;
                        decimal totalTSI = 0;
                        foreach (DataRow r in ge.ListDataTable.Rows)
                        {
                            decimal p;
                            decimal.TryParse(r["Plafon"].ToString(), out p);
                            totalTSI += p;
                        }
                        wsDek.Range(4, 10, 4, 11).Merge();
                        wsDek.Cell(4, 10).Value = totalTSI;
                        wsDek.Cell(4, 10).Style.NumberFormat.Format = "#,##0";
                        wsDek.Cell(4, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        wsDek.Range(5, 8, 5, 9).Merge();
                        wsDek.Cell(5, 8).Value = "TOTAL PREMI";
                        wsDek.Cell(5, 8).Style.Font.Bold = true;
                        decimal totalPremiHeader = 0;
                        foreach (DataRow r in ge.ListDataTable.Rows)
                        {
                            decimal gp;
                            decimal.TryParse(r["GrossPremi"].ToString(), out gp);
                            totalPremiHeader += gp;
                        }
                        wsDek.Range(5, 10, 5, 11).Merge();
                        wsDek.Cell(5, 10).Value = totalPremiHeader;
                        wsDek.Cell(5, 10).Style.NumberFormat.Format = "#,##0";
                        wsDek.Cell(5, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        var rangeInfo = wsDek.Range(3, 1, 5, totalKolom);
                        rangeInfo.Style.Font.FontName = "Calibri";
                        rangeInfo.Style.Font.FontSize = 10;
                        wsDek.Row(3).Height = 16;
                        wsDek.Row(4).Height = 16;
                        wsDek.Row(5).Height = 16;

                        int rowGrup = 7;
                        int rowSub = 8;
                        XLColor warnaHeader = XLColor.FromHtml("#F8CBAD");



                        SetMergedHeader(wsDek, rowGrup, 1, rowSub, 1, "No.\nUrut", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 2, rowSub, 2, "Cabang", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 3, rowSub, 3, "No Nasabah", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 4, rowSub, 4, "Nama Debitur/Tertanggung", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 5, rowGrup, 5, "Jenis Kelamin", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 5, rowSub, 6, "Pria/Wanita", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 6, rowSub, 6, "No. Identitas", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 7, rowGrup, 7, "Tanggal Lahir", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 7, rowSub, 8, "(Tgl/Bln/Thn)", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 8, rowSub, 8, "Usia(Thn)", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 9, rowSub, 9, "Nomor Perjanjian Kredit", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 10, rowGrup, 10, "Jenis Profesi", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 10, rowSub, 10, "(CPNS/PNS/PENSIUNAN/ANG.DEWAN/PEG BUMN/PEG.SWASTA)", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 11, rowSub, 11, "Plafond Kredit", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 12, rowGrup, 15, "Jangka Waktu Kredit", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 12, rowSub, 12, "Dalam(Bln)", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 13, rowSub, 13, "Mulai Tgl\n(Tgl/Bln/Thn)", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 14, rowSub, 14, "Akhir Tgl\n(Tgl/Bln/Thn)", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 15, rowSub, 15, "Dalam(Thn)", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 16, rowGrup, 16, "Tarif Premi", warnaHeader);
                        SetMergedHeader(wsDek, rowSub, 16, rowSub, 17, "(%)", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 17, rowSub, 17, "Jumlah Premi", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 18, rowSub, 18, "CABANG", warnaHeader);
                        SetMergedHeader(wsDek, rowGrup, 19, rowSub, 19, "Sumber Dana", warnaHeader);

                        wsDek.Row(rowGrup).Height = 20;
                        wsDek.Row(rowSub).Height = 40;

                        int barisD = rowSub;
                        int noUrut = 0;
                        decimal totalPlafonD = 0;
                        decimal totalPremiD = 0;

                        foreach (DataRow row in ge.ListDataTable.Rows)
                        {
                            barisD++;
                            noUrut++;

                            wsDek.Cell(barisD, 1).Value = noUrut;
                            wsDek.Cell(barisD, 2).Value = row["nama_cabang"].ToString();
                            wsDek.Cell(barisD, 3).Value = row["KodeLgn"].ToString();
                            wsDek.Cell(barisD, 4).Value = row["NamaNasabah"].ToString();

                            string jk = row["JenisKelamin"].ToString().Trim().ToUpper();
                            wsDek.Cell(barisD, 5).Value = (jk == "L" || jk == "PRIA") ? "Pria" : (jk == "P" || jk == "WANITA") ? "Wanita" : jk;

                            wsDek.Cell(barisD, 6).Style.NumberFormat.Format = "@"; 
                            wsDek.Cell(barisD, 6).SetValue(row["NoKtp"].ToString());
                            wsDek.Cell(barisD, 7).Value = row["TglLahir"].ToString();
                            wsDek.Cell(barisD, 8).Value = row["Usia"].ToString();
                            wsDek.Cell(barisD, 9).Value = row["no_spk"].ToString();
                            wsDek.Cell(barisD, 10).Value = row["Pekerjaan"].ToString(); 

                            decimal plafonD = 0m;
                            decimal.TryParse(row["Plafon"].ToString(), out plafonD);
                            wsDek.Cell(barisD, 11).Value = plafonD;
                            wsDek.Cell(barisD, 11).Style.NumberFormat.Format = "#,##0";

                            string awalStr = row["AwalPeriode"].ToString().Trim();
                            string akhirStr = row["AkhirPeriode"].ToString().Trim();
                            DateTime tglAwal, tglAkhir;
                            int jangkaBulan = 0, jangkaTahun = 0;
                            if (DateTime.TryParseExact(awalStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out tglAwal)
                                && DateTime.TryParseExact(akhirStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out tglAkhir))
                            {
                                jangkaBulan = ((tglAkhir.Year - tglAwal.Year) * 12) + (tglAkhir.Month - tglAwal.Month);
                                jangkaTahun = jangkaBulan / 12;
                            }

                            wsDek.Cell(barisD, 12).Value = jangkaBulan;
                            wsDek.Cell(barisD, 13).Value = awalStr;
                            wsDek.Cell(barisD, 14).Value = akhirStr;
                            wsDek.Cell(barisD, 15).Value = jangkaTahun;

                            decimal rateD = 0m;
                            decimal.TryParse(row["RateAsuransi"].ToString(), out rateD);
                            wsDek.Cell(barisD, 16).Value = rateD  ;
                            wsDek.Cell(barisD, 16).Style.NumberFormat.Format = "0.000\"%\"";

                            decimal premiD = 0m;
                            decimal.TryParse(row["GrossPremi"].ToString(), out premiD);
                            wsDek.Cell(barisD, 17).Value = premiD;
                            wsDek.Cell(barisD, 17).Style.NumberFormat.Format = "#,##0";

                            wsDek.Cell(barisD, 18).Value = row["nama_cabang"].ToString();
                            wsDek.Cell(barisD, 19).Value = row["namasumberdana"].ToString();

                            totalPlafonD += plafonD;
                            totalPremiD += premiD;

                            var rangeBarisD = wsDek.Range(barisD, 1, barisD, totalKolom);
                            rangeBarisD.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            rangeBarisD.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            rangeBarisD.Style.Font.FontName = "Calibri";
                            rangeBarisD.Style.Font.FontSize = 9;
                            rangeBarisD.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            rangeBarisD.Style.Alignment.WrapText = true;
                        }

                        wsDek.Columns(1, totalKolom).AdjustToContents();
                        wsDek.Column(4).Width = 28;

                        wsDek.SheetView.FreezeRows(rowSub);

                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=DeklarasiPertanggungan.xlsx");

                        using (MemoryStream memStreamDek = new MemoryStream())
                        {
                            wbDeklarasi.SaveAs(memStreamDek);
                            memStreamDek.WriteTo(Response.OutputStream);
                            Response.Flush();
                        }
                        break;
                }


                Response.End();


            }
            else

            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data tidak ditemukan!');", true);

            }




        }

        catch (Exception X)
        {
            if (X.Message != "Thread was being aborted.")
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            }
            else
            {

                rprt.Close();
                rprt.Dispose();
            }

        }

    }
}