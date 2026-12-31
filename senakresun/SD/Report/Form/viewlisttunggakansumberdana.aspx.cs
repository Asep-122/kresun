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
using System.Activities.Statements;

public partial class Report_viewlisttunggakansumberdana : System.Web.UI.Page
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
                    ddlcabang.Items.Insert(0, new ListItem("ALL CABANG", "ALL"));
                   


                    // COMBO MASTER MO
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
                    ddlmarketing.Items.Insert(0, new ListItem("ALL SUMBER DANA", "ALL"));

                    ddlmarketing2.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlmarketing2.DataTextField = "namabank";
                    ddlmarketing2.DataValueField = "KodeBank";
                    ddlmarketing2.DataBind();
                    ddlmarketing2.Items.Insert(0, new ListItem("ALL SUMBER DANA", "ALL"));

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
            ddlmarketing.Enabled = true;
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
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@sumberdana2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));
                dt2.ListDataset = gb.GetDataJustOutPut("SD_TUNGGAKAN_SUMBERDANA", varx, "constrmf");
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
                    worksheet.Cell(7, 18).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 19).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 20).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 21).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 22).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 23).Style.Border.TopBorder = XLBorderStyleValues.Thin;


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
                    worksheet.Cell(7, 18).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 19).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 20).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 21).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 22).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 23).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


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
                    worksheet.Cell(7, 18).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 19).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 20).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 21).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 22).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 23).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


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
                    worksheet.Cell(7, 18).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 19).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 20).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 21).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 22).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(7, 23).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    worksheet.Cell("A1").Value = "LAPORAN LIST TUNGGAKAN SUMBER DANA ";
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

                    worksheet.Cell("C2").Value = txtTglL.Text;
                    worksheet.Cell("C2").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C2").Style.Font.FontSize = 9;
                    worksheet.Cell("A3").Value = "Product : " + ddlproduk.SelectedItem.Text;
                    worksheet.Cell("A3").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A3").Style.Font.FontSize = 9;
                    worksheet.Cell("A4").Value = "Cabang : " + ddlcabang.SelectedItem.Text;
                    worksheet.Cell("A4").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A4").Style.Font.FontSize = 9;

                    string namamarketing = ddlmarketing.SelectedValue == ddlmarketing2.SelectedValue ? "" : " s.d. " + ddlmarketing2.SelectedItem.Text;

                    worksheet.Cell("A5").Value = "Sumber Dana : " + ddlmarketing.SelectedItem.Text;
                    worksheet.Cell("A5").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A5").Style.Font.FontSize = 9;


                    worksheet.Cell("A7").Value = "No.";
                    worksheet.Cell("A7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("A7").Style.Font.FontSize = 9;

                    worksheet.Cell("B7").Value = "Cabang";
                    worksheet.Cell("B7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("B7").Style.Font.FontSize = 9;

                    worksheet.Cell("C7").Value = "Tgl drop";
                    worksheet.Cell("C7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C7").Style.Font.FontSize = 9;

                    worksheet.Cell("D7").Value = "Tgl Due";
                    worksheet.Cell("D7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("D7").Style.Font.FontSize = 9;

                    worksheet.Cell("E7").Value = "Jangka";
                    worksheet.Cell("E7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("E7").Style.Font.FontSize = 9;

                    worksheet.Cell("F7").Value = "No. Rekening";
                    worksheet.Cell("F7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("F7").Style.Font.FontSize = 9;

                    worksheet.Cell("G7").Value = "No.Nasabah";
                    worksheet.Cell("G7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("G7").Style.Font.FontSize = 9;

                    worksheet.Cell("H7").Value = "Notas";
                    worksheet.Cell("H7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("H7").Style.Font.FontSize = 9;


                    worksheet.Cell("I7").Value = "Nama";
                    worksheet.Cell("I7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("I7").Style.Font.FontSize = 9;


                    worksheet.Cell("J7").Value = "No.PK";
                    worksheet.Cell("J7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("J7").Style.Font.FontSize = 9;

                    worksheet.Cell("K7").Value = "Program Pinjaman";
                    worksheet.Cell("K7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("K7").Style.Font.FontSize = 9;

                    worksheet.Cell("L7").Value = "Group";
                    worksheet.Cell("L7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("L7").Style.Font.FontSize = 9;

                    worksheet.Cell("M7").Value = "Kategori";
                    worksheet.Cell("M7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("M7").Style.Font.FontSize = 9;

                    worksheet.Cell("N7").Value = "Plafon";
                    worksheet.Cell("N7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("N7").Style.Font.FontSize = 9;

                    worksheet.Cell("O7").Value = "Saldo Akhir";
                    worksheet.Cell("O7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("O7").Style.Font.FontSize = 9;

                    worksheet.Cell("P7").Value = "Terbayar";
                    worksheet.Cell("P7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("P7").Style.Font.FontSize = 9;

                    worksheet.Cell("Q7").Value = "Tunggakan";
                    worksheet.Cell("Q7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("Q7").Style.Font.FontSize = 9;

                    worksheet.Cell("R7").Value = "Tung.Pokok";
                    worksheet.Cell("R7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("R7").Style.Font.FontSize = 9;

                    worksheet.Cell("S7").Value = "Tung.Bunga";
                    worksheet.Cell("S7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("S7").Style.Font.FontSize = 9;

                    worksheet.Cell("T7").Value = "Rasio";
                    worksheet.Cell("T7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("T7").Style.Font.FontSize = 9;

                    worksheet.Cell("U7").Value = "Tung.Pokok.JTH";
                    worksheet.Cell("U7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("U7").Style.Font.FontSize = 9;

                    worksheet.Cell("V7").Value = "Tung.Pokok Debitur";
                    worksheet.Cell("V7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("V7").Style.Font.FontSize = 9;

                    worksheet.Cell("W7").Value = "Tung.Bunga Debitur";
                    worksheet.Cell("W7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("W7").Style.Font.FontSize = 9;




                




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
                        worksheet.Cell(b, 18).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 19).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 20).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 21).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 22).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 23).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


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
                        worksheet.Cell(b, 18).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 19).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 20).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 21).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 22).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 23).Style.Border.RightBorder = XLBorderStyleValues.Thin;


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
                        worksheet.Cell(b, 18).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 19).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 20).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 21).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 22).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(b, 23).Style.Border.LeftBorder = XLBorderStyleValues.Thin;



                        worksheet.Cell(b, "A").Value = p;
                        worksheet.Cell(b, "A").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "A").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "B").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["nama_cabang"].ToString();
                        worksheet.Cell(b, "B").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "B").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "C").Value = dt2.ListDataset.Tables[0].Rows[x]["tgl_drop"].ToString();
                        worksheet.Cell(b, "C").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "C").Style.Font.FontSize = 9;




                        worksheet.Cell(b, "D").Value = dt2.ListDataset.Tables[0].Rows[x]["tgl_due"].ToString();
                        worksheet.Cell(b, "D").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "D").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "E").Value = dt2.ListDataset.Tables[0].Rows[x]["jangka"].ToString();
                        worksheet.Cell(b, "E").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "E").Style.Font.FontSize = 9;




                        worksheet.Cell(b, "F").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["no_rekening"].ToString();
                        worksheet.Cell(b, "F").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "F").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "G").Value = dt2.ListDataset.Tables[0].Rows[x]["no_nasabah"].ToString();
                        worksheet.Cell(b, "G").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "G").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "H").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["nip"].ToString();
                        worksheet.Cell(b, "H").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "H").Style.Font.FontSize = 9;



                        worksheet.Cell(b, "I").Value = dt2.ListDataset.Tables[0].Rows[x]["nama_nasabah"].ToString();
                        worksheet.Cell(b, "I").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "I").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "J").Value = dt2.ListDataset.Tables[0].Rows[x]["nopk"].ToString();
                        worksheet.Cell(b, "J").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "J").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "K").Value = dt2.ListDataset.Tables[0].Rows[x]["ProgramPinjaman"].ToString();
                        worksheet.Cell(b, "K").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "K").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "L").Value = dt2.ListDataset.Tables[0].Rows[x]["ProdukGroup"].ToString();
                        worksheet.Cell(b, "L").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "L").Style.Font.FontSize = 9;


                        worksheet.Cell(b, "M").Value = dt2.ListDataset.Tables[0].Rows[x]["Produkkategori"].ToString();
                        worksheet.Cell(b, "M").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "M").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        worksheet.Cell(b, "N").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "N").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "N").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                        worksheet.Cell(b, "O").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "O").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "O").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "P").Value = dt2.ListDataset.Tables[0].Rows[x]["terbayar"].ToString();
                        worksheet.Cell(b, "P").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "P").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "Q").Value = dt2.ListDataset.Tables[0].Rows[x]["tunggakan"].ToString();
                        worksheet.Cell(b, "Q").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "Q").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                        worksheet.Cell(b, "R").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "R").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "R").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                        worksheet.Cell(b, "S").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "S").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "S").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                        worksheet.Cell(b, "T").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "T").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "T").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok_jt"].ToString();
                        worksheet.Cell(b, "U").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "U").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "U").Style.Font.FontSize = 9;



                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok_DB"].ToString();
                        worksheet.Cell(b, "V").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "V").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "V").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga_DB"].ToString();
                        worksheet.Cell(b, "W").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "W").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "W").Style.Font.FontSize = 9;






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
                    worksheet.Cell(pakhir, 18).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 19).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 20).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 21).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 22).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 23).Style.Border.BottomBorder = XLBorderStyleValues.Thin;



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
                    worksheet.Cell(pakhir, 18).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 19).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 20).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 21).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 22).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 23).Style.Border.LeftBorder = XLBorderStyleValues.Thin;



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
                    worksheet.Cell(pakhir, 18).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 19).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 20).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 21).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 22).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(pakhir, 23).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    worksheet.Cell(pakhir, "D").Value = "Total";
                    worksheet.Cell(pakhir, "D").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "D").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "N").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "N").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "O").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "O").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "P").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "P").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "Q").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "Q").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "R").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "R").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "S").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "S").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "T").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "T").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "U").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "U").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "V").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "V").Style.Font.FontSize = 9;
                    worksheet.Cell(pakhir, "W").Style.Font.FontName = "Calibri";
                    worksheet.Cell(pakhir, "W").Style.Font.FontSize = 9;



                    worksheet.Cell(pakhir, "N").FormulaA1 = "=SUM(N8:N" + b + ")";
                    worksheet.Cell(pakhir, "O").FormulaA1 = "=SUM(O8:O" + b + ")";
                    worksheet.Cell(pakhir, "P").FormulaA1 = "=SUM(P8:P" + b + ")";
                    worksheet.Cell(pakhir, "Q").FormulaA1 = "=SUM(Q8:Q" + b + ")";
                    worksheet.Cell(pakhir, "R").FormulaA1 = "=SUM(R8:R" + b + ")";
                    worksheet.Cell(pakhir, "S").FormulaA1 = "=SUM(S8:S" + b + ")";


                    worksheet.Cell(pakhir, "T").FormulaA1 = "(Q" + pakhir + "/N" + pakhir + ")*100";


                    worksheet.Cell(pakhir, "U").FormulaA1 = "=SUM(U8:U" + b + ")";
                    worksheet.Cell(pakhir, "V").FormulaA1 = "=SUM(V8:V" + b + ")";
                    worksheet.Cell(pakhir, "W").FormulaA1 = "=SUM(W8:W" + b + ")";

                    worksheet.Column(14).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(15).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(16).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(17).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(18).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(19).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(20).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Column(21).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(22).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(23).Style.NumberFormat.Format = "_(#,##0_)";

                    worksheet.Column(3).Style.NumberFormat.Format = "dd/mm/yyyy";
                    worksheet.Column(4).Style.NumberFormat.Format = "dd/mm/yyyy";
                  

                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 18.02;
                    worksheet.Column(3).Width = 9.65;
                    worksheet.Column(4).Width = 9.65;
                    worksheet.Column(5).Width = 5.84;
                    worksheet.Column(6).Width = 12.57;
                    worksheet.Column(7).Width = 10.14;
                    worksheet.Column(8).Width = 17.72;
                    worksheet.Column(9).Width = 34.58;
                    worksheet.Column(10).Width = 22.57;
                    worksheet.Column(11).Width = 25.6;
                    worksheet.Column(12).Width = 12.17;
                    worksheet.Column(13).Width = 8.92;
                    worksheet.Column(14).Width = 13.56;
                    worksheet.Column(15).Width = 13.56;
                    worksheet.Column(16).Width = 7.26;
                    worksheet.Column(17).Width = 8.76;
                    worksheet.Column(18).Width = 12.57;
                    worksheet.Column(19).Width = 11.07;
                    worksheet.Column(20).Width = 5.99;
                    worksheet.Column(21).Width = 12.59;
                    worksheet.Column(22).Width = 15.75;
                    worksheet.Column(23).Width = 15.75;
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
                    worksheet.PageSetup.Margins.Top = 0.31811;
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
                        report = "Report Tunggakan Sumber Dana " + ddlmarketing.SelectedItem.Text.ToString() + ".xlsx";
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
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TUNGGAKANREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@sumberdana2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));
                dt2.ListDataset = gb.GetDataJustOutPut("SD_TUNGGAKAN_SUMBERDANA", varx, "constrmf");
                if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                {
                    string name;
                    //name=dt.Rows[i][0].;
                    name = "REKAP TUNGGAKAN";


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

                    worksheet.Cell("A1").Value = "LAPORAN LIST REKAP TUNGGAKAN SUMBER DANA ";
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

                    worksheet.Cell("C2").Value = "'" + txtTglL.Text;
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

                    worksheet.Cell("C7").Value = "Jml Rekening";
                    worksheet.Cell("C7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("C7").Style.Font.FontSize = 9;

                    worksheet.Cell("D7").Value = "Plafon";
                    worksheet.Cell("D7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("D7").Style.Font.FontSize = 9;

                    worksheet.Cell("E7").Value = "Saldo Akhir";
                    worksheet.Cell("E7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("E7").Style.Font.FontSize = 9;

                    worksheet.Cell("F7").Value = "Tung.Pokok";
                    worksheet.Cell("F7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("F7").Style.Font.FontSize = 9;

                    worksheet.Cell("G7").Value = "Tung.Bunga";
                    worksheet.Cell("G7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("G7").Style.Font.FontSize = 9;

                    worksheet.Cell("H7").Value = "Tung. PJT";
                    worksheet.Cell("H7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("H7").Style.Font.FontSize = 9;

                    worksheet.Cell("I7").Value = "Rasio";
                    worksheet.Cell("I7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("I7").Style.Font.FontSize = 9;

                    worksheet.Cell("J7").Value = "Tung.Pokok Debitur";
                    worksheet.Cell("J7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("J7").Style.Font.FontSize = 9;

                    worksheet.Cell("K7").Value = "Tung.Bunga Debitur";
                    worksheet.Cell("K7").Style.Font.FontName = "Calibri";
                    worksheet.Cell("K7").Style.Font.FontSize = 9;

                    int b;
                    int p;
                    b = 7;
                    p = 0;
                    int XYZ;
                    XYZ = 0;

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


                        worksheet.Cell(b, "B").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["sumberdana"].ToString();
                        worksheet.Cell(b, "B").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "B").Style.Font.FontSize = 9;

                        worksheet.Cell(b, "C").Value = dt2.ListDataset.Tables[0].Rows[x]["jumlah_nasabah"].ToString();
                        worksheet.Cell(b, "C").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "C").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                        worksheet.Cell(b, "D").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "D").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "D").Style.Font.FontSize = 9;

                        

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                        worksheet.Cell(b, "E").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "E").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "E").Style.Font.FontSize = 9;


                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                        worksheet.Cell(b, "F").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "F").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "F").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                        worksheet.Cell(b, "G").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "G").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "G").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok_jt"].ToString();
                        worksheet.Cell(b, "H").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "H").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "H").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                        worksheet.Cell(b, "I").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "I").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "I").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok_DB"].ToString();
                        worksheet.Cell(b, "J").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "J").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "J").Style.Font.FontSize = 9;

                        ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga_DB"].ToString();
                        worksheet.Cell(b, "K").Value = ku_mingguan.Replace(",", ".");
                        worksheet.Cell(b, "K").Style.Font.FontName = "Calibri";
                        worksheet.Cell(b, "K").Style.Font.FontSize = 9;

                        worksheet.Row(b).Height = 12;

                        //if (XYZ == 0)
                        //{
                        //    if (dt2.ListDataset.Tables[0].Rows[x]["xGroup"].ToString() == "1")
                        //    {
                        //        XYZ = b-1;
                        //    }


                        //}

                    }
                    if (XYZ == 0)
                    {
                       
                            XYZ = b;
                      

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

                    worksheet.Cell(pakhir, "C").FormulaA1 = "=SUM(C8:C" + XYZ + ")";
                    worksheet.Cell(pakhir, "D").FormulaA1 = "=SUM(D8:D" + XYZ + ")";
                    worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E8:E" + XYZ + ")";
                    worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F8:F" + XYZ + ")";
                    worksheet.Cell(pakhir, "G").FormulaA1 = "=SUM(G8:G" + XYZ + ")";
                    worksheet.Cell(pakhir, "H").FormulaA1 = "=SUM(H8:H" + XYZ + ")";
                    worksheet.Cell(pakhir, "I").FormulaA1 = "(f" + pakhir + "/e" + pakhir + ")*100";
                    worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J8:J" + XYZ + ")";
                    worksheet.Cell(pakhir, "K").FormulaA1 = "=SUM(K8:K" + XYZ + ")";

                    worksheet.Column(3).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(4).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(7).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(9).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";
                    worksheet.Column(11).Style.NumberFormat.Format = "_(#,##0_)";
                    //worksheet.Column(13).Style.NumberFormat.Format = "dd/mm/yyyy";

                    //worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

                    //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

                    worksheet.Column(1).Width = 4;
                    worksheet.Column(2).Width = 19.43;
                    worksheet.Column(3).Width = 4.57;
                    worksheet.Column(4).Width = 10.86;
                    worksheet.Column(5).Width = 10.86;
                    worksheet.Column(6).Width = 9.14;
                    worksheet.Column(7).Width = 9.14;
                    worksheet.Column(8).Width = 9.14;
                    worksheet.Column(9).Width = 5.86;
                    worksheet.Column(10).Width = 10.14;
                    worksheet.Column(11).Width = 10.14;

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

                }
                string report = "";

                report = "Report Rekap Tunggakan Sumber Dana" + xtanggal.ToString() + ".xlsx";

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
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                XLWorkbook wb = new XLWorkbook();
                string name;
                string kodenik, namanik;
                //name=dt.Rows[i][0].;
                name = "GROUP DETAIL AO";
                int b;
                int p;
                int t;
                b = 4;
                p = 0;

                var worksheet = wb.Worksheets.Add(name);
                worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                worksheet.PageSetup.Margins.Top = 0.4;
                worksheet.PageSetup.Margins.Left = 0.3;
                worksheet.PageSetup.Margins.Right = 0.3;
                worksheet.PageSetup.Margins.Bottom = 0.5;

                worksheet.PageSetup.Margins.Header = 0.3;
                worksheet.PageSetup.Margins.Footer = 0.3;
                worksheet.RowHeight = 13;


                worksheet.Cell("A1").Value = "LAPORAN LIST TUNGGAKAN MARKETING ";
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


                worksheet.Cell("C2").Value = txtTglL.Text;
                worksheet.Cell("C2").Style.Font.FontName = "Calibri";
                worksheet.Cell("C2").Style.Font.FontSize = 9;
                worksheet.Cell("A3").Value = "Product : Produk ALL";
                worksheet.Cell("A3").Style.Font.FontName = "Calibri";
                worksheet.Cell("A3").Style.Font.FontSize = 9;
                worksheet.Cell("A4").Value = "Cabang : " + ddlcabang.SelectedItem.Text;
                worksheet.Cell("A4").Style.Font.FontName = "Calibri";
                worksheet.Cell("A4").Style.Font.FontSize = 9;



                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];
                var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "MARKETINGDTL", typeof(string));
                var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                var[2] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("AR_TUNGGAKAN", var, "constrmf");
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
                        dt2.ListDataset = gb.GetDataJustOutPut("SD_TUNGGAKAN_SUMBERDANA", varx, "constrmf");
                        if (dt2.ListDataset.Tables[0].Rows.Count > 0)
                        {

                            //XLWorkbook wb = new XLWorkbook();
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
                            b = b + 3;
                            worksheet.Cell(b, 1).Value = "Marketing";
                            worksheet.Cell(b, 1).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 1).Style.Font.FontSize = 9;


                            //string namamarketing = ddlmarketing.SelectedValue == ddlmarketing2.SelectedValue ? "" : " s.d. " + ddlmarketing2.SelectedItem.Text;

                            worksheet.Cell(b, 1).Value = "Marketing : " + namanik;
                            worksheet.Cell(b, 1).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 1).Style.Font.FontSize = 9;



                            b = b + 2;

                            worksheet.Cell(b, 1).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 4).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 5).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 6).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 7).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 8).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 9).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 10).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 11).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 12).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 13).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 14).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 15).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 16).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 17).Style.Border.TopBorder = XLBorderStyleValues.Thin;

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

                            worksheet.Cell(b, 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, b).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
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

                            worksheet.Cell(b, 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(b, b).Style.Border.RightBorder = XLBorderStyleValues.Thin;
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





                            worksheet.Cell(b, 1).Value = "No.";
                            worksheet.Cell(b, 1).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 1).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 2).Value = "No. Rekening";
                            worksheet.Cell(b, 2).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 2).Style.Font.FontSize = 9;


                            worksheet.Cell(b, 3).Value = "Nama Nasabah";
                            worksheet.Cell(b, 3).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 3).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 4).Value = "Hari";
                            worksheet.Cell(b, 4).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 4).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 5).Value = "Plafon";
                            worksheet.Cell(b, 5).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 5).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 6).Value = "Saldo Akhir";
                            worksheet.Cell(b, 6).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 6).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 7).Value = "Terbayar";
                            worksheet.Cell(b, 7).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 7).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 8).Value = "Tunggakan";
                            worksheet.Cell(b, 8).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 8).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 9).Value = "Tung.Pokok";
                            worksheet.Cell(b, 9).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 9).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 10).Value = "Tung.Bunga";
                            worksheet.Cell(b, 10).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 10).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 11).Value = "Rasio";
                            worksheet.Cell(b, 11).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 11).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 12).Value = "Cadangan";
                            worksheet.Cell(b, 12).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 12).Style.Font.FontSize = 9;


                            worksheet.Cell(b, 13).Value = "Tgl JTH";
                            worksheet.Cell(b, 13).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 13).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 14).Value = "Tgl Tagih";
                            worksheet.Cell(b, 14).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 14).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 15).Value = "Catatan";
                            worksheet.Cell(b, 15).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 15).Style.Font.FontSize = 9;


                            worksheet.Cell(b, 16).Value = "TagihBlmLunas";
                            worksheet.Cell(b, 16).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 16).Style.Font.FontSize = 9;

                            worksheet.Cell(b, 17).Value = "JtpBlmLunas";
                            worksheet.Cell(b, 17).Style.Font.FontName = "Calibri";
                            worksheet.Cell(b, 17).Style.Font.FontSize = 9;


                            t = b + 1;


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


                                worksheet.Cell(b, "B").Value = "'" + dt2.ListDataset.Tables[0].Rows[x]["no_rekening"].ToString();
                                worksheet.Cell(b, "B").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "B").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "C").Value = dt2.ListDataset.Tables[0].Rows[x]["nama_nasabah"].ToString();
                                worksheet.Cell(b, "C").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "C").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "D").Value = dt2.ListDataset.Tables[0].Rows[x]["hari_tagih"].ToString();
                                worksheet.Cell(b, "D").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "D").Style.Font.FontSize = 9;



                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["plafon"].ToString();
                                worksheet.Cell(b, "E").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "E").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "E").Style.Font.FontSize = 9;


                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["bakidb"].ToString();
                                worksheet.Cell(b, "F").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "F").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "F").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "G").Value = dt2.ListDataset.Tables[0].Rows[x]["terbayar"].ToString();
                                worksheet.Cell(b, "G").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "G").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "H").Value = dt2.ListDataset.Tables[0].Rows[x]["tunggakan"].ToString();
                                worksheet.Cell(b, "H").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "H").Style.Font.FontSize = 9;

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_pokok"].ToString();
                                worksheet.Cell(b, "I").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "I").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "I").Style.Font.FontSize = 9;

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["tung_bunga"].ToString();
                                worksheet.Cell(b, "J").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "J").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "J").Style.Font.FontSize = 9;


                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["rasio"].ToString();
                                worksheet.Cell(b, "K").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "K").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "K").Style.Font.FontSize = 9;

                                ku_mingguan = dt2.ListDataset.Tables[0].Rows[x]["by_cadangan"].ToString();
                                worksheet.Cell(b, "L").Value = ku_mingguan.Replace(",", ".");
                                worksheet.Cell(b, "L").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "L").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "M").Value = dt2.ListDataset.Tables[0].Rows[x]["tgl_due"].ToString();
                                worksheet.Cell(b, "M").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "M").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "N").Value = dt2.ListDataset.Tables[0].Rows[x]["tgltagihawal"].ToString();
                                worksheet.Cell(b, "N").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "N").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "O").Value = dt2.ListDataset.Tables[0].Rows[x]["catatan"].ToString();
                                worksheet.Cell(b, "O").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "O").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "P").Value = dt2.ListDataset.Tables[0].Rows[x]["tgltagihawaltgh"].ToString();
                                worksheet.Cell(b, "P").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "P").Style.Font.FontSize = 9;

                                worksheet.Cell(b, "Q").Value = dt2.ListDataset.Tables[0].Rows[x]["tgljthtempotgh"].ToString();
                                worksheet.Cell(b, "Q").Style.Font.FontName = "Calibri";
                                worksheet.Cell(b, "Q").Style.Font.FontSize = 9;

                                worksheet.Row(b).Height = 12;
                            }

                            int pakhir = 0;

                            pakhir = 1 + b;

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
                            worksheet.Cell(pakhir, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(pakhir, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;


                            worksheet.Cell(pakhir, "D").Value = "Total";
                            worksheet.Cell(pakhir, "D").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "D").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "E").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "E").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "F").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "F").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "I").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "I").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "J").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "J").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "L").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "L").Style.Font.FontSize = 9;
                            worksheet.Cell(pakhir, "K").Style.Font.FontName = "Calibri";
                            worksheet.Cell(pakhir, "K").Style.Font.FontSize = 9;

                            worksheet.Cell(pakhir, "E").FormulaA1 = "=SUM(E" + t + ":E" + b + ")";
                            worksheet.Cell(pakhir, "F").FormulaA1 = "=SUM(F" + t + ":F" + b + ")";
                            worksheet.Cell(pakhir, "I").FormulaA1 = "=SUM(I" + t + ":I" + b + ")";
                            worksheet.Cell(pakhir, "J").FormulaA1 = "=SUM(J" + t + ":J" + b + ")";
                            worksheet.Cell(pakhir, "L").FormulaA1 = "=SUM(L" + t + ":L" + b + ")";

                            worksheet.Cell(pakhir, "K").FormulaA1 = "(I" + pakhir + "/f" + pakhir + ")*100";




                        }

                    }

                }


                worksheet.Column(5).Style.NumberFormat.Format = "_(#,##0_)";
                worksheet.Column(6).Style.NumberFormat.Format = "_(#,##0_)";
                worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";
                worksheet.Column(10).Style.NumberFormat.Format = "_(#,##0_)";
                worksheet.Column(11).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Column(12).Style.NumberFormat.Format = "_(#,##0_)";
                worksheet.Column(13).Style.NumberFormat.Format = "dd/mm/yyyy";
                worksheet.Column(14).Style.NumberFormat.Format = "dd/mm/yyyy";
                worksheet.Column(16).Style.NumberFormat.Format = "dd/mm/yyyy";
                worksheet.Column(17).Style.NumberFormat.Format = "dd/mm/yyyy";

                //worksheet.Column(8).Style.NumberFormat.Format = "_(#,##0_)";
                //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

                //worksheet.Column(9).Style.NumberFormat.Format = "_(#,##0_)";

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
                worksheet.Column(14).Width = 8.14;
                worksheet.Column(15).Width = 8.14;
                worksheet.Column(16).Width = 8.14;
                worksheet.Column(17).Width = 8.14;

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
                worksheet.PageSetup.Margins.Top = 0.31811;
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
                report = "Report Tunggakan AO GABUNGAN.xlsx";
               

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
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarang", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTUNGGAKANDETAIL", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlproduk.SelectedValue, typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@sumberdana2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("SD_TUNGGAKAN_SUMBERDANA", varx, "constrmf");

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
              

                DefaultClass.Global.SqlHelper[] varx = new DefaultClass.Global.SqlHelper[11];
                varx[0] = gb.CreateSPParameter("@sumberdana", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing.SelectedValue, typeof(string));
                varx[1] = gb.CreateSPParameter("@periode", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txtTglL.Text, typeof(DateTime));
                varx[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TUNGGAKANREKAP", typeof(string));
                varx[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlcabang.SelectedValue, typeof(string));
                varx[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                varx[5] = gb.CreateSPParameter("@kodeproduk", ParameterDirection.Input, SqlDbType.VarChar, 50, "ALL", typeof(string));
                varx[6] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                varx[7] = gb.CreateSPParameter("@sumberdana2", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlmarketing2.SelectedValue, typeof(string));
                varx[8] = gb.CreateSPParameter("@ProgramPinjaman", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlprogrampinjaman.SelectedValue, typeof(string));
                varx[9] = gb.CreateSPParameter("@ProdukGroup", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlgroupPinjaman.SelectedValue, typeof(string));
                varx[10] = gb.CreateSPParameter("@Produkkategori", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlkategori.SelectedValue, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("SD_TUNGGAKAN_SUMBERDANA", varx, "constrmf");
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
            xtotalterbayar = 0, xtotaltunggakan = 0 ;
   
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

                    //xtotalcadangan += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "by_cadangan"));
                   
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

                //Label lbltotalcadangan = (Label)e.Row.FindControl("lbltotalcadangan");
                //lbltotalcadangan.Text = string.Format("{0:N0}", xtotalcadangan);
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

                //xtotalcadangan += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "by_cadangan"));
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