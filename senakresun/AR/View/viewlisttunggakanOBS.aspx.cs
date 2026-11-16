using ClosedXML.Excel;
using DefaultClass;
using DocumentFormat.OpenXml.Drawing.Charts;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AR_View_viewlisttunggakanOBS : System.Web.UI.Page
{
    private string SessLoginID
    {
        get { return Session["SessLoginID"].ToString(); }
        set { ViewState["SessLoginID"] = value; }
    }
    public string SessBranchID
    {
        get { return Session["SessBranchID"].ToString(); }
        set { ViewState["SessBranchID"] = value; }
    }
    public string SessKdpersh
    {
        get { return Session["SessKdpersh"].ToString(); }
        set { ViewState["SessKdpersh"] = value; }
    }
    public string CultureName
    {
        get { return (string)ViewState["CultureName"]; }
        set { ViewState["CultureName"] = value; }
    }
    private string SessSystemKurs
    {
        get { return Session["SessSystemKurs"].ToString(); }
        set { ViewState["SessSystemKurs"] = value; }
    }
    Global gb = new Global();
    GlobalEntities ge = new GlobalEntities();
    GlobalEntities dt2 = new GlobalEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["SessLoginID"] == null)
            {
                Response.Redirect("/Login.aspx");
            }
            else
            {

                if (!IsPostBack)
                {



                    DefaultClass.Global.SqlHelper[] Paramsi = new DefaultClass.Global.SqlHelper[0];
                    ge.ListDataset = gb.GetDataJustOutPut("dbo.AR_Product", Paramsi, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "value asc";
                    gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlproduk, "None", "");

                    ddlproduk.SelectedValue = "3C";
                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[2];
                    var[0] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 20, SessKdpersh, typeof(string));
                    var[1] = gb.CreateSPParameter("@KodeUser", ParameterDirection.Input, SqlDbType.VarChar, 30, SessLoginID, typeof(string));
                    //var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("GG_GetCabang_X", var, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "nama asc";
                    ddlcabang.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlcabang.DataTextField = "Text";
                    ddlcabang.DataValueField = "value";
                    ddlcabang.DataBind();
                    ddlcabang.SelectedValue = SessBranchID;

                    // COMBO MASTER MO
                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[3];
                    var1[0] = gb.CreateSPParameter("KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                    var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("AR_REPORT_KODEMARKETING", var1, "constrmf");

                    ddlmarketing.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlmarketing.DataTextField = "namaAO";
                    ddlmarketing.DataValueField = "NIK";
                    ddlmarketing.DataBind();

                    ddlmarketing2.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlmarketing2.DataTextField = "namaAO";
                    ddlmarketing2.DataValueField = "NIK";
                    ddlmarketing2.DataBind();
                    if (ddlreport.SelectedValue == "1")
                    {
                        data2.Visible = false;
                        data1.Visible = false;
                        Pnllist.Visible = true;
                        PnlFront.Visible = false;
                    }
                    else
                    {
                        data2.Visible = true;
                        data1.Visible = true;
                        Pnllist.Visible = false;
                        PnlFront.Visible = true;
                    }
                    txtTglL.Text = DateTime.Now.ToString("dd-MM-yyyy");
                }
            }
        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }
    }
    //'int total = 0;
    decimal plafon = 0, nasabah = 0, baki = 0;
    decimal Total = 0, jmlbaru = 0, plafonbaru = 0, jmllama = 0, plafonlama = 0, jmltotal = 0, plafontotal = 0;
    protected void Grdtagihank_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Total += 1;
            jmlbaru += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "total"));
            jmltotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "terima"));
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lbltotal = (Label)e.Row.FindControl("lblTotal");
            lbltotal.Text = Total.ToString();
            Label lbljmlbaru = (Label)e.Row.FindControl("lbljmlbaru");
            lbljmlbaru.Text = jmlbaru.ToString("#,##0.00");

            Label lblterimabaru = (Label)e.Row.FindControl("lblterimabaru");
            lblterimabaru.Text = jmltotal.ToString("#,##0.00");
        }
    }
    protected void ddlmarketing_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlreport.SelectedValue == "1")
        {





            GRDataList.DataSource = null;
            GRDataList.DataBind();
            GRDataRekap.DataSource = null;
            GRDataRekap.DataBind();

            data2.Visible = false;
            data1.Visible = false;
            Pnllist.Visible = true;
            PnlFront.Visible = false;
            ddlmarketing.Enabled = true;

        }
        else
        {






            GRDataList.DataSource = null;
            GRDataList.DataBind();
            GRDataRekap.DataSource = null;
            GRDataRekap.DataBind();
            data2.Visible = false;
            data1.Visible = false;
            Pnllist.Visible = false;
            PnlFront.Visible = true;
            ddlmarketing.Enabled = false;
        }
    }

    /// <summary>
    /// Set border Thin di 4 sisi (Top, Bottom, Left, Right) untuk range kolom
    /// tertentu pada satu baris. Dipakai untuk baris header (row 7 / row header group).
    /// </summary>
    private void SetFullBorder(IXLWorksheet ws, int row, int colFrom, int colTo)
    {
        for (int col = colFrom; col <= colTo; col++)
        {
            var border = ws.Cell(row, col).Style.Border;
            border.TopBorder = XLBorderStyleValues.Thin;
            border.BottomBorder = XLBorderStyleValues.Thin;
            border.LeftBorder = XLBorderStyleValues.Thin;
            border.RightBorder = XLBorderStyleValues.Thin;
        }
    }

    /// <summary>
    ///  Set border Thin di 3 sisi (Bottom, Left, Right) untuk range kolom tertentu
    /// pada satu baris. Dipakai untuk baris data & baris Total (sesuai pola kode asli
    /// yang tidak memberi Top border pada baris-baris ini).
    /// </summary>
    private void SetRowBorder(IXLWorksheet ws, int row, int colFrom, int colTo)
    {
        for (int col = colFrom; col <= colTo; col++)
        {
            var border = ws.Cell(row, col).Style.Border;
            border.BottomBorder = XLBorderStyleValues.Thin;
            border.LeftBorder = XLBorderStyleValues.Thin;
            border.RightBorder = XLBorderStyleValues.Thin;
        }
    }

    /// <summary>
    ///  Isi 1 cell header (pakai alamat cell seperti "A7") sekaligus set font
    /// Calibri size 9, sesuai style yang dipakai di seluruh laporan ini.
    /// </summary>
    private void SetHeaderCell(IXLWorksheet ws, string address, string value)
    {
        var cell = ws.Cell(address);
        cell.Value = value;
        cell.Style.Font.FontName = "Calibri";
        cell.Style.Font.FontSize = 9;
    }

    /// <summary>
    ///  Isi 1 cell data (pakai row + nama kolom huruf seperti "E") sekaligus set
    /// font Calibri size 9. Overload ini menerima string mentah (tanpa replace koma).
    /// </summary>
    private void SetCell(IXLWorksheet ws, int row, string col, string value)
    {
        var cell = ws.Cell(row, col);
        cell.Value = value;
        cell.Style.Font.FontName = "Calibri";
        cell.Style.Font.FontSize = 9;
    }

    /// <summary>
    /// Sama seperti SetCell, tapi khusus untuk nilai angka yang perlu di-replace
    /// koma jadi titik dulu (mengikuti pola ku_mingguan.Replace(",", ".") di kode asli).
    /// </summary>
    private void SetCellNumeric(IXLWorksheet ws, int row, string col, string rawValue)
    {
        SetCell(ws, row, col, rawValue.Replace(",", "."));
    }


    protected void btnSerach_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlreport.SelectedValue == "1")
            {
                // ================= AMBIL TANGGAL SEKARANG =================
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                // ================= AMBIL DATA TUNGGAKAN DETAIL =================
                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
                varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));

                if (ddltampilkan.SelectedValue == "1")
                {
                    varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
                }
                else
                {
                    varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAILX1", typeof(string));
                }
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                dt2.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", varx, "constrmf");

                if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                {
                    XLWorkbook wb = new XLWorkbook();
                    string name = ddlmarketing.SelectedItem.Text;

                    var worksheet = wb.Worksheets.Add(name);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    worksheet.PageSetup.Margins.Top = 0.4;
                    worksheet.PageSetup.Margins.Left = 0.3;
                    worksheet.PageSetup.Margins.Right = 0.3;
                    worksheet.PageSetup.Margins.Bottom = 0.5;
                    worksheet.PageSetup.Margins.Header = 0.3;
                    worksheet.PageSetup.Margins.Footer = 0.3;
                    worksheet.RowHeight = 13;

                    string ku_mingguan;

                    // ---------- Border header (row 7) ----------
                    // [FIX] Sebelumnya border ditarik sampai kolom 18, padahal kolom yang
                    // benar-benar dipakai di laporan ini hanya sampai M (kolom 13, "jangka").
                    SetFullBorder(worksheet, 7, 1, 13);

                    // ---------- Info Laporan ----------
                    SetHeaderCell(worksheet, "A1", "LAPORAN LIST TUNGGAKAN MARKETING ");
                    SetHeaderCell(worksheet, "A2", "Periode");
                    SetHeaderCell(worksheet, "A3", "Product : " + ddlproduk.SelectedItem.Text);
                    SetHeaderCell(worksheet, "A4", "Cabang : " + ddlcabang.SelectedItem.Text);
                    SetHeaderCell(worksheet, "C2", txtTglL.Text);

                    string namamarketing = ddlmarketing.SelectedValue == ddlmarketing2.SelectedValue ? "" : " s.d. " + ddlmarketing2.SelectedItem.Text;
                    SetHeaderCell(worksheet, "A5", "Marketing : " + ddlmarketing.SelectedItem.Text + namamarketing);

                    // ---------- Header Tabel (row 7) ----------
                    SetHeaderCell(worksheet, "A7", "No.");
                    SetHeaderCell(worksheet, "B7", "No. Rekening");
                    SetHeaderCell(worksheet, "C7", "Sumber Dana");
                    SetHeaderCell(worksheet, "D7", "Hari");
                    SetHeaderCell(worksheet, "E7", "Plafon");
                    SetHeaderCell(worksheet, "F7", "Saldo Akhir");
                    SetHeaderCell(worksheet, "G7", "Terbayar");
                    SetHeaderCell(worksheet, "H7", "Tunggakan");
                    SetHeaderCell(worksheet, "I7", "Tung.Pokok");
                    SetHeaderCell(worksheet, "J7", "Tung.Bunga");
                    SetHeaderCell(worksheet, "K7", "Rasio");
                    SetHeaderCell(worksheet, "L7", "Cadangan");
                    SetHeaderCell(worksheet, "M7", "T");
                    // [DIHAPUS] Header Tgl JTH / Tgl Tagih / Catatan / TagihBlmLunas / JtpBlmLunas
                    // (kolom M-Q) sudah tidak dipakai lagi karena datanya juga sudah kamu comment.

                    // ---------- Isi Data ----------
                    int b = 7;
                    int p = 0;

                    for (int x = 0; x < dt2.ListDataset.Tables[0].Rows.Count; x++)
                    {
                        b = b + 1;
                        p = p + 1;

                        // [FIX] Border data hanya sampai kolom M (13), bukan sampai 18.
                        SetRowBorder(worksheet, b, 1, 13);

                        SetCell(worksheet, b, "A", p.ToString());
                        SetCell(worksheet, b, "B", "'" + dt2.ListDataset.Tables[0].Rows[x]["no_rekening"].ToString());
                        SetCell(worksheet, b, "C", dt2.ListDataset.Tables[0].Rows[x]["NamaBank"].ToString());

                        // worksheet.Cell(b, "D") sengaja dikosongkan (hari_tagih di-comment dari awal)

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        SetCellNumeric(worksheet, b, "E", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                        SetCellNumeric(worksheet, b, "F", ku_mingguan);

                        SetCell(worksheet, b, "G", dt2.ListDataset.Tables[0].Rows[x]["terbayar"].ToString());
                        SetCell(worksheet, b, "H", dt2.ListDataset.Tables[0].Rows[x]["tunggakan"].ToString());

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                        SetCellNumeric(worksheet, b, "I", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                        SetCellNumeric(worksheet, b, "J", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                        SetCellNumeric(worksheet, b, "K", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["by_cadangan"].ToString();
                        SetCellNumeric(worksheet, b, "L", ku_mingguan);

                        SetCell(worksheet, b, "M", dt2.ListDataset.Tables[0].Rows[x]["jangka"].ToString());
                        // [DIHAPUS] pengisian kolom N, O, P, Q (tgltagihawal, catatan,
                        // tgltagihawaltgh, tgljthtempotgh) sudah tidak dipakai lagi.

                        worksheet.Row(b).Height = 12;
                    }

                    // ---------- Baris Total ----------
                    int pakhir = 8 + p;

                    // [FIX] Border total hanya sampai kolom M (13).
                    SetRowBorder(worksheet, pakhir, 1, 13);

                    SetCell(worksheet, pakhir, "D", "Total");
                    worksheet.Cell(pakhir, "E").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "E").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "F").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "F").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "I").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "I").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "J").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "J").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "K").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "K").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "L").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "L").Style.Font.FontSize = 9;

                    worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E8:E" + b + ")";
                    worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F8:F" + b + ")";
                    worksheet.Cell(pakhir, "I").FormulaA1 = "=SUM(I8:I" + b + ")";
                    worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J8:J" + b + ")";
                    worksheet.Cell(pakhir, "L").FormulaA1 = "=SUM(L8:L" + b + ")";
                    worksheet.Cell(pakhir, "K").FormulaA1 = "(I" + pakhir + "/f" + pakhir + ")*100";

                    // ---------- Number Format ----------
                    worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";   // E - Plafon
                    worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";   // F - Saldo Akhir
                    worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";   // I - Tung.Pokok
                    worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";  // J - Tung.Bunga
                    worksheet.Column(11).Style.NumberFormat.Format = "#,##0.00";   // K - Rasio
                    worksheet.Column(12).Style.NumberFormat.Format = "_(#,##0_)";  // L - Cadangan
                    worksheet.Column(13).Style.NumberFormat.Format = "0";          // [FIX] M = jangka (angka), SEBELUMNYA "dd/mm/yyyy" (salah, bikin muncul tanggal 1900)
                                                                                   // [DIHAPUS] format tanggal untuk kolom 14, 16, 17 (N, P, Q) - sudah tidak dipakai.

                    // ---------- Lebar Kolom ----------
                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 11;
                    worksheet.Column(3).Width = 8;
                    worksheet.Column(4).Width = 5.71;
                    worksheet.Column(5).Width = 9.43;
                    worksheet.Column(6).Width = 9.71;
                    worksheet.Column(7).Width = 2.14;
                    worksheet.Column(8).Width = 2.57;
                    worksheet.Column(9).Width = 8.43;
                    worksheet.Column(10).Width = 8.14;
                    worksheet.Column(11).Width = 5;
                    worksheet.Column(12).Width = 8.29;
                    worksheet.Column(13).Width = 8.14;
                    // [DIHAPUS] Width kolom 14-18 (N, O, P, Q, R) - sudah tidak dipakai.

                    for (int r = 1; r <= 9; r++)
                    {
                        worksheet.Row(r).Height = 12; // [BARU] disederhanakan dari 9 baris Row(x).Height = 12 berulang
                    }

                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                    worksheet.PageSetup.Margins.Top = 0.31811;
                    worksheet.PageSetup.Margins.Left = 0.314961;
                    worksheet.PageSetup.Margins.Right = 0.314961;
                    worksheet.PageSetup.Margins.Bottom = 0.11811;
                    worksheet.PageSetup.Margins.Header = 0;
                    worksheet.PageSetup.Margins.Footer = 0;

                    // ---------- Nama File & Download ----------
                    string report = "";
                    if (ddlproduk.SelectedValue == "35")
                    {
                        report = "Report Tunggakan Pinjaman Pensiun " + ddlmarketing.SelectedItem.Text.ToString() + ".xlsx";
                    }
                    else if (ddlproduk.SelectedValue == "3B")
                    {
                        report = "Report Listtagihan Bulanan " + ddlmarketing.SelectedItem.Text.ToString() + ".xlsx";
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + report + "");
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            else if (ddlreport.SelectedValue == "2")
            {
                // ================= AMBIL TANGGAL SEKARANG =================
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                XLWorkbook wb = new XLWorkbook();

                // ================= AMBIL DATA REKAP TUNGGAKAN =================
                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
                varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, "ALL", typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TUNGGAKANREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                dt2.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", varx, "constrmf");

                if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                {
                    string name = "REKAP TUNGGAKAN";
                    var worksheet = wb.Worksheets.Add(name);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    worksheet.PageSetup.Margins.Top = 0.4;
                    worksheet.PageSetup.Margins.Left = 0.3;
                    worksheet.PageSetup.Margins.Right = 0.3;
                    worksheet.PageSetup.Margins.Bottom = 0.5;
                    worksheet.PageSetup.Margins.Header = 0.3;
                    worksheet.PageSetup.Margins.Footer = 0.3;
                    worksheet.RowHeight = 13;

                    string ku_mingguan;

                    // ---------- Border header (row 7) ----------
                    SetFullBorder(worksheet, 7, 1, 10); // kolom A-J

                    // ---------- Info Laporan ----------
                    SetHeaderCell(worksheet, "A1", "LAPORAN LIST REKAP TUNGGAKAN MARKETING ");
                    SetHeaderCell(worksheet, "A2", "Periode");
                    SetHeaderCell(worksheet, "A3", "Produk");
                    SetHeaderCell(worksheet, "A4", "Cabang");
                    SetHeaderCell(worksheet, "A5", "Marketing");
                    SetHeaderCell(worksheet, "C2", "'" + txtTglL.Text);
                    SetHeaderCell(worksheet, "C3", "All - All");
                    SetHeaderCell(worksheet, "C4", ddlcabang.SelectedItem.Text);
                    SetHeaderCell(worksheet, "C5", "All - All");

                    // ---------- Header Tabel (row 7) ----------
                    SetHeaderCell(worksheet, "A7", "No.");
                    SetHeaderCell(worksheet, "B7", "Marketing");
                    SetHeaderCell(worksheet, "C7", "Jml Nasabah");
                    SetHeaderCell(worksheet, "D7", "Plafon");
                    SetHeaderCell(worksheet, "E7", "Saldo Akhir");
                    SetHeaderCell(worksheet, "F7", "Tung.Pokok");
                    SetHeaderCell(worksheet, "G7", "Tung.Bunga");
                    SetHeaderCell(worksheet, "H7", "Tung. PJT");
                    SetHeaderCell(worksheet, "I7", "Rasio");
                    SetHeaderCell(worksheet, "J7", "Cadangan");

                    // ---------- Isi Data ----------
                    int b = 7;
                    int p = 0;
                    int XYZ = 0;

                    for (int x = 0; x < dt2.ListDataset.Tables[0].Rows.Count; x++)
                    {
                        b = b + 1;
                        p = p + 1;

                        SetRowBorder(worksheet, b, 1, 10);

                        SetCell(worksheet, b, "A", p.ToString());
                        SetCell(worksheet, b, "B", "'" + dt2.ListDataset.Tables[0].Rows[x]["ao"].ToString());
                        SetCell(worksheet, b, "C", dt2.ListDataset.Tables[0].Rows[x]["jumlah_nasabah"].ToString());

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        SetCellNumeric(worksheet, b, "D", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                        SetCellNumeric(worksheet, b, "E", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                        SetCellNumeric(worksheet, b, "F", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                        SetCellNumeric(worksheet, b, "G", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok_jt"].ToString();
                        SetCellNumeric(worksheet, b, "H", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                        SetCellNumeric(worksheet, b, "I", ku_mingguan);

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["by_cadangan"].ToString();
                        SetCellNumeric(worksheet, b, "J", ku_mingguan);

                        worksheet.Row(b).Height = 12;

                        if (XYZ == 0)
                        {
                            if (dt2.ListDataset.Tables[0].Rows[x]["xGroup"].ToString() == "1")
                            {
                                XYZ = b - 1;
                            }
                        }
                    }
                    if (XYZ == 0)
                    {
                        XYZ = b;
                    }

                    // ---------- Baris Total ----------
                    int pakhir = 8 + p;

                    SetRowBorder(worksheet, pakhir, 1, 10);

                    SetCell(worksheet, pakhir, "B", "Total");
                    worksheet.Cell(pakhir, "C").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "C").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "D").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "D").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "E").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "E").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "F").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "F").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "G").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "G").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "H").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "H").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "I").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "I").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "J").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "J").Style.Font.FontSize = 9;

                    worksheet.Cell(pakhir, "C").FormulaA1 = "=SUM(C8:C" + XYZ + ")";
                    worksheet.Cell(pakhir, "D").FormulaA1 = "=SUM(D8:D" + XYZ + ")";
                    worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E8:E" + XYZ + ")";
                    worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F8:F" + XYZ + ")";
                    worksheet.Cell(pakhir, "G").FormulaA1 = "=SUM(G8:G" + XYZ + ")";
                    worksheet.Cell(pakhir, "H").FormulaA1 = "=SUM(H8:H" + XYZ + ")";
                    worksheet.Cell(pakhir, "I").FormulaA1 = "(f" + pakhir + "/e" + pakhir + ")*100";
                    worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J8:J" + XYZ + ")";

                    // ---------- Number Format ----------
                    worksheet.Column(3).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(4).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(7).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(9).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";

                    // ---------- Lebar Kolom ----------
                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 19.43;
                    worksheet.Column(3).Width = 4.57;
                    worksheet.Column(4).Width = 10.86;
                    worksheet.Column(5).Width = 10.86;
                    worksheet.Column(6).Width = 9.14;
                    worksheet.Column(7).Width = 9.14;
                    worksheet.Column(8).Width = 9.14;
                    worksheet.Column(9).Width = 5.86;
                    worksheet.Column(10).Width = 9.14;

                    for (int r = 1; r <= 9; r++)
                    {
                        worksheet.Row(r).Height = 12; // [BARU] disederhanakan
                    }

                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                    worksheet.PageSetup.Margins.Top = 0.11811;
                    worksheet.PageSetup.Margins.Left = 0.314961;
                    worksheet.PageSetup.Margins.Right = 0.314961;
                    worksheet.PageSetup.Margins.Bottom = 0.11811;
                    worksheet.PageSetup.Margins.Header = 0;
                    worksheet.PageSetup.Margins.Footer = 0;
                }

                string report2 = "Report Rekap Tunggakan" + xtanggal.ToString() + ".xlsx";

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=" + report2 + "");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
            else
            {
                // ================= LAPORAN GROUP DETAIL AO =================
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                XLWorkbook wb = new XLWorkbook();
                string name = "GROUP DETAIL AO";
                string kodenik, namanik;
                int b = 4;
                int p = 0;
                int t;

                var worksheet = wb.Worksheets.Add(name);
                worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                worksheet.PageSetup.Margins.Top = 0.4;
                worksheet.PageSetup.Margins.Left = 0.3;
                worksheet.PageSetup.Margins.Right = 0.3;
                worksheet.PageSetup.Margins.Bottom = 0.5;
                worksheet.PageSetup.Margins.Header = 0.3;
                worksheet.PageSetup.Margins.Footer = 0.3;
                worksheet.RowHeight = 13;

                SetHeaderCell(worksheet, "A1", "LAPORAN LIST TUNGGAKAN MARKETING ");
                SetHeaderCell(worksheet, "A2", "Periode");
                SetHeaderCell(worksheet, "A3", "Product : Produk ALL");
                SetHeaderCell(worksheet, "A4", "Cabang : " + ddlcabang.SelectedItem.Text);
                SetHeaderCell(worksheet, "C2", txtTglL.Text);

                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];
                var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "MARKETINGDTL", typeof(string));
                var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                var[2] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", var, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                    {
                        kodenik = ge.ListDataset.Tables[0].Rows[i]["kodenik"].ToString();
                        namanik = ge.ListDataset.Tables[0].Rows[i]["nama"].ToString();

                        DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
                        varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, kodenik, typeof(string));
                        varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                        varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
                        varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                        varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                        varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                        varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                        dt2.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", varx, "constrmf");

                        if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                        {
                            string ku_mingguan;

                            // ---------- Judul Group Marketing ----------
                            b = b + 3;
                            SetCell(worksheet, b, "A", "Marketing : " + namanik);

                            b = b + 2;

                            // [FIX] Sebelumnya ada bug "worksheet.Cell(b, b)" untuk border kiri/kanan
                            // header group (harusnya kolom tetap, bukan ikut nilai b/row).
                            // [FIX] Border header group hanya sampai kolom L (12), bukan sampai 17,
                            // karena kolom M-Q sudah tidak dipakai lagi.
                            SetFullBorder(worksheet, b, 1, 12);

                            SetCell(worksheet, b, "A", "No.");
                            SetCell(worksheet, b, "B", "No. Rekening");
                            SetCell(worksheet, b, "C", "Nama Nasabah");
                            SetCell(worksheet, b, "D", "Hari");
                            SetCell(worksheet, b, "E", "Plafon");
                            SetCell(worksheet, b, "F", "Saldo Akhir");
                            SetCell(worksheet, b, "G", "Terbayar");
                            SetCell(worksheet, b, "H", "Tunggakan");
                            SetCell(worksheet, b, "I", "Tung.Pokok");
                            SetCell(worksheet, b, "J", "Tung.Bunga");
                            SetCell(worksheet, b, "K", "Rasio");
                            SetCell(worksheet, b, "L", "Cadangan");
                            // [DIHAPUS] header Tgl JTH / Tgl Tagih / Catatan / TagihBlmLunas /
                            // JtpBlmLunas (kolom M-Q) - sudah tidak dipakai.

                            t = b + 1;

                            for (int x = 0; x < dt2.ListDataset.Tables[0].Rows.Count; x++)
                            {
                                b = b + 1;
                                p = p + 1;

                                SetRowBorder(worksheet, b, 1, 12);

                                SetCell(worksheet, b, "A", p.ToString());
                                SetCell(worksheet, b, "B", "'" + dt2.ListDataset.Tables[0].Rows[x]["no_rekening"].ToString());
                                SetCell(worksheet, b, "C", dt2.ListDataset.Tables[0].Rows[x]["NamaBank"].ToString());

                                // worksheet.Cell(b, "D") sengaja dikosongkan (hari_tagih di-comment dari awal)

                                // [FIX] SEBELUMNYA data ditulis mulai dari kolom D (plafon di D,
                                // bakidb di E, dst) padahal header sudah benar mulai dari E (Plafon).
                                // Ini bikin semua data geser 1 kolom ke kiri, dan yang paling parah
                                // kolom "rasio" & "by_cadangan" SAMA-SAMA ditulis ke kolom K, jadi
                                // nilai rasio ketimpa oleh cadangan (rasio jadi hilang di laporan).
                                // Sekarang disamakan persis dengan pola blok pertama yang sudah benar.
                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                                SetCellNumeric(worksheet, b, "E", ku_mingguan);   // [FIX] E, sebelumnya D

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                                SetCellNumeric(worksheet, b, "F", ku_mingguan);   // [FIX] F, sebelumnya E

                                SetCell(worksheet, b, "G", dt2.ListDataset.Tables[0].Rows[x]["terbayar"].ToString());  // [FIX] G, sebelumnya F
                                SetCell(worksheet, b, "H", dt2.ListDataset.Tables[0].Rows[x]["tunggakan"].ToString()); // [FIX] H, sebelumnya G

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                                SetCellNumeric(worksheet, b, "I", ku_mingguan);   // [FIX] I, sebelumnya H

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                                SetCellNumeric(worksheet, b, "J", ku_mingguan);   // [FIX] J, sebelumnya I

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                                SetCellNumeric(worksheet, b, "K", ku_mingguan);   // K = Rasio (benar, tidak lagi ketimpa)

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["by_cadangan"].ToString();
                                SetCellNumeric(worksheet, b, "L", ku_mingguan);   // [FIX] L, SEBELUMNYA ditulis ke K juga (menimpa rasio)

                                worksheet.Row(b).Height = 12;
                            }

                            // ---------- Baris Total per Group ----------
                            int pakhir = 1 + b;

                            SetRowBorder(worksheet, pakhir, 1, 12);

                            SetCell(worksheet, pakhir, "D", "Total");
                            worksheet.Cell(pakhir, "E").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "E").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "F").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "F").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "I").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "I").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "J").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "J").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "K").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "K").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "L").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "L").Style.Font.FontSize = 9;

                            worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E" + t + ":E" + b + ")";
                            worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F" + t + ":F" + b + ")";
                            worksheet.Cell(pakhir, "I").FormulaA1 = "=SUM(I" + t + ":I" + b + ")";
                            worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J" + t + ":J" + b + ")";
                            worksheet.Cell(pakhir, "L").FormulaA1 = "=SUM(L" + t + ":L" + b + ")";
                            worksheet.Cell(pakhir, "K").FormulaA1 = "(I" + pakhir + "/f" + pakhir + ")*100";
                        }
                    }
                }

                // ---------- Number Format ----------
                worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";   // E - Plafon
                worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";   // F - Saldo Akhir
                worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";   // I - Tung.Pokok
                worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";  // J - Tung.Bunga
                worksheet.Column(11).Style.NumberFormat.Format = "#,##0.00";   // K - Rasio
                worksheet.Column(12).Style.NumberFormat.Format = "_(#,##0_)";  // L - Cadangan
                                                                               // [DIHAPUS] format tanggal untuk kolom 13, 14, 16, 17 (M, N, P, Q) - sudah tidak dipakai.

                // ---------- Lebar Kolom ----------
                worksheet.Column(1).Width = 4;
                worksheet.Column(2).Width = 11;
                worksheet.Column(3).Width = 8;
                worksheet.Column(4).Width = 5.71;
                worksheet.Column(5).Width = 9.43;
                worksheet.Column(6).Width = 9.71;
                worksheet.Column(7).Width = 2.14;
                worksheet.Column(8).Width = 2.57;
                worksheet.Column(9).Width = 8.43;
                worksheet.Column(10).Width = 8.14;
                worksheet.Column(11).Width = 5;
                worksheet.Column(12).Width = 8.29;
                // [DIHAPUS] Width kolom 13-17 (M, N, O, P, Q) - sudah tidak dipakai.

                for (int r = 1; r <= 9; r++)
                {
                    worksheet.Row(r).Height = 12; // [BARU] disederhanakan
                }

                worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                worksheet.PageSetup.Margins.Top = 0.31811;
                worksheet.PageSetup.Margins.Left = 0.314961;
                worksheet.PageSetup.Margins.Right = 0.314961;
                worksheet.PageSetup.Margins.Bottom = 0.11811;
                worksheet.PageSetup.Margins.Header = 0;
                worksheet.PageSetup.Margins.Footer = 0;

                string report3 = "Report Tunggakan AO GABUNGAN.xlsx";

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=" + report3 + "");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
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
                // Response.End() memang sengaja melempar ThreadAbortException - diabaikan di sini.
            }
        }
    }



    protected void lnkCari_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlreport.SelectedValue == "1")
            {
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
                varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", varx, "constrmf");

                //ge.ListDataset.Tables[0].DefaultView.Sort = "tgl_due ASC";


                GRDataList.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                GRDataList.DataBind();

                GRDataList.UseAccessibleHeader = true;
                GRDataList.HeaderRow.TableSection = TableRowSection.TableHeader;
                Pnllist.Visible = true;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);





            }
            else
            {


                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
                varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TUNGGAKANREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN_OBS", varx, "constrmf");
                //ge.ListDataset.Tables[0].DefaultView.Sort = "status_wo,ao asc";


                GRDataRekap.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                GRDataRekap.DataBind();

                GRDataRekap.UseAccessibleHeader = true;
                GRDataRekap.HeaderRow.TableSection = TableRowSection.TableHeader;
                PnlFront.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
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

                //rprt.Close();
                //rprt.Dispose();
            }
        }
    }




    //protected void lnkCari_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (ddlreport.SelectedValue == "1")
    //        {
    //            datagrid.Visible = true;
    //            divlist.Visible = true;
    //            divrekap.Visible = false;

    //            GRDataList.Visible = true;
    //            GRDataRekap.Visible = false;

    //            DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
    //            ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
    //            DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

    //            DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[8];
    //            varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
    //            varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
    //            varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
    //            varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
    //            varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
    //            varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
    //            varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
    //            varx[7] = gb.CreateSPParameter("@marketing2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
    //            ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN", varx, "constrmf");
    //            dt2.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN", varx, "constrmf");
    //            if (ge.ListDataset.Tables[0].Rows.Count > 0)
    //            {
    //                decimal jmlanggota, plafon, saldoakhir, tunpokok, tungbunga, tungpjt, rasio, cadangan;
    //                int totaljmlanggota = 0, totalplafon = 0, totalsaldoakhir = 0, totaltunpokok = 0, totaltungbunga = 0, totaltungpjt = 0, totalcadangan = 0;
    //                decimal totalrasio = 0;
    //                jmlanggota = 0;
    //                plafon = 0;
    //                saldoakhir = 0;
    //                tunpokok = 0;
    //                tungbunga = 0;
    //                tungpjt = 0;
    //                rasio = 0;
    //                cadangan = 0;
    //                int sum = 0;
    //                foreach (DataRow dr in dt2.ListDataset.Tables[0].Rows)
    //                {
    //                    totalplafon += Convert.ToInt32(dr["plafon"]);
    //                    totalsaldoakhir += Convert.ToInt32(dr["bakidb"]);
    //                    totaltunpokok += Convert.ToInt32(dr["tung_pokok"]);
    //                    totaltungbunga += Convert.ToInt32(dr["tung_bunga"]);
    //                    totaltungpjt += Convert.ToInt32(dr["tung_pokok_jt"]);

    //                    totalcadangan += Convert.ToInt32(dr["by_cadangan"]);
    //                }
    //                totalrasio = (totaltunpokok / totalsaldoakhir) * 100;

    //                txtplafon.Text = string.Format("{0:N2}", decimal.Parse(totalplafon.ToString()));
    //                txtsalakhir.Text = string.Format("{0:N2}", decimal.Parse(totalsaldoakhir.ToString()));
    //                txttungpokok.Text = string.Format("{0:N2}", decimal.Parse(totaltunpokok.ToString()));
    //                txttungbunga.Text = string.Format("{0:N2}", decimal.Parse(totaltungbunga.ToString()));
    //                txttungpjt.Text = string.Format("{0:N2}", decimal.Parse(totaltungpjt.ToString()));
    //                txtrasio.Text = totalrasio.ToString();
    //                txtcadangan.Text = string.Format("{0:N2}", decimal.Parse(totalcadangan.ToString()));


    //                GRDataList.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
    //                GRDataList.AllowPaging = false;
    //                GRDataList.DataBind();

    //                GRDataList.UseAccessibleHeader = true;
    //                GRDataList.HeaderRow.TableSection = TableRowSection.TableHeader;
    //                GRDataList.SetPageIndex(1);
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data Masih Kosong, silahkan hubungi Pusat jika ada!!');", true);
    //            }
    //        }
    //        else    //REKAP
    //        {
    //            datagrid.Visible = true;
    //            divlist.Visible = false;
    //            divrekap.Visible = true;

    //            GRDataList.Visible = false;
    //            GRDataRekap.Visible = true;

    //            DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
    //            ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
    //            DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

    //            DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[7];
    //            varx[0] = gb.CreateSPParameter("@marketing", ParameterDirection.Input, SqlDbType.VarChar, 30, "ALL", typeof(string));
    //            varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
    //            varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TUNGGAKANREKAP", typeof(string));
    //            varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
    //            varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
    //            varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
    //            varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
    //            dt2.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN", varx, "constrmf");
    //            ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN", varx, "constrmf");
    //            if (dt2.ListDataset.Tables[0].Rows.Count > 0)
    //            {
    //                decimal jmlanggota, plafon, saldoakhir, tunpokok, tungbunga, tungpjt, rasio, cadangan;
    //                int totaljmlanggota = 0, totalplafon = 0, totalsaldoakhir = 0, totaltunpokok = 0, totaltungbunga = 0, totaltungpjt = 0, totalcadangan = 0;
    //                decimal totalrasio = 0;
    //                jmlanggota = 0;
    //                plafon = 0;
    //                saldoakhir = 0;
    //                tunpokok = 0;
    //                tungbunga = 0;
    //                tungpjt = 0;
    //                rasio = 0;
    //                cadangan = 0;
    //                int sum = 0;
    //                foreach (DataRow dr in dt2.ListDataset.Tables[0].Rows)
    //                {
    //                    totalplafon += Convert.ToInt32(dr["plafon"]);
    //                    totalsaldoakhir += Convert.ToInt32(dr["bakidb"]);
    //                    totaltunpokok += Convert.ToInt32(dr["tung_pokok"]);
    //                    totaltungbunga += Convert.ToInt32(dr["tung_bunga"]);
    //                    totaltungpjt += Convert.ToInt32(dr["tung_pokok_jt"]);

    //                    totalcadangan += Convert.ToInt32(dr["by_cadangan"]);
    //                    totaljmlanggota += Convert.ToInt32(dr["jumlah_nasabah"]);
    //                }
    //                totalrasio = (totaltunpokok / totalsaldoakhir) * 100;

    //                txtjmlnasabah.Text = totaljmlanggota.ToString();
    //                txtplafon.Text = string.Format("{0:N2}", decimal.Parse(totalplafon.ToString()));
    //                txtsalakhir.Text = string.Format("{0:N2}", decimal.Parse(totalsaldoakhir.ToString()));
    //                txttungpokok.Text = string.Format("{0:N2}", decimal.Parse(totaltunpokok.ToString()));
    //                txttungbunga.Text = string.Format("{0:N2}", decimal.Parse(totaltungbunga.ToString()));
    //                txttungpjt.Text = string.Format("{0:N2}", decimal.Parse(totaltungpjt.ToString()));
    //                txtrasio.Text = totalrasio.ToString();
    //                txtcadangan.Text = string.Format("{0:N2}", decimal.Parse(totalcadangan.ToString()));


    //                GRDataRekap.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
    //                GRDataRekap.AllowPaging = false;
    //                GRDataRekap.DataBind();

    //                GRDataRekap.UseAccessibleHeader = true;
    //                GRDataRekap.HeaderRow.TableSection = TableRowSection.TableHeader;
    //                GRDataRekap.SetPageIndex(1);
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data belum ada, jika ada kesalahan hubungi pusat.');", true);
    //            }
    //        }
    //    }
    //    catch (Exception X)
    //    {
    //        if (X.Message != "Thread was being aborted.")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
    //        }
    //        else
    //        {

    //            //rprt.Close();
    //            //rprt.Dispose();
    //        }
    //    }
    //}



    decimal xtotalplafon = 0, xtotalsaldoakhir = 0, xtotaltunpokok = 0, xtotaltungbunga = 0, xtotaltungpjt = 0, xtotalcadangan = 0, xtotalrasio = 0, xtotaljmlanggota = 0,
            xtotalterbayar = 0, xtotaltunggakan = 0;

    protected void GRDataRekap_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "status_wo")) == "0")
                {


                    xtotalplafon += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "plafon"));
                    xtotalsaldoakhir += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "bakidb"));
                    xtotaltunpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "tung_pokok"));
                    xtotaltungbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "tung_bunga"));
                    xtotaltungpjt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "tung_pokok_jt"));

                    xtotalcadangan += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "by_cadangan"));

                    xtotaljmlanggota += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "jumlah_nasabah"));
                }


            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                xtotalrasio = (xtotaltunpokok / xtotalsaldoakhir) * 100;

                Label lbltotalanggota = (Label)e.Row.FindControl("lbltotalanggota");
                lbltotalanggota.Text = string.Format("{0:N0}", xtotaljmlanggota);

                Label lbltotalplafon = (Label)e.Row.FindControl("lbltotalplafon");
                lbltotalplafon.Text = string.Format("{0:N0}", xtotalplafon);

                Label lbltotalsaldolakhir = (Label)e.Row.FindControl("lbltotalsaldolakhir");
                lbltotalsaldolakhir.Text = string.Format("{0:N0}", xtotalsaldoakhir);

                Label lbltotaltungpokok = (Label)e.Row.FindControl("lbltotaltungpokok");
                lbltotaltungpokok.Text = string.Format("{0:N0}", xtotaltunpokok);

                Label lbltotaltungbunga = (Label)e.Row.FindControl("lbltotaltungbunga");
                lbltotaltungbunga.Text = string.Format("{0:N0}", xtotaltungbunga);

                Label lbltotaltungpjt = (Label)e.Row.FindControl("lbltotaltungpjt");
                lbltotaltungpjt.Text = string.Format("{0:N0}", xtotaltungpjt);

                Label lbltotalrasio = (Label)e.Row.FindControl("lbltotalrasio");
                lbltotalrasio.Text = string.Format("{0:N2}", xtotalrasio);

                Label lbltotalcadangan = (Label)e.Row.FindControl("lbltotalcadangan");
                lbltotalcadangan.Text = string.Format("{0:N0}", xtotalcadangan);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }

    }

    protected void GRDataList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                xtotalplafon += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "plafon"));
                xtotalsaldoakhir += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "bakidb"));
                xtotaltunpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "tung_pokok"));
                xtotaltungbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "tung_bunga"));

                xtotalcadangan += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "by_cadangan"));
                xtotalrasio = (xtotaltunpokok / xtotalsaldoakhir) * 100;

            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lbltotalplafon1 = (Label)e.Row.FindControl("lbltotalplafon1");
                lbltotalplafon1.Text = string.Format("{0:N0}", xtotalplafon);

                Label lbltotalsaldolakhir1 = (Label)e.Row.FindControl("lbltotalsaldolakhir1");
                lbltotalsaldolakhir1.Text = string.Format("{0:N0}", xtotalsaldoakhir);

                Label lbltotaltungpokok1 = (Label)e.Row.FindControl("lbltotaltungpokok1");
                lbltotaltungpokok1.Text = string.Format("{0:N0}", xtotaltunpokok);

                Label lbltotaltungbunga1 = (Label)e.Row.FindControl("lbltotaltungbunga1");
                lbltotaltungbunga1.Text = string.Format("{0:N0}", xtotaltungbunga);

                Label lbltotalrasio1 = (Label)e.Row.FindControl("lbltotalrasio1");
                lbltotalrasio1.Text = string.Format("{0:N2}", xtotalrasio);

                Label lbltotalcadangan1 = (Label)e.Row.FindControl("lbltotalcadangan1");
                lbltotalcadangan1.Text = string.Format("{0:N0}", xtotalcadangan);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }
}