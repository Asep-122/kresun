using DefaultClass;
using EntitiesClass;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Globalization;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ClosedXML.Excel;

public partial class Report_viewliststorting : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                datagrid.Visible = false;
                divlist.Visible = false;
                divrekap.Visible = false;
                GRDataRekap.Visible = false;
                GRDataList.Visible = false;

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
                ddlcabang.Items.Insert(0, new ListItem("ALL CABANG", "ALL"));
                //ddlcabang.SelectedValue = SessBranchID;

                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[4];
                var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var1[1] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var1[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                var1[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("SD_REPORT_SUMBERDANA", var1, "constrmf");

                ddlmarketing.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlmarketing.DataTextField = "namabank";
                ddlmarketing.DataValueField = "KodeBank";
                ddlmarketing.DataBind();
                //ddlmarketing.Items.Insert(0, new ListItem("ALL SUMBER DANA", "ALL"));



                DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[4];
                var2[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var2[1] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var2[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "PROGRAMPINJAMAN", typeof(string));
                var2[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("SD_REPORT_SUMBERDANA", var2, "constrmf");

                ddlprogrampinjaman.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlprogrampinjaman.DataTextField = "keterangan";
                ddlprogrampinjaman.DataValueField = "kode";
                ddlprogrampinjaman.DataBind();

                ddlprogrampinjaman.Items.Insert(0, new ListItem("ALL Program Pinjaman", "ALL"));


                DefaultClass.Global.SqlHelper[] var3 = new DefaultClass.Global.SqlHelper[4];
                var3[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var3[1] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var3[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "PRODUKGROUP", typeof(string));
                var3[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("SD_REPORT_SUMBERDANA", var3, "constrmf");

                ddlgroupPinjaman.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlgroupPinjaman.DataTextField = "keterangan";
                ddlgroupPinjaman.DataValueField = "kode";
                ddlgroupPinjaman.DataBind();

                ddlgroupPinjaman.Items.Insert(0, new ListItem("ALL Group Produk", "ALL"));


                DefaultClass.Global.SqlHelper[] var4 = new DefaultClass.Global.SqlHelper[4];
                var4[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var4[1] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var4[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "PRODUKKATEGORI", typeof(string));
                var4[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("SD_REPORT_SUMBERDANA", var4, "constrmf");

                ddlkategori.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlkategori.DataTextField = "keterangan";
                ddlkategori.DataValueField = "kode";
                ddlkategori.DataBind();

                ddlkategori.Items.Insert(0, new ListItem("ALL Kategori Produk", "ALL"));

                txtTglL.Text = DateTime.Now.ToString("dd-MM-yyyy");
                txtTglLto.Text = DateTime.Now.ToString("dd-MM-yyyy");
            }
        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);

            //gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }
    protected void ddlmarketing_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlreport.SelectedValue == "1")
        {
            ddlmarketing.Enabled = true;
            datagrid.Visible = false;
            divlist.Visible = false;
            divrekap.Visible = false;

            GRDataList.Visible = false;
            GRDataRekap.Visible = false;

            GRDataList.DataSource = null;
            GRDataList.DataBind();
            GRDataRekap.DataSource = null;
            GRDataRekap.DataBind();
        }
        else
        {
            ddlmarketing.Enabled = false;
            datagrid.Visible = false;
            divlist.Visible = false;
            divrekap.Visible = false;

            GRDataList.Visible = false;
            GRDataRekap.Visible = false;

            GRDataList.DataSource = null;
            GRDataList.DataBind();
            GRDataRekap.DataSource = null;
            GRDataRekap.DataBind();
        }
    }
    protected void btnSerach_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlreport.SelectedValue == "1")
            {
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@angs1", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTSTORTINGDETAIL", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@angs2", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglLto.Text, typeof(DateTime));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));


                dt2.ListDataset = gb.GetDataJustOutPut("SD_Storting", varx, "constrmf");
                if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                {
                    XLWorkbook wb = new XLWorkbook();
                    string huruf = "", deltax;
                    string huruf2, huruf1;

                    huruf = "";
                    int abjadlanjut = 65;
                    int abjadawal = 64;
                    string strAlphaawal = "";
                    string strAlphalanjut = "";
                    string alpha1 = "";
                    string alpha2 = "";
                    int x1 = 1;


                    string name;
                    //name=dt.Rows[i][0].;
                    name = ddlmarketing.SelectedItem.Text;


                    var worksheet = wb.Worksheets.Add(name);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    worksheet.PageSetup.Margins.Top = 0.4;
                    worksheet.PageSetup.Margins.Left = 0.3;
                    worksheet.PageSetup.Margins.Right = 0.3;
                    worksheet.PageSetup.Margins.Bottom = 0.5;

                    worksheet.PageSetup.Margins.Header = 0.3;
                    worksheet.PageSetup.Margins.Footer = 0.3;
                    worksheet.RowHeight = 13;
                    string hurufx = "";
                    int abjadlanjutx = 65;
                    int abjadawalx = 64;
                    string strAlphaawalx = "";
                    string strAlphalanjutx = "";
                    string alpha1x = "";
                    string alpha2x = "";

                    string xnama;
                    string groupx;
                    string noperkiraan;
                    string ku_mingguan;
                    //string tahunini



                    worksheet.Cell(7, 1).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 12).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 13).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 14).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 15).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 16).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 17).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 12).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 13).Style.Border.TopBorder = XLBorderStyleValues.Thin;

                    worksheet.Cell(7, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 12).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 13).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 14).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 15).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 16).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 17).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 12).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 13).Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    worksheet.Cell(7, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 12).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 13).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 14).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 15).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 12).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    //worksheet.Cell(7, 13).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(7, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 12).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 13).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 14).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 15).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 16).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 17).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell("A1").Value = "LAPORAN LIST STORTING SUMBER DANA ";
                    worksheet.Cell("A1").Style.Font.FontSize = 9;
                    worksheet.Cell("A1").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A2").Value = "Periode";
                    worksheet.Cell("A2").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A2").Style.Font.FontSize = 9;
                    worksheet.Cell("A3").Value = "Produk";
                    worksheet.Cell("A3").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A3").Style.Font.FontSize = 9;
                    worksheet.Cell("A4").Value = "Cabang";
                    worksheet.Cell("A4").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A4").Style.Font.FontSize = 9;
                    worksheet.Cell("A5").Value = "Marketing";
                    worksheet.Cell("A5").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A5").Style.Font.FontSize = 9;

                    worksheet.Cell("C2").Value = txtTglL.Text + " to " + txtTglLto.Text;
                    worksheet.Cell("C2").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C2").Style.Font.FontSize = 9;
                    worksheet.Cell("C3").Value = ddlproduk.SelectedItem.Text;
                    worksheet.Cell("C3").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C3").Style.Font.FontSize = 9;
                    worksheet.Cell("C4").Value = ddlcabang.SelectedItem.Text;
                    worksheet.Cell("C4").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C4").Style.Font.FontSize = 9;
                    worksheet.Cell("C5").Value = ddlmarketing.SelectedItem.Text;
                    worksheet.Cell("C5").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C5").Style.Font.FontSize = 9;


                    worksheet.Cell("A7").Value = "No.";
                    worksheet.Cell("A7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A7").Style.Font.FontSize = 9;

                    worksheet.Cell("B7").Value = "Cabang";
                    worksheet.Cell("B7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("B7").Style.Font.FontSize = 9;

                    worksheet.Cell("C7").Value = "No. Rekening";
                    worksheet.Cell("C7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C7").Style.Font.FontSize = 9;

                    worksheet.Cell("D7").Value = "No. PK";
                    worksheet.Cell("D7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("D7").Style.Font.FontSize = 9;

                    worksheet.Cell("E7").Value = "NIP";
                    worksheet.Cell("E7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("E7").Style.Font.FontSize = 9;

                    worksheet.Cell("F7").Value = "ProgramPinjaman";
                    worksheet.Cell("F7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("F7").Style.Font.FontSize = 9;

                    worksheet.Cell("G7").Value = "Group";
                    worksheet.Cell("G7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("G7").Style.Font.FontSize = 9;

                    worksheet.Cell("H7").Value = "Kategori";
                    worksheet.Cell("H7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("H7").Style.Font.FontSize = 9;

                    worksheet.Cell("I7").Value = "Nama Nasabah";
                    worksheet.Cell("I7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("I7").Style.Font.FontSize = 9;

                    worksheet.Cell("J7").Value = "Plafon";
                    worksheet.Cell("J7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("J7").Style.Font.FontSize = 9;

                    worksheet.Cell("K7").Value = "Pokok Sumber Dana";
                    worksheet.Cell("K7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("K7").Style.Font.FontSize = 9;

                    worksheet.Cell("L7").Value = "Bunga Sumber Dana";
                    worksheet.Cell("L7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("L7").Style.Font.FontSize = 9;

                    worksheet.Cell("M7").Value = "Total Sumber Dana";
                    worksheet.Cell("M7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("M7").Style.Font.FontSize = 9;

                    worksheet.Cell("N7").Value = "Pokok Debitur";
                    worksheet.Cell("N7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("N7").Style.Font.FontSize = 9;

                    worksheet.Cell("O7").Value = "Bunga Debitur";
                    worksheet.Cell("O7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("O7").Style.Font.FontSize = 9;

                    worksheet.Cell("P7").Value = "Total Debitur";
                    worksheet.Cell("P7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("P7").Style.Font.FontSize = 9;

                    worksheet.Cell("Q7").Value = "Fee Channelling";
                    worksheet.Cell("Q7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("Q7").Style.Font.FontSize = 9;


                    int b;
                    int p;
                    b = 7;
                    p = 0;


                    for (int x = 0; x < dt2.ListDataset.Tables[0].Rows.Count; x++)
                    {


                        b = b + 1;
                        p = p + 1;

                        worksheet.Cell(b, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 12).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 13).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 14).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 15).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 16).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 17).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


                        worksheet.Cell(b, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 12).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 13).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 14).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 15).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 16).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 17).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                        worksheet.Cell(b, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 12).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 13).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 14).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 15).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


                        worksheet.Cell(b, "A").Value = p;
                        worksheet.Cell(b, "A").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "A").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "B").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["nama_cabang"].ToString();
                        worksheet.Cell(b, "B").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "B").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "C").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["no_rekening"].ToString();
                        worksheet.Cell(b, "C").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "C").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "D").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["spk"].ToString();
                        worksheet.Cell(b, "D").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "D").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "E").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["nip"].ToString();
                        worksheet.Cell(b, "E").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "E").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "F").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["ProgramPinjaman"].ToString();
                        worksheet.Cell(b, "F").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "F").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "G").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["ProdukGroup"].ToString();
                        worksheet.Cell(b, "G").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "G").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "H").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["Produkkategori"].ToString();
                        worksheet.Cell(b, "H").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "H").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "I").Value = dt2.ListDataset.Tables[0].Rows[x]["nama_nasabah"].ToString();
                        worksheet.Cell(b, "I").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "I").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        worksheet.Cell(b, "J").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "J").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "J").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_pokok_sd"].ToString();
                        worksheet.Cell(b, "K").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "K").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "K").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_bunga_sd"].ToString();
                        worksheet.Cell(b, "L").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "L").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "L").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["total_SD"].ToString();
                        worksheet.Cell(b, "M").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "M").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "M").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_pokok"].ToString();
                        worksheet.Cell(b, "N").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "N").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "N").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_bunga"].ToString();
                        worksheet.Cell(b, "O").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "O").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "O").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["total_storting"].ToString();
                        worksheet.Cell(b, "P").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "P").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "P").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["feecha"].ToString();
                        worksheet.Cell(b, "Q").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "Q").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "Q").Style.Font.FontSize = 9;





                        worksheet.Row(b).Height = 12;




                    }

                    int pakhir = 0;

                    pakhir = 8 + p;

                    worksheet.Cell(pakhir, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 12).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 13).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 14).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 15).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 16).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 17).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(pakhir, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 12).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 13).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 14).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 15).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(pakhir, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 12).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 13).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 14).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 15).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 16).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 17).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(pakhir, "C").Value = "Total";
                    worksheet.Cell(pakhir, "C").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "C").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "J").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "J").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "K").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "K").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "L").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "L").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "M").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "M").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "N").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "N").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "O").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "O").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "P").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "P").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "Q").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "Q").Style.Font.FontSize = 9;


                    worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J8:J" + b + ")";
                    worksheet.Cell(pakhir, "K").FormulaA1 = "=SUM(K8:K" + b + ")";
                    worksheet.Cell(pakhir, "L").FormulaA1 = "=SUM(L8:L" + b + ")";
                    worksheet.Cell(pakhir, "M").FormulaA1 = "=SUM(M8:M" + b + ")";
                    worksheet.Cell(pakhir, "N").FormulaA1 = "=SUM(N8:N" + b + ")";
                    worksheet.Cell(pakhir, "O").FormulaA1 = "=SUM(O8:O" + b + ")";
                    worksheet.Cell(pakhir, "P").FormulaA1 = "=SUM(P8:P" + b + ")";
                    worksheet.Cell(pakhir, "Q").FormulaA1 = "=SUM(Q8:Q" + b + ")";


                    worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(11).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(12).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(13).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(14).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(15).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(16).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(17).Style.NumberFormat.Format = "_(#,##0_)";


                    //worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";



                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 18.02;
                    worksheet.Column(3).Width = 12.69;
                    worksheet.Column(4).Width = 22.57;
                    worksheet.Column(5).Width = 17.72;
                    worksheet.Column(6).Width = 25.6;
                    worksheet.Column(7).Width = 12.17;
                    worksheet.Column(8).Width = 9.9;
                    worksheet.Column(9).Width = 36.58;
                    worksheet.Column(10).Width = 13.56;
                    worksheet.Column(11).Width = 16.09;
                    worksheet.Column(12).Width = 16.09;
                    worksheet.Column(13).Width = 15.18;
                    worksheet.Column(14).Width = 15.18;
                    worksheet.Column(15).Width = 15.18;
                    worksheet.Column(16).Width = 15.18;
                    worksheet.Column(17).Width = 15.18;






                    worksheet.Row(1).Height = 12;
                    worksheet.Row(2).Height = 12;

                    worksheet.Row(3).Height = 12;
                    worksheet.Row(4).Height = 12;

                    worksheet.Row(5).Height = 12;
                    worksheet.Row(6).Height = 12;
                    worksheet.Row(7).Height = 12;
                    worksheet.Row(8).Height = 12;
                    worksheet.Row(9).Height = 12;


                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                    worksheet.PageSetup.Margins.Top = 0.11811;
                    worksheet.PageSetup.Margins.Left = 0.314961;
                    worksheet.PageSetup.Margins.Right = 0.314961;
                    worksheet.PageSetup.Margins.Bottom = 0.11811;

                    worksheet.PageSetup.Margins.Header = 0;
                    worksheet.PageSetup.Margins.Footer = 0;

                    // Set each particular border for the cell.

                    //int ro = 1;
                    //int co = 8;
                    ////worksheet.Cell(pakhir, "E").

                    //worksheet.Cell(ro, co).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


                    string report = "";
                    if (ddlproduk.SelectedValue == "35")
                    {
                        report = "Report List Storting SD " + ddlmarketing.SelectedItem.Text.ToString() + ".xlsx";
                    }
                    else if (ddlproduk.SelectedValue == "3B")
                    {
                        report = "Report List Storting Bulanan " + ddlmarketing.SelectedItem.Text.ToString() + ".xlsx";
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
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data Masih Kosong, silahkan hubungi Pusat jika ada!!');", true);
                }
            }
            else
            {
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());


                XLWorkbook wb = new XLWorkbook();
                string huruf = "", deltax;
                string huruf2, huruf1;

                huruf = "";
                int abjadlanjut = 65;
                int abjadawal = 64;
                string strAlphaawal = "";
                string strAlphalanjut = "";
                string alpha1 = "";
                string alpha2 = "";
                int x1 = 1;

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, "ALL", typeof(string));
                varx[1] = gb.CreateSPParameter("@angs1", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTSTORTINGREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@angs2", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglLto.Text, typeof(DateTime));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));


                dt2.ListDataset = gb.GetDataJustOutPut("SD_Storting", varx, "constrmf");
                if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                {
                    string name;
                    //name=dt.Rows[i][0].;
                    name = "REKAP STORTING";


                    var worksheet = wb.Worksheets.Add(name);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    worksheet.PageSetup.Margins.Top = 0.4;
                    worksheet.PageSetup.Margins.Left = 0.3;
                    worksheet.PageSetup.Margins.Right = 0.3;
                    worksheet.PageSetup.Margins.Bottom = 0.5;

                    worksheet.PageSetup.Margins.Header = 0.3;
                    worksheet.PageSetup.Margins.Footer = 0.3;
                    worksheet.RowHeight = 13;
                    string hurufx = "";
                    int abjadlanjutx = 65;
                    int abjadawalx = 64;
                    string strAlphaawalx = "";
                    string strAlphalanjutx = "";
                    string alpha1x = "";
                    string alpha2x = "";

                    string xnama;
                    string groupx;
                    string noperkiraan;
                    string ku_mingguan;
                    //string tahunini



                    worksheet.Cell(7, 1).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.TopBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(7, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(7, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;



                    worksheet.Cell(7, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell("A1").Value = "LAPORAN LIST REKAP STORTING SUMBER DANA ";
                    worksheet.Cell("A1").Style.Font.FontSize = 9;
                    worksheet.Cell("A1").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A2").Value = "Periode";
                    worksheet.Cell("A2").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A2").Style.Font.FontSize = 9;
                    worksheet.Cell("A3").Value = "Produk";
                    worksheet.Cell("A3").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A3").Style.Font.FontSize = 9;
                    worksheet.Cell("A4").Value = "Cabang";
                    worksheet.Cell("A4").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A4").Style.Font.FontSize = 9;
                    worksheet.Cell("A5").Value = "Sumber Dana";
                    worksheet.Cell("A5").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A5").Style.Font.FontSize = 9;



                    worksheet.Cell("C2").Value = "'" + txtTglL.Text + " To " + txtTglLto.Text;

                    worksheet.Cell("C2").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C2").Style.Font.FontSize = 9;
                    worksheet.Cell("C3").Value = "All - All";
                    worksheet.Cell("C3").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C3").Style.Font.FontSize = 9;
                    worksheet.Cell("C4").Value = ddlcabang.SelectedItem.Text;
                    worksheet.Cell("C4").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C4").Style.Font.FontSize = 9;
                    worksheet.Cell("C5").Value = "All - All";
                    worksheet.Cell("C5").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C5").Style.Font.FontSize = 9;


                    worksheet.Cell("A7").Value = "No.";
                    worksheet.Cell("A7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A7").Style.Font.FontSize = 9;

                    worksheet.Cell("B7").Value = "Sumber Dana";
                    worksheet.Cell("B7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("B7").Style.Font.FontSize = 9;


                    worksheet.Cell("C7").Value = "Jml Nasabah";
                    worksheet.Cell("C7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C7").Style.Font.FontSize = 9;

                    worksheet.Cell("D7").Value = "Plafon";
                    worksheet.Cell("D7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("D7").Style.Font.FontSize = 9;

                    worksheet.Cell("E7").Value = "Pokok Sumber Dana";
                    worksheet.Cell("E7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("E7").Style.Font.FontSize = 9;

                    worksheet.Cell("F7").Value = "Bunga Sumber Dana";
                    worksheet.Cell("F7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("F7").Style.Font.FontSize = 9;

                    worksheet.Cell("G7").Value = "Total Sumber Dana";
                    worksheet.Cell("G7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("G7").Style.Font.FontSize = 9;

                    worksheet.Cell("H7").Value = "Pokok Debitur";
                    worksheet.Cell("H7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("H7").Style.Font.FontSize = 9;

                    worksheet.Cell("I7").Value = "Bunga Debitur";
                    worksheet.Cell("I7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("I7").Style.Font.FontSize = 9;

                    worksheet.Cell("J7").Value = "TOTAL Debitur";
                    worksheet.Cell("J7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("J7").Style.Font.FontSize = 9;

                    worksheet.Cell("K7").Value = "Fee Channelling";
                    worksheet.Cell("K7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("K7").Style.Font.FontSize = 9;

                    int b;
                    int p;
                    b = 7;
                    p = 0;


                    for (int x = 0; x < dt2.ListDataset.Tables[0].Rows.Count; x++)
                    {


                        b = b + 1;
                        p = p + 1;

                        worksheet.Cell(b, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;



                        worksheet.Cell(b, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                        worksheet.Cell(b, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;



                        worksheet.Cell(b, "A").Value = p;
                        worksheet.Cell(b, "A").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "A").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "B").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["ao"].ToString();
                        worksheet.Cell(b, "B").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "B").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "C").Value = dt2.ListDataset.Tables[0].Rows[x]["jumlah_nasabah"].ToString();
                        worksheet.Cell(b, "C").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "C").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        worksheet.Cell(b, "D").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "D").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "D").Style.Font.FontSize = 9;



                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_pokok_sd"].ToString();
                        worksheet.Cell(b, "E").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "E").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "E").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_bunga_sd"].ToString();
                        worksheet.Cell(b, "F").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "F").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "F").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["total_SD"].ToString();
                        worksheet.Cell(b, "G").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "G").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "G").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_pokok"].ToString();
                        worksheet.Cell(b, "H").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "H").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "H").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["storting_bunga"].ToString();
                        worksheet.Cell(b, "I").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "I").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "I").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["total_storting"].ToString();
                        worksheet.Cell(b, "J").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "J").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "J").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["feecha"].ToString();
                        worksheet.Cell(b, "K").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "K").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "K").Style.Font.FontSize = 9;



                        worksheet.Row(b).Height = 12;




                    }

                    int pakhir = 0;

                    pakhir = 8 + p;

                    worksheet.Cell(pakhir, 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    worksheet.Cell(pakhir, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(pakhir, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                    worksheet.Cell(pakhir, "B").Value = "Total";
                    worksheet.Cell(pakhir, "B").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "B").Style.Font.FontSize = 9;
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
                    worksheet.Cell(pakhir, "K").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "K").Style.Font.FontSize = 9;


                    worksheet.Cell(pakhir, "C").FormulaA1 = "=SUM(C8:C" + b + ")";
                    worksheet.Cell(pakhir, "D").FormulaA1 = "=SUM(D8:D" + b + ")";
                    worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E8:E" + b + ")";
                    worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F8:F" + b + ")";
                    worksheet.Cell(pakhir, "G").FormulaA1 = "=SUM(G8:G" + b + ")";
                    worksheet.Cell(pakhir, "H").FormulaA1 = "=SUM(H8:H" + b + ")";
                    worksheet.Cell(pakhir, "I").FormulaA1 = "=SUM(I8:I" + b + ")";
                    worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J8:J" + b + ")";
                    worksheet.Cell(pakhir, "K").FormulaA1 = "=SUM(K8:K" + b + ")";



                    worksheet.Column(3).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(4).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(7).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(11).Style.NumberFormat.Format = "_(#,##0_)";
                    //worksheet.Column(13).Style.NumberFormat.Format = "dd/mm/yyyy";

                    //worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";



                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 19.43;
                    worksheet.Column(3).Width = 4.57;
                    worksheet.Column(4).Width = 14.56;
                    worksheet.Column(5).Width = 14.56;
                    worksheet.Column(6).Width = 14.56;
                    worksheet.Column(7).Width = 14.56;
                    worksheet.Column(8).Width = 14.56;
                    worksheet.Column(9).Width = 14.56;
                    worksheet.Column(10).Width = 14.56;
                    worksheet.Column(11).Width = 14.56;






                    worksheet.Row(1).Height = 12;
                    worksheet.Row(2).Height = 12;

                    worksheet.Row(3).Height = 12;
                    worksheet.Row(4).Height = 12;

                    worksheet.Row(5).Height = 12;
                    worksheet.Row(6).Height = 12;
                    worksheet.Row(7).Height = 12;
                    worksheet.Row(8).Height = 12;
                    worksheet.Row(9).Height = 12;


                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                    worksheet.PageSetup.Margins.Top = 0.11811;
                    worksheet.PageSetup.Margins.Left = 0.314961;
                    worksheet.PageSetup.Margins.Right = 0.314961;
                    worksheet.PageSetup.Margins.Bottom = 0.11811;

                    worksheet.PageSetup.Margins.Header = 0;
                    worksheet.PageSetup.Margins.Footer = 0;

                    // Set each particular border for the cell.

                    //int ro = 1;
                    //int co = 8;
                    ////worksheet.Cell(pakhir, "E").

                    //worksheet.Cell(ro, co).Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    string report = "";

                    report = "Report Rekap Storting SD" + xtanggal.ToString() + ".xlsx";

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
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data Masih Kosong, silahkan hubungi Pusat jika ada!!');", true);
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
                //rprt.Close();
                //rprt.Dispose();
            }
        }
    }
    protected void lnkCari_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlreport.SelectedValue == "1")
            {
                datagrid.Visible = true;
                divlist.Visible = true;
                divrekap.Visible = false;

                GRDataList.Visible = true;
                GRDataRekap.Visible = false;

                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@angs1", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTSTORTINGDETAIL", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@angs2", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglLto.Text, typeof(DateTime));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));

                //dt2.ListDataset = gb.GetDataJustOutPut("AR_Storting", varx, "constrmf");
                ge.ListDataset = gb.GetDataJustOutPut("SD_Storting", varx, "constrmf");
                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    GRDataList.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    GRDataList.AllowPaging = false;
                    GRDataList.DataBind();

                    GRDataList.UseAccessibleHeader = true;
                    GRDataList.HeaderRow.TableSection = TableRowSection.TableHeader;
                    GRDataList.SetPageIndex(1);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data Masih Kosong, silahkan hubungi Pusat jika ada!!');", true);
                }
            }
            else    //REKAP
            {
                datagrid.Visible = true;
                divlist.Visible = false;
                divrekap.Visible = true;

                GRDataList.Visible = false;
                GRDataRekap.Visible = true;

                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, "ALL", typeof(string));
                varx[1] = gb.CreateSPParameter("@angs1", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTSTORTINGREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@angs2", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglLto.Text, typeof(DateTime));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));

                //dt2.ListDataset = gb.GetDataJustOutPut("AR_Storting", varx, "constrmf");
                ge.ListDataset = gb.GetDataJustOutPut("SD_Storting", varx, "constrmf");
                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    GRDataRekap.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    GRDataRekap.AllowPaging = false;
                    GRDataRekap.DataBind();

                    GRDataRekap.UseAccessibleHeader = true;
                    GRDataRekap.HeaderRow.TableSection = TableRowSection.TableHeader;
                    GRDataRekap.SetPageIndex(1);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data belum ada, jika ada kesalahan hubungi pusat.');", true);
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
                //rprt.Close();
                //rprt.Dispose();
            }
        }
    }
    decimal xtotalplafon = 0, xtotaltunpokok = 0, xtotaltungbunga = 0, xtotaltarget = 0, xtotalstortpokok = 0, 
        xtotaljmlanggota = 0, xtotalstortbunga = 0, xtotalstorting = 0,xtotalfee = 0;
    protected void GRDataRekap_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                xtotaljmlanggota += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "jumlah_nasabah"));
                xtotalplafon += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "plafon"));

                xtotaltunpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_pokok_sd"));
                xtotaltungbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_bunga_sd"));
                xtotaltarget += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "total_SD"));

                xtotalstortpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_pokok"));
                xtotalstortbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_bunga"));
                xtotalstorting += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "total_storting"));
                xtotalfee += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "feecha"));

            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {

                Label lbltotalanggota = (Label)e.Row.FindControl("lbltotalanggota");
                lbltotalanggota.Text = string.Format("{0:N0}", xtotaljmlanggota);

                Label lbltotalplafon = (Label)e.Row.FindControl("lbltotalplafon");
                lbltotalplafon.Text = string.Format("{0:N0}", xtotalplafon);

                Label lbltotaltungpokok = (Label)e.Row.FindControl("lbltotaltungpokok");
                lbltotaltungpokok.Text = string.Format("{0:N0}", xtotaltunpokok);

                Label lbltotaltungbunga = (Label)e.Row.FindControl("lbltotaltungbunga");
                lbltotaltungbunga.Text = string.Format("{0:N0}", xtotaltungbunga);

                Label lblsumtarget = (Label)e.Row.FindControl("lblsumtarget");
                lblsumtarget.Text = string.Format("{0:N0}", xtotaltarget);

                Label lbltotalstortpokok = (Label)e.Row.FindControl("lbltotalstortpokok");
                lbltotalstortpokok.Text = string.Format("{0:N0}", xtotalstortpokok);

                Label lbltotalstortbunga = (Label)e.Row.FindControl("lbltotalstortbunga");
                lbltotalstortbunga.Text = string.Format("{0:N0}", xtotalstortbunga);

                Label lbltotalstorting = (Label)e.Row.FindControl("lbltotalstorting");
                lbltotalstorting.Text = string.Format("{0:N0}", xtotalstorting);

                Label lbltotalfeex = (Label)e.Row.FindControl("lbltotalfeex");
                lbltotalfeex.Text = string.Format("{0:N0}", xtotalfee);

                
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

                xtotaltunpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_pokok_sd"));
                xtotaltungbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_bunga_sd"));
                xtotaltarget += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "total_SD"));

                xtotalstortpokok += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_pokok"));
                xtotalstortbunga += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "storting_bunga"));
                xtotalstorting += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "total_storting"));
               xtotalfee += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "feecha"));
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lbltotalplafon1 = (Label)e.Row.FindControl("lbltotalplafon1");
                lbltotalplafon1.Text = string.Format("{0:N0}", xtotalplafon);

                Label lbltotaltungpokok1 = (Label)e.Row.FindControl("lbltotaltungpokok1");
                lbltotaltungpokok1.Text = string.Format("{0:N0}", xtotaltunpokok);

                Label lbltotaltungbunga1 = (Label)e.Row.FindControl("lbltotaltungbunga1");
                lbltotaltungbunga1.Text = string.Format("{0:N0}", xtotaltungbunga);

                Label lblsumtarget1 = (Label)e.Row.FindControl("lblsumtarget1");
                lblsumtarget1.Text = string.Format("{0:N0}", xtotaltarget);

                Label lbltotalstortpokok1 = (Label)e.Row.FindControl("lbltotalstortpokok1");
                lbltotalstortpokok1.Text = string.Format("{0:N0}", xtotalstortpokok);

                Label lbltotalstortbunga1 = (Label)e.Row.FindControl("lbltotalstortbunga1");
                lbltotalstortbunga1.Text = string.Format("{0:N0}", xtotalstortbunga);

                Label lbltotalstorting1 = (Label)e.Row.FindControl("lbltotalstorting1");
                lbltotalstorting1.Text = string.Format("{0:N0}", xtotalstorting);


                Label lbltotalfee = (Label)e.Row.FindControl("lbltotalfee");
                lbltotalfee.Text = string.Format("{0:N0}", xtotalfee);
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