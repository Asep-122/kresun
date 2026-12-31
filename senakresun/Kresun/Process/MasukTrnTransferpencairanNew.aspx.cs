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
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Net;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
public partial class Kresun_Process_MasukTrnTransferpencairanNew: System.Web.UI.Page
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
    DataTable dtBayar = new DataTable("TransactionBayar");

    //DataTable dtBayar = new DataTable("TransactionBayar");
    Global gb = new Global();
    GlobalEntities ge = new GlobalEntities();
    Global gbx = new Global();
    GlobalEntities gex = new GlobalEntities();

    Global gbs = new Global();
    GlobalEntities ges = new GlobalEntities();
    int blnadd = 0;
    string statusclosing, statusposting;
    string form = "R5";
    string kodesumber = "CL";
    string KodeKonter = "CL01";
    public string nobuktidb;
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        blnadd = 0;
        //GRTP.Enabled = true;     
        pnlHeader.Visible = false;

        
        btndelete.Visible = false;
        btnSimpan.Visible = true;
        txtnobukti.Text = "";
        PnlFront.Visible = false;

        PnlFront1.Visible = true;
        Pnlfooter4.Visible=true;
        btnSimpan.Visible = false;
        btnCancel.Visible = false;
        Btncancel1.Visible = true;
    }
    
    protected void ddlKdBank_filter_SelectedIndexChanged(object sender, EventArgs e)
    {
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[7];
        var[0] = gb.CreateSPParameter("@form", ParameterDirection.Input, SqlDbType.VarChar, 8, form, typeof(string));
        var[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
        var[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[5] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodebankfilter.SelectedValue, typeof(string));
        var[6] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumdanfilter.SelectedValue, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "TglTrn desc";


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;


    }


    protected void ddlKdBank_SelectedIndexChanged(object sender, EventArgs e)
    {
        var bank = ddlKdBank.SelectedValue;
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[5];
        var[0] = gb.CreateSPParameter("@kdBank", ParameterDirection.Input, SqlDbType.VarChar, 8, bank, typeof(string));
        var[1] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[3] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CARICLMST", typeof(string));
        var[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");
        if (ge.ListDataset.Tables[0].Rows.Count > 0)
        {
            string NamaBank = ge.ListDataset.Tables[0].Rows[0]["NamaBank"].ToString();
            string kdcrc = ge.ListDataset.Tables[0].Rows[0]["KodeCrc"].ToString();

         

            txtNmBank.Text = NamaBank;
        

        }
        else
        {

            txtNmBank.Text = "";


        }


    }
   
    
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }

    
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                CultureName = CultureInfo.CurrentCulture.TextInfo.CultureName;
                CultureName = "id-ID";
             

                //get tanggal server
                DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[1];
                varT[0] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("gettglsekarangX", varT, "constrmf");
                DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());
                txttgltrn.Text = xtanggal.ToString("dd-MM-yyyy");
                //KODEBANK
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];
                var[0] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTCLMST", typeof(string));
                var[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");

                ge.ListDataset.Tables[0].DefaultView.Sort = "KodeBank asc";


                ddlKdBank.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlKdBank.DataTextField = "namabank";
                ddlKdBank.DataValueField = "KodeBank";
                ddlKdBank.DataBind();
                ddlKdBank.Items.Insert(0, new ListItem("Pilih Data", "-"));

                ddlkodebankfilter.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlkodebankfilter.DataTextField = "namabank";
                ddlkodebankfilter.DataValueField = "KodeBank";
                ddlkodebankfilter.DataBind();
                ddlkodebankfilter.Items.Insert(0, new ListItem("Pilih Data", "ALL"));

                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[4];
                var1[0] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                var1[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                var1[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTSUMDAN", typeof(string));
                var1[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var1, "constrmf");

                ge.ListDataset.Tables[0].DefaultView.Sort = "KodeBank asc";


                ddlsumdanfilter.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlsumdanfilter.DataTextField = "namabank";
                ddlsumdanfilter.DataValueField = "KodeBank";
                ddlsumdanfilter.DataBind();
                ddlsumdanfilter.Items.Insert(0, new ListItem("Pilih Data", "ALL"));

                
                BindGridEntity();
            }

            GRData.UseAccessibleHeader = true;
            GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }
    decimal xtotalplafon = 0;
    protected void GRData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               
                xtotalplafon += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "JumlahTrn"));


            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {

                Label lblsumcair = (Label)e.Row.FindControl("lblsumcair");
                lblsumcair.Text = string.Format("{0:N0}", xtotalplafon);

           
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }
    }

    public void BindGridEntity()
    {
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[7];
        var[0] = gb.CreateSPParameter("@form", ParameterDirection.Input, SqlDbType.VarChar, 8, form, typeof(string));
        var[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
        var[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[5] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodebankfilter.SelectedValue, typeof(string));
        var[6] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumdanfilter.SelectedValue, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "TglTrn desc";


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;


        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[6];
        x[0] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        x[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        x[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTTRANSFERPENCAIRAN", typeof(string));
        x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        x[4] = gb.CreateSPParameter("@inisial", ParameterDirection.Input, SqlDbType.VarChar, 4, '6', typeof(string));
        x[5] = gb.CreateSPParameter("@tolak", ParameterDirection.Input, SqlDbType.Int, 0, 0, typeof(int));
        ge.ListDataset = gb.GetDataJustOutPut("KP_MASTER_PERMOHONAN_NEW", x, "constrmf");



        GRData1.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData1.DataBind();

        GRData1.UseAccessibleHeader = true;

        GRData1.HeaderRow.TableSection = TableRowSection.TableHeader;

    }

    protected void GRData_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            var drv = (DataRowView)e.Row.DataItem;
            if (drv["createdbyfile1"] != DBNull.Value && !string.IsNullOrEmpty(drv["createdbyfile1"].ToString()))
            {

                e.Row.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                e.Row.BackColor = System.Drawing.Color.Pink;
            }
        }
    }

    protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ReportDocument rprt = new ReportDocument();
        switch (e.CommandName)
        {

            case "SET":

                try

                {

                    PnlFront.Visible = false;
                    pnladd.Visible = true;
      
                    pnlHeader.Visible = false;
                    blnadd = 1;
                    GRTP.Enabled = false;
                 
                     
                   
                    txtnobukti.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    
                    txttgltrn.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltglTrn")).Text;
                    txttgltrn.Enabled = false;
                   
                    txtkodelgn.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkdsplr")).Text;
                    txtkodelgn.Enabled = false;
                    txtNmSup.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblNmLgn")).Text;
                    txtNmSup.Enabled = false;

                    ddlKdBank.SelectedValue = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkdbank")).Text;
                    ddlKdBank.Enabled = false;
                    Txtkodecabang.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkodecabang")).Text;
                    Txtkodecabang.Enabled = false;

                    txtnorekening.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblfaktur")).Text;
                    HDNoRekening.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblfaktur")).Text;
                    hdncustomer.Value= ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkdsplr")).Text;
                    //txtkelipatan.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblddlkelipatan")).Text));
                    txtbayar.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblddlpembayaran")).Text));
                    txtbayar.Enabled = false;
                    btnSimpan.Visible = false;
                    //txtkelipatan.Enabled = false;
                    btnSimpan.Visible = false;

                    txtSaldoPokok.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblJumlahPencairan")).Text));
                    txtmutasidebet.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMutasitransfer")).Text));
                    txtmutasikredit.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblsisatransfer")).Text));

                    txtNmBank.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblNmLgnx")).Text;
                    TxtNamaBankRekeningTransfer.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBankRekeningtrf")).Text;
                    TxtNomorBankRekeningTransfer.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblNoRekeningtrf")).Text;
                    txtatasnamabankrening.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblNamaRekeningtrf")).Text;


                    pnltrn.Visible = false;
                    Pnlfooter4.Visible = true;
                    HDNKodeCabang.Value = Txtkodecabang.Text;
                    hdncustomer.Value = txtkodelgn.Text;
                    btnCancel.Visible = false;
                    Btncancel1.Visible = true;



                    DefaultClass.Global.SqlHelper[] ParamPosting = new DefaultClass.Global.SqlHelper[4];
                    ParamPosting[0] = gb.CreateSPParameter("@nobukti", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnobukti.Text, typeof(string));
                    ParamPosting[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
                    ParamPosting[2] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(String));
                    ParamPosting[3] = gb.CreateSPParameter("@State", ParameterDirection.Input, SqlDbType.VarChar, 50, "CHECKPOSTING", typeof(String));
                    ge.ListDataset = gb.GetDataJustOutPut("MccCheckCabang", ParamPosting, "constrmf");
                    string pubposting = ge.ListDataset.Tables[0].Rows[0]["status"].ToString();
                    if (pubposting == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Tersebut Sudah Diposting!');", true);
                        btndelete.Visible = false;
                    }
                    else
                    {
                        btndelete.Visible = true;
                    }



                }

                catch (Exception X)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
                    gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

                }

                break;
            case "PDF":

                try
                {

                    string nobukti;
                    nobukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[6];
                    Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
                    Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "ReportJournal", typeof(string));
                    Paramsc[2] = gb.CreateSPParameter("@kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 50, kodesumber, typeof(string));
                    Paramsc[3] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    Paramsc[4] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    Paramsc[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_AR_Saldo_Titipan", Paramsc, "constrmf").Tables[0];

                    if (ge.ListDataTable.Rows.Count > 0)
                    {


                        rprt.Load(Server.MapPath("~/GL/Process/Report/GL.STD.RPT.010.rpt"));
                        rprt.SetDataSource(ge.ListDataTable);
                        Response.Buffer = false;
                        // Clear the response content and headers
                        Response.ClearContent();
                        Response.ClearHeaders();
                        Response.ContentType = "application/pdf";
                        rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");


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

                break;
            //case "PDF1":

            //    try
            //    {

            //        string nobukti,kodecabang;
            //        nobukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
            //        kodecabang = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkodecabang")).Text;
            //        //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

            //        DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[6];
            //        Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
            //        Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "ReportJournal", typeof(string));
            //        Paramsc[2] = gb.CreateSPParameter("@kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 50, kodesumber, typeof(string));
            //        Paramsc[3] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            //        Paramsc[4] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, kodecabang, typeof(string));
            //        Paramsc[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            //        ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_AR_Saldo_Titipan", Paramsc, "constrmf").Tables[0];

            //        if (ge.ListDataTable.Rows.Count > 0)
            //        {


            //            rprt.Load(Server.MapPath("~/GL/Process/Report/GL.STD.RPT.010.rpt"));
            //            rprt.SetDataSource(ge.ListDataTable);
            //            Response.Buffer = false;
            //            // Clear the response content and headers
            //            Response.ClearContent();
            //            Response.ClearHeaders();
            //            Response.ContentType = "application/pdf";
            //            rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");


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
            //            rprt.Close();
            //            rprt.Dispose();
            //        }


            //    }

            //    break;
            case "SLIP":

                try
                {
                     
                    string nobukti;
                    string typetrn;
                    nobukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    typetrn = "B";

                    //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[5];
                    Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
                    Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SLIPAR", typeof(string));
                    Paramsc[2] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    Paramsc[3] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    //Paramsc[4] = gb.CreateSPParameter("@typetrn", ParameterDirection.Input, SqlDbType.VarChar, 10, typetrn, typeof(string));
                    Paramsc[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_AR_Saldo_Titipan", Paramsc, "constrmf").Tables[0];

                    if (ge.ListDataTable.Rows.Count > 0)
                    {


                        rprt.Load(Server.MapPath("~/CL/Report/Report/CL/CashAR.rpt"));
                        rprt.SetDataSource(ge.ListDataTable);
                        if (typetrn == "B")
                        {
                            rprt.SetParameterValue("Reportname", "Terima Cash Bank");
                        }
                        else
                        {
                            rprt.SetParameterValue("Reportname", "Keluar Cash Bank");
                        }

                        Response.Buffer = false;
                        // Clear the response content and headers
                        Response.ClearContent();
                        Response.ClearHeaders();
                        Response.ContentType = "application/pdf";
                        rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");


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

                break;
        }
    }
    protected void btndelete_click(object sender,EventArgs e)
    {
        try
        {

            //invoce yg dibayarkan
            decimal jlhdibayar = decimal.Parse(txtbayar.Text);

            if (jlhdibayar <= 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Bayar Masih Kosong!');", true);
            }
            else if (ddlKdBank.SelectedValue == "-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Kode Bank Masih Kosong!');", true);
            }
            else
            {


                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[14];
                Params[0] = gb.CreateSPParameter("@KodeKonter", ParameterDirection.Input, SqlDbType.VarChar, 50, KodeKonter, typeof(string));
                Params[1] = gb.CreateSPParameter("@tgltrn", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txttgltrn.Text, typeof(DateTime));
                Params[2] = gb.CreateSPParameter("@jumlahtrn", ParameterDirection.Input, SqlDbType.Decimal, 0, txtbayar.Text, typeof(decimal));
                Params[3] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlKdBank.SelectedValue, typeof(string));
                Params[4] = gb.CreateSPParameter("@Kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, hdncustomer.Value, typeof(string));
                Params[5] = gb.CreateSPParameter("@NoRekening", ParameterDirection.Input, SqlDbType.VarChar, 30, HDNoRekening.Value, typeof(string));
                Params[6] = gb.CreateSPParameter("@Kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 20, kodesumber, typeof(string));
                Params[7] = gb.CreateSPParameter("@userlogin", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[8] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                Params[9] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                Params[10] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[11] = gb.CreateSPParameter("@Form", ParameterDirection.Input, SqlDbType.VarChar, 10, form, typeof(string));
                Params[12] = gb.CreateSPParameter("@kodecabangf", ParameterDirection.Input, SqlDbType.VarChar, 30, Txtkodecabang.Text, typeof(string));
                Params[13] = gb.CreateSPParameter("@Nobukti", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnobukti.Text, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Delete_Bayar_Saldo_Transfer", Params, "constrmf");
                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Closing"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Tersebut Sudah Diclosing!');", true);

                }
                else if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Selisih"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Debit dan Kredit Selisih!');", true);

                }

                else if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    btnSimpan.Visible = false;

                    btnSimpan.Visible = false;
                    pnlHeader.Visible = true;


                    btndelete.Visible = false;
                    btnSimpan.Visible = false;
                    txtnobukti.Text = "";
                    PnlFront.Visible = true;

                    PnlFront1.Visible = false;
                    Pnlfooter4.Visible = false;
                    btnSimpan.Visible = false;
                    btnCancel.Visible = false;
                    Btncancel1.Visible = false;
                    pnltrn.Visible = false;
                    pnladd.Visible = false;
                    btnCancel.Visible = false;
                    Btncancel1.Visible = false;
                    BindGridEntity();
                    nobuktidb = ge.ListDataset.Tables[0].Rows[0][1].ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertback('Delete Done!','zzzzzz','bottom-center','success','1');", true);

                }

                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                    gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

                }
            }
        }

        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }
    protected void btnBack_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //        Response.Redirect(Request.Url.AbsoluteUri);

        //ScriptManager.RegisterStartupScript(
        //    this,
        //    this.GetType(),
        //    "redirect",
        //    "window.location.href='MasukTrnTransferpencairanNew.aspx';",
        //    true
        //);
        pnlHeader.Visible = false;


        btndelete.Visible = false;
        btnSimpan.Visible = true;
        txtnobukti.Text = "";
        PnlFront.Visible = false;

        PnlFront1.Visible = true;
        Pnlfooter4.Visible = true;
        btnSimpan.Visible = false;
        btnCancel.Visible = false;
        Btncancel1.Visible = true;
        pnltrn.Visible = false;
        pnladd.Visible = false;
        btnCancel.Visible = false;
        Btncancel1.Visible = true;


    }

    protected void btnCancel1_Click(object sender, EventArgs e)
    {
        //        Response.Redirect(Request.Url.AbsoluteUri);

        ScriptManager.RegisterStartupScript(
            this,
            this.GetType(),
            "redirect",
            "window.location.href='MasukTrnTransferpencairanNew.aspx';",
            true
        );

    }
    protected string btnreload()
    {
        return Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty, true);
    }
    protected void GRTP_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //switch (e.CommandName)
        //{
        //    case "DEL":
        //        int dgcount = GRRP.Rows.Count;


        //        ((Label)GRTP.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblNumber")).Text = "";

        //        dtRP.Columns.Clear();

        //        dtRP = (DataTable)ViewState["ListDetailRTP"];

        //        DataRow drCurrentRow = null;

        //        dtRP.Rows.Clear();

        //        int j = 1;

        //        for (int i = 0; i < GRTP.Rows.Count; i++)
        //        {

        //            if (((Label)GRTP.Rows[i].FindControl("lblNumber")).Text != "")
        //            {


        //                drCurrentRow = dtRP.NewRow();

        //                drCurrentRow["nomor"] = j;
        //                drCurrentRow["TglTrnFaktur"] = ((TextBox)GRTP.Rows[i].FindControl("lbltglfaktur")).Text;
        //                drCurrentRow["NoFaktur"] = ((TextBox)GRTP.Rows[i].FindControl("lblnofaktur")).Text;
        //                drCurrentRow["TypeTrn"] = ((TextBox)GRTP.Rows[i].FindControl("lbltyptrn")).Text;
        //                drCurrentRow["TglJthTmp"] = ((TextBox)GRTP.Rows[i].FindControl("lbltgljthtmp")).Text;
        //                drCurrentRow["Keterangan"] = ((TextBox)GRTP.Rows[i].FindControl("lblketJPF")).Text;
        //                drCurrentRow["JumlahTrn"] = ((TextBox)GRTP.Rows[i].FindControl("lbljmlhtrn")).Text;
        //                drCurrentRow["KursStd"] = ((TextBox)GRTP.Rows[i].FindControl("lblkurstrngrtp")).Text;

        //                dtRP.Rows.Add(drCurrentRow);

        //                j++;
        //            }
        //        }

        //        if (dgcount == 1)
        //        {
        //            DataRow drdnew = dtRP.NewRow();

        //            drdnew["nomor"] = 1;
        //            drdnew["TglTrnFaktur"] = string.Empty;
        //            drdnew["NoFaktur"] = string.Empty;
        //            drdnew["TypeTrn"] = string.Empty;
        //            drdnew["TglJthTmp"] = string.Empty;
        //            drdnew["Keterangan"] = string.Empty;
        //            drdnew["JumlahTrn"] = decimal.Zero;
        //            drdnew["KursStd"] = decimal.Zero;
        //            dtRP.Rows.Add(drdnew);
        //        }


        //        ViewState["ListDetailRTP"] = dtRP;

        //        GRTP.DataSource = dtRP;
        //        GRTP.DataBind();

        //        GRTP.UseAccessibleHeader = true;
        //        GRTP.HeaderRow.TableSection = TableRowSection.TableHeader;

        //        cssGridBayar();



        //        break;


        //}
    }

    decimal debet = 0, kredit = 0;
    protected void GRTP_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            debet += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "mutasidebet"));
            kredit += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "mutasikredit"));
       
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {

            Label lbltotaldebet = (Label)e.Row.FindControl("lbltotaldebet");
            lbltotaldebet.Text = string.Format("{0:N2}", debet);
            Label lbltotalkredit = (Label)e.Row.FindControl("lbltotalkredit");
            lbltotalkredit.Text = string.Format("{0:N2}", kredit);


            //txtmutasidebet.Text = lbltotaldebet.Text;
            //txtmutasikredit.Text = lbltotalkredit.Text;

            //decimal saldotitipan = decimal.Parse(lbltotaldebet.Text) - decimal.Parse(lbltotalkredit.Text);
            //txtSaldoPokok.Text = gb.ToRupiah(saldotitipan.ToString()).Replace("Rp","");
        }

    }


    protected void btnSimpan_Click(object sender, EventArgs e)
    {
         try
        {

            //invoce yg dibayarkan
            decimal jlhdibayar = decimal.Parse(txtbayar.Text);
            decimal jlhsisacair = decimal.Parse(txtmutasikredit.Text);

            if (jlhdibayar==0 )
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Bayar Masih Kosong!');", true);
            }
            else if (jlhdibayar > jlhsisacair)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Jumlah Bayar tidak boleh lebih dari sisa pencairan');", true);
            }
            else if (ddlKdBank.SelectedValue=="-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Kode Bank Masih Kosong!');", true);
            }
            else
            {

                  
                    DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[21];     
                    Params[0] = gb.CreateSPParameter("@KodeKonter", ParameterDirection.Input, SqlDbType.VarChar, 50, KodeKonter, typeof(string));
                    Params[1] = gb.CreateSPParameter("@tgltrn", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txttgltrn.Text, typeof(DateTime));
                    Params[2] = gb.CreateSPParameter("@jumlahtrn", ParameterDirection.Input, SqlDbType.Decimal, 0, txtbayar.Text, typeof(decimal));
                    Params[3] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 30, ddlKdBank.SelectedValue, typeof(string));
                    Params[4] = gb.CreateSPParameter("@Kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, txtkodelgn.Text, typeof(string));
                    Params[5] = gb.CreateSPParameter("@NoRekening", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnorekening.Text, typeof(string));
                    Params[6] = gb.CreateSPParameter("@Kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 20, kodesumber, typeof(string));
                    Params[7] = gb.CreateSPParameter("@userlogin", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                    Params[8] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    Params[9] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));               
                    Params[10] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    Params[11] = gb.CreateSPParameter("@Form", ParameterDirection.Input, SqlDbType.VarChar, 10, form, typeof(string));
                    Params[12] = gb.CreateSPParameter("@kodecabangf", ParameterDirection.Input, SqlDbType.VarChar, 30, Txtkodecabang.Text, typeof(string));
                    Params[13] = gb.CreateSPParameter("@nama_nasabah", ParameterDirection.Input, SqlDbType.VarChar, 80, txtNmSup.Text, typeof(string));
                    Params[14] = gb.CreateSPParameter("@nama_Bank", ParameterDirection.Input, SqlDbType.VarChar, 30, txtNmBank.Text, typeof(string));
                    Params[15] = gb.CreateSPParameter("@BankRekeningtrf", ParameterDirection.Input, SqlDbType.VarChar, 50, TxtNamaBankRekeningTransfer.Text, typeof(string));
                    Params[16] = gb.CreateSPParameter("@NoRekeningtrf", ParameterDirection.Input, SqlDbType.VarChar, 50, TxtNomorBankRekeningTransfer.Text, typeof(string));
                    Params[17] = gb.CreateSPParameter("@NamaRekeningtrf", ParameterDirection.Input, SqlDbType.VarChar, 80, txtatasnamabankrening.Text, typeof(string));
                    Params[18] = gb.CreateSPParameter("@TotalPencairan", ParameterDirection.Input, SqlDbType.Decimal, 0, txtSaldoPokok.Text, typeof(decimal));
                    Params[19] = gb.CreateSPParameter("@MutasiTransfer", ParameterDirection.Input, SqlDbType.Decimal, 0, txtmutasidebet.Text, typeof(decimal));
                    Params[20] = gb.CreateSPParameter("@SisaTransfer", ParameterDirection.Input, SqlDbType.Decimal, 0, txtmutasikredit.Text, typeof(decimal));

                    ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Insert_Bayar_Saldo_Transfer", Params, "constrmf");
                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Closing"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','Transaksi Tersebut Sudah Diclosing!','success','true');", true);
    
                    }
                    else if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Selisih"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','Transaksi Debit dan Kredit Selisih!','success','true');", true);

                    }

                    else if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        btnSimpan.Visible = false;
                    pnlHeader.Visible = false;


                    btndelete.Visible = false;
                    btnSimpan.Visible = true;
                    txtnobukti.Text = "";
                    PnlFront.Visible = false;

                    PnlFront1.Visible = true;
                    Pnlfooter4.Visible = true;
                    btnSimpan.Visible = false;
                    btnCancel.Visible = false;
                    Btncancel1.Visible = true;
                    pnltrn.Visible = false;
                    pnladd.Visible = false;
                    btnCancel.Visible = false;
                    Btncancel1.Visible = true;
                    BindGridEntity();

                    nobuktidb = ge.ListDataset.Tables[0].Rows[0][1].ToString();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertback('Save Done!','You successfully save this Transfer ','top-right','success','true');", true);
                    }

                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);
                        gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

                    }
            }
        }

        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }


    protected string btnafterDelete()
    {
        return Page.ClientScript.GetPostBackEventReference(LinkButton1, string.Empty, true);
    }

  
  
    protected void txtdate_TextChanged(object sender, System.EventArgs e)
    {
        DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[4];
        varT[0] = gb.CreateSPParameter("@Anydate", ParameterDirection.Input, SqlDbType.SmallDateTime, 40, txttgltrn.Text, typeof(DateTime));
        varT[1] = gb.CreateSPParameter("@module", ParameterDirection.Input, SqlDbType.VarChar, 40, "GL", typeof(string));
        varT[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        varT[3] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(String));
        ge.ListDataset = gb.GetDataJustOutPut("MccCheckTglTrn", varT, "constrmf");

        string xstatus = ge.ListDataset.Tables[0].Rows[0]["status"].ToString();
        DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());
        if (xstatus == "1")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Cek Tanggal!','Date diluar fiskal Bulan ini!','success','true');", true);
            txttgltrn.Text = xtanggal.ToString("dd-MM-yyyy");
       
        }

    }

    protected void txtjlhbayar_TextChanged(object sender, EventArgs e)
    {

        //decimal saldoawal; 
        //txtbayar.Text = string.Format("{0:N2}", saldoawal);
    }


    public void btnSerach_Click(object sender, EventArgs e)
    {
        try
        {


        var kodelgn = hdncustomer.Value;
        string norekening = HDNoRekening.Value;
        string kodecabang = HDNKodeCabang.Value;
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[6];
        var[0] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, kodelgn, typeof(string));
        var[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
        var[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CARIARMSTTBG", typeof(string));
        var[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[5] = gb.CreateSPParameter("@kodecabangf", ParameterDirection.Input, SqlDbType.VarChar, 50, kodecabang, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");
        if (ge.ListDataset.Tables[0].Rows.Count > 0)

            
        {
            txtkodelgn.Text = ge.ListDataset.Tables[0].Rows[0]["no_nasabah"].ToString();
            Txtkodecabang.Text = ge.ListDataset.Tables[0].Rows[0]["kodecabang"].ToString();
            txtNmSup.Text = ge.ListDataset.Tables[0].Rows[0]["nama_nasabah"].ToString();
            txtnorekening.Text = ge.ListDataset.Tables[0].Rows[0]["no_rekening"].ToString();
            txtSaldoPokok.Text = string.Format("{0:N2}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["terimabersihrp"].ToString()));
            txtmutasidebet.Text = string.Format("{0:N2}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["Setorantransfer"].ToString()));
            txtmutasikredit.Text = string.Format("{0:N2}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));


		         
            txtbayar.Text = string.Format("{0:N2}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));

            TxtNamaBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["BankRekeningtrf"].ToString();
            TxtNomorBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["NoRekeningtrf"].ToString();
            txtatasnamabankrening.Text = ge.ListDataset.Tables[0].Rows[0]["NamaRekeningtrf"].ToString();

            btnSimpan.Visible = true;
                btnSimpan.Enabled = true;

        }

        else
        {
            txtkodelgn.Text = "";
            txtNmSup.Text = "";

            Txtkodecabang.Text = "";

            TxtNamaBankRekeningTransfer.Text = "";
            TxtNomorBankRekeningTransfer.Text = "";
            txtatasnamabankrening.Text = "";
            txtSaldoPokok.Text = string.Format("{0:N2}", decimal.Parse("0"));
  

            txtmutasidebet.Text = string.Format("{0:N2}", decimal.Parse("0"));
            txtmutasikredit.Text = string.Format("{0:N2}", decimal.Parse("0"));

    
            txtnorekening.Text = "";

         


            btnSimpan.Enabled = false;


        }


     
        string customer = hdncustomer.Value;
        //string norekening = HDNoRekening.Value;
        pnltrn.Visible = true;

        DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[6];
        var1[0] = gb.CreateSPParameter("@Kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, customer, typeof(string));
        var1[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
        var1[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, Txtkodecabang.Text, typeof(String));

        var1[4] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTTRANSAKSITRANFER", typeof(string));
        var1[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var1, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "NoBukti asc";


        GRTP.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRTP.DataBind();

        GRTP.UseAccessibleHeader = true;

        GRTP.HeaderRow.TableSection = TableRowSection.TableHeader;

        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);

        }

        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }

    }
  

  

      
    [WebMethod]
    public static string GetCustomer(string InputText, string SessKdpershx, string SessBranchIDx)
    {
        List<string[]> listResult = new List<string[]>();

        // empResult.Add(KDBRG);
        DefaultClass.Global gb = new DefaultClass.Global();
        EntitiesClass.GlobalEntities ge = new EntitiesClass.GlobalEntities();

        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
        //Params[0] = gb.CreateSPParameter("@WhereCond", ParameterDirection.Input, SqlDbType.VarChar, 0, InputText, typeof(String));
        Params[0] = gb.CreateSPParameter("@WhereCond", ParameterDirection.Input, SqlDbType.VarChar, 0, InputText, typeof(String));
        Params[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpershx, typeof(String));
        Params[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchIDx, typeof(String));

        ge.ListDataset = gb.GetDataJustOutPut("dbo.AR_getCustomer_Saldo_Transfer", Params, "constrmf");

        listResult = gb.ConvertTable(ge.ListDataset.Tables[0]);

        var jsonSerialiser = new JavaScriptSerializer();
        var json = jsonSerialiser.Serialize(listResult);

        return json;

    }

    protected void GRData_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

        ReportDocument rprt = new ReportDocument();
        try
        {
            switch (e.CommandName)
            {   
                case "SET":
                    try
                    {
                        PnlFront.Visible = false;
                        pnladd.Visible = true;

                        pnlHeader.Visible = false;
                        blnadd = 1;
                        GRTP.Enabled = false;
                        PnlFront1.Visible = false;
                        btnCancel.Visible = true;
                        Btncancel1.Visible = false;
                        string kodelgn = ((Label)GRData1.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;
                        string norekening = ((Label)GRData1.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnorekening")).Text;

                        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[6];
                        var[0] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, kodelgn, typeof(string));
                        var[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
                        var[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CARIARMSTTBGNEW", typeof(string));
                        var[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                        var[5] = gb.CreateSPParameter("@kodecabangf", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");
                        if (ge.ListDataset.Tables[0].Rows.Count > 0)


                        {
                            txtkodelgn.Text = ge.ListDataset.Tables[0].Rows[0]["no_nasabah"].ToString();
                            Txtkodecabang.Text = ge.ListDataset.Tables[0].Rows[0]["kodecabang"].ToString();
                            txtNmSup.Text = ge.ListDataset.Tables[0].Rows[0]["nama_nasabah"].ToString();
                            txtnorekening.Text = ge.ListDataset.Tables[0].Rows[0]["no_rekening"].ToString();
                            txtSaldoPokok.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["terimabersihrp"].ToString()));
                            txtmutasidebet.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["Setorantransfer"].ToString()));
                            txtmutasikredit.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));

                            txtnamacabang.Text = ge.ListDataset.Tables[0].Rows[0]["cabang_nama"].ToString();

                            txtbayar.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));

                            TxtNamaBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["BankRekeningtrf"].ToString();
                            TxtNomorBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["NoRekeningtrf"].ToString();
                            txtatasnamabankrening.Text = ge.ListDataset.Tables[0].Rows[0]["NamaRekeningtrf"].ToString();

                            string folderPath = ge.ListDataset.Tables[0].Rows[0]["file_path_nasabah"].ToString();
                            string encrypted = gb.Encrypt(folderPath);

                            string secureUrl = ResolveUrl("~/SecurePdf.ashx?f=" + encrypted);
                            // tampilkan nama file atau path di link
                            txtPdfNasabah.Text = ge.ListDataset.Tables[0].Rows[0]["file_nasabah"].ToString();
                            txtPdfNasabah.NavigateUrl = "#";

                            // pakai window.open agar buka popup
                            txtPdfNasabah.Attributes["onclick"] = string.Format(
                                "window.open('{0}', '_blank', 'toolbar=yes,scrollbars=yes,resizable=yes,width=900,height=850'); return false;",
                                secureUrl
                            );


                            string folderPath2 = ge.ListDataset.Tables[0].Rows[0]["file_path_takeover"].ToString();
                            string encrypted2 = gb.Encrypt(folderPath2);
                            string secureUrl2 = ResolveUrl("~/SecurePdf.ashx?f=" + encrypted2);
                            // tampilkan nama file atau path di link
                            txtPdfTakeOver.Text = ge.ListDataset.Tables[0].Rows[0]["file_takeover"].ToString();
                            txtPdfTakeOver.NavigateUrl = "#";

                            // pakai window.open agar buka popup
                            txtPdfTakeOver.Attributes["onclick"] = string.Format(
                                "window.open('{0}', '_blank', 'toolbar=yes,scrollbars=yes,resizable=yes,width=900,height=850');",
                                secureUrl2
                            );

                            Pnlfooter4.Visible = true;
                            btnSimpan.Visible = true;
                            btndelete.Visible = false;



                        }

                        else
                        {
                            txtkodelgn.Text = "";
                            txtNmSup.Text = "";

                            Txtkodecabang.Text = "";
                            txtnamacabang.Text = "";

                            TxtNamaBankRekeningTransfer.Text = "";
                            TxtNomorBankRekeningTransfer.Text = "";
                            txtatasnamabankrening.Text = "";
                            txtSaldoPokok.Text = string.Format("{0:N0}", decimal.Parse("0"));


                            txtmutasidebet.Text = string.Format("{0:N0}", decimal.Parse("0"));
                            txtmutasikredit.Text = string.Format("{0:N0}", decimal.Parse("0"));


                            txtnorekening.Text = "";




                            btnSimpan.Enabled = false;


                        }



                        string customer = kodelgn;
                        //string norekening = HDNoRekening.Value;
                        pnltrn.Visible = true;

                        DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[6];
                        var1[0] = gb.CreateSPParameter("@Kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, customer, typeof(string));
                        var1[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
                        var1[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
                        var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, Txtkodecabang.Text, typeof(String));

                        var1[4] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTTRANSAKSITRANFER", typeof(string));
                        var1[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var1, "constrmf");

                        ge.ListDataset.Tables[0].DefaultView.Sort = "NoBukti asc";


                        GRTP.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        GRTP.DataBind();

                        GRTP.UseAccessibleHeader = true;

                        GRTP.HeaderRow.TableSection = TableRowSection.TableHeader;

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);


                    }
                    catch (Exception ex)
                    {

                    }

                    break;
                case "SETDEL":
                    try
                    {
                        PnlFront.Visible = false;
                        pnladd.Visible = true;

                        pnlHeader.Visible = false;
                        blnadd = 1;
                        GRTP.Enabled = false;
                        PnlFront1.Visible = false;
                        btnCancel.Visible = true;
                        Btncancel1.Visible = false;
                        string kodelgn = ((Label)GRData1.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;
                        string norekening = ((Label)GRData1.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnorekening")).Text;

                        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[6];
                        var[0] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, kodelgn, typeof(string));
                        var[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
                        var[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CARIARMSTTBGNEW", typeof(string));
                        var[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                        var[5] = gb.CreateSPParameter("@kodecabangf", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var, "constrmf");
                        if (ge.ListDataset.Tables[0].Rows.Count > 0)


                        {
                            txtkodelgn.Text = ge.ListDataset.Tables[0].Rows[0]["no_nasabah"].ToString();
                            Txtkodecabang.Text = ge.ListDataset.Tables[0].Rows[0]["kodecabang"].ToString();
                            txtNmSup.Text = ge.ListDataset.Tables[0].Rows[0]["nama_nasabah"].ToString();
                            txtnorekening.Text = ge.ListDataset.Tables[0].Rows[0]["no_rekening"].ToString();
                            txtSaldoPokok.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["terimabersihrp"].ToString()));
                            txtmutasidebet.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["Setorantransfer"].ToString()));
                            txtmutasikredit.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));

                            txtnamacabang.Text = ge.ListDataset.Tables[0].Rows[0]["cabang_nama"].ToString();

                            txtbayar.Text = string.Format("{0:N0}", decimal.Parse(ge.ListDataset.Tables[0].Rows[0]["sisasaldo"].ToString()));

                            TxtNamaBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["BankRekeningtrf"].ToString();
                            TxtNomorBankRekeningTransfer.Text = ge.ListDataset.Tables[0].Rows[0]["NoRekeningtrf"].ToString();
                            txtatasnamabankrening.Text = ge.ListDataset.Tables[0].Rows[0]["NamaRekeningtrf"].ToString();

                            string folderPath = ge.ListDataset.Tables[0].Rows[0]["file_path_nasabah"].ToString();
                            string encrypted = gb.Encrypt(folderPath);

                            string secureUrl = ResolveUrl("~/SecurePdf.ashx?f=" + encrypted);
                            // tampilkan nama file atau path di link
                            txtPdfNasabah.Text = ge.ListDataset.Tables[0].Rows[0]["file_nasabah"].ToString();
                            txtPdfNasabah.NavigateUrl = "#";

                            // pakai window.open agar buka popup
                            txtPdfNasabah.Attributes["onclick"] = string.Format(
                                "window.open('{0}', '_blank', 'toolbar=yes,scrollbars=yes,resizable=yes,width=900,height=850'); return false;",
                                secureUrl
                            );


                            string folderPath2 = ge.ListDataset.Tables[0].Rows[0]["file_path_takeover"].ToString();
                            string encrypted2 = gb.Encrypt(folderPath2);
                            string secureUrl2 = ResolveUrl("~/SecurePdf.ashx?f=" + encrypted2);
                            // tampilkan nama file atau path di link
                            txtPdfTakeOver.Text = ge.ListDataset.Tables[0].Rows[0]["file_takeover"].ToString();
                            txtPdfTakeOver.NavigateUrl = "#";

                            // pakai window.open agar buka popup
                            txtPdfTakeOver.Attributes["onclick"] = string.Format(
                                "window.open('{0}', '_blank', 'toolbar=yes,scrollbars=yes,resizable=yes,width=900,height=850');",
                                secureUrl2
                            );

                            Pnlfooter4.Visible = true;
                            btnSimpan.Visible = true;
                            btndelete.Visible = false;



                        }

                        else
                        {
                            txtkodelgn.Text = "";
                            txtNmSup.Text = "";

                            Txtkodecabang.Text = "";
                            txtnamacabang.Text = "";

                            TxtNamaBankRekeningTransfer.Text = "";
                            TxtNomorBankRekeningTransfer.Text = "";
                            txtatasnamabankrening.Text = "";
                            txtSaldoPokok.Text = string.Format("{0:N0}", decimal.Parse("0"));


                            txtmutasidebet.Text = string.Format("{0:N0}", decimal.Parse("0"));
                            txtmutasikredit.Text = string.Format("{0:N0}", decimal.Parse("0"));


                            txtnorekening.Text = "";




                            btnSimpan.Enabled = false;


                        }



                        string customer = kodelgn;
                        //string norekening = HDNoRekening.Value;
                        pnltrn.Visible = true;

                        DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[6];
                        var1[0] = gb.CreateSPParameter("@Kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 30, customer, typeof(string));
                        var1[1] = gb.CreateSPParameter("@norekening", ParameterDirection.Input, SqlDbType.VarChar, 30, norekening, typeof(string));
                        var1[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
                        var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, Txtkodecabang.Text, typeof(String));

                        var1[4] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTDELETETRANSAKSITRANFER", typeof(string));
                        var1[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var1, "constrmf");

                        ge.ListDataset.Tables[0].DefaultView.Sort = "NoBukti asc";


                        GRTP.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        GRTP.DataBind();

                        GRTP.UseAccessibleHeader = true;

                        GRTP.HeaderRow.TableSection = TableRowSection.TableHeader;

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);

                    }
                    catch (Exception ex)
                    {

                    }

                    break;




            }

        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }

    protected void UploadfotoPdfNasabah(object sender, EventArgs e)
    {

    }

    protected void UploadfotoPdfTakeOver(object sender, EventArgs e)
    {

    }
}