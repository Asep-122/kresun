using DefaultClass;
using EntitiesClass;
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.Services;
using iTextSharp.text.pdf;
using System.Linq;



public partial class KP_Process_CreateDeviasi : System.Web.UI.Page
{
    
    Global gb = new DefaultClass.Global();
    GlobalEntities ge = new GlobalEntities();

    Global gbx = new DefaultClass.Global();
    GlobalEntities gex = new GlobalEntities();


    public string SessLoginID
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

    public string SessKoperasiID
    {
        get { return Session["SessKoperasiID"].ToString(); }
        set { ViewState["SessKoperasiID"] = value; }
    }
    public string CultureName
    {
        get { return (string)ViewState["CultureName"]; }
        set { ViewState["CultureName"] = value; }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindGridEntity();
        }

        DivReasonVisibility();

    }

    private void DivReasonVisibility() {
        switch (ddlPurpose.SelectedValue.ToLower())
        {
            case "deviasi":
                divReason.Visible = true;
                break;

            case "lain - lain":
                divReason.Visible = true;
                break;

            default:
                divReason.Visible = false;
            break;
        }
    }

    public void BindGridEntity()
    {


        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[4];
        x[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        x[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CREATELISTDEVIASI", typeof(string));
        x[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", x, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "CreateDate desc";


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;
        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;




        DefaultClass.Global.SqlHelper[] xl = new DefaultClass.Global.SqlHelper[4];
        xl[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        xl[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "ListLinkPurpose", typeof(string));
        xl[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        xl[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        gex.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xl, "constrmf");

        ddlLinkPurpose.DataSource = gex.ListDataset.Tables[0].DefaultView.ToTable();
        ddlLinkPurpose.DataTextField = "Nama";
        ddlLinkPurpose.DataValueField = "Kode";
        ddlLinkPurpose.DataBind();            
        
        
        DefaultClass.Global.SqlHelper[] xi = new DefaultClass.Global.SqlHelper[5];
        xi[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        xi[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTPURPOSE", typeof(string));
        xi[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        xi[3] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlLinkPurpose.SelectedValue, typeof(string));
        xi[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        gex.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xi, "constrmf");

        ddlPurpose.DataSource = gex.ListDataset.Tables[0].DefaultView.ToTable();
        ddlPurpose.DataTextField = "Purpose";
        ddlPurpose.DataValueField = "KodePurpose";
        ddlPurpose.DataBind();


    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        pnlHeader.Visible = false;
        PnlFront.Visible = false;
        pnlData.Visible = true;
        pnlNasabah.Visible = true;
        btnDelete.Visible = false;
        pnlUploadDokument.Visible = true;
    }

    protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ReportDocument rprt = new ReportDocument();
        switch (e.CommandName)
        {
            case "SET":

                try
                {
                    //string register
                    txtNoBukti.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    txtnonasabah.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;
                    txtNamaDebitur.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnamadebitur")).Text;
                    txtNoPen.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnopensiun")).Text;
                    txtTo.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblto")).Text;
                    txtTitle.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltitle")).Text;
                    ddlDept.SelectedValue = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldept")).Text;

                    txtnonasabah.Enabled = false;
                    btnDelete.Visible = false;
                    //txtPurpose.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpurpose")).Text;
                    var lbl = GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpurpose") as Label;

                    //                    ddlPurpose.SelectedIndex = 0;

                    DefaultClass.Global.SqlHelper[] xi = new DefaultClass.Global.SqlHelper[5];
                    xi[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                    xi[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "GetListDeviasi", typeof(string));
                    xi[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    xi[3] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, txtNoBukti.Text, typeof(string));
                    xi[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    gex.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xi, "constrmf");

                    if (gex.ListDataset.Tables[0].Rows.Count > 0)
                    {
                        DefaultClass.Global.SqlHelper[] xt = new DefaultClass.Global.SqlHelper[5];
                        xt[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                        xt[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTPURPOSE", typeof(string));
                        xt[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                        xt[3] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 50, gex.ListDataset.Tables[0].Rows[0]["LinkPurpose"].ToString(), typeof(string));
                        xt[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xt, "constrmf");

                        ddlPurpose.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        ddlPurpose.DataTextField = "Purpose";
                        ddlPurpose.DataValueField = "KodePurpose";
                        ddlPurpose.DataBind();



                        ddlLinkPurpose.SelectedValue = gex.ListDataset.Tables[0].Rows[0]["LinkPurpose"].ToString();
                        txtPdf1.Text = gex.ListDataset.Tables[0].Rows[0]["FilePathPdf"].ToString();
                        string namefile = gex.ListDataset.Tables[0].Rows[0]["FileNamePdf"].ToString();

                        txtfilename1.Text = namefile;
                        txtfilename1.NavigateUrl = ResolveUrl("~/Files/Kresun/Disposisi/" + namefile);
                        string purpose = gex.ListDataset.Tables[0].Rows[0]["Purpose"].ToString();
                            
                        string[] selectedPurpose = purpose.Split(',');

                        foreach (ListItem item in ddlPurpose.Items)
                        {
                            item.Selected = selectedPurpose.Contains(item.Value);
                        }

                    }

                    // if (gex.ListDataset.Table)


           
                    txtReason.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreason")).Text;

                    txtPrihal.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblperihal")).Text;
                    hdnEditorContent.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbleditor")).Text;

                    string safeValue = hdnEditorContent.Value.Replace("'", "\\'");
                    string script = "setTimeout(function() { if(window.quill) quill.root.innerHTML = '" + safeValue + "'; }, 500);";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetQuillContent", script, true);

                    PnlFront.Visible = false;
                    pnlData.Visible = true;
                    pnlNasabah.Visible = true;
                    pnlUploadDokument.Visible = true;
                    pnlHeader.Visible = false;
                    ddlLinkPurpose.Enabled = false;
                    ddlPurpose.Enabled = false;

                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "disablePurpose",
                        "$('#" + ddlPurpose.ClientID + "').prop('disabled', true).selectpicker('refresh');",
                        true
                    ); DivReasonVisibility();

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
                    Paramsc[0] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
                    Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "REPORTDEVIASI", typeof(string));
                    Paramsc[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    Paramsc[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    Paramsc[4] = gb.CreateSPParameter("@Level", ParameterDirection.Input, SqlDbType.Int, 10, 0, typeof(int));
                    Paramsc[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    ge.ListDataTable = gb.GetDataJustOutPut("KP_Deviasi", Paramsc, "constrmf").Tables[0];

                    if (ge.ListDataTable.Rows.Count > 0)
                    {


                        rprt.Load(Server.MapPath("~/Kresun/Report/Deviasi.rpt"));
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
            case "Approve":
                try
                {



                    string NoBukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[6];
                    var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "APPROVECREATEDEVIASI", typeof(string));
                    var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    var1[4] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, NoBukti, typeof(string));
                    var1[5] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
                    ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", var1, "constrmf");
                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','','top-right','success','true');", true);
                    }

                    GRData.UseAccessibleHeader = true;
                    GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                    gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }
                break;
            case "SETDELETE":
                try
                {
                    txtNoBukti.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    txtnonasabah.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;
                    txtNamaDebitur.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnamadebitur")).Text;
                    txtNoPen.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnopensiun")).Text;
                    txtTo.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblto")).Text;
                    txtTitle.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltitle")).Text;
                    ddlDept.SelectedValue = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldept")).Text;

                    txtnonasabah.Enabled = false;

                    //txtPurpose.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpurpose")).Text;
                    var lbl = GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpurpose") as Label;

                    //                    ddlPurpose.SelectedIndex = 0;

                    DefaultClass.Global.SqlHelper[] xi = new DefaultClass.Global.SqlHelper[5];
                    xi[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                    xi[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "GetListDeviasi", typeof(string));
                    xi[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    xi[3] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, txtNoBukti.Text, typeof(string));
                    xi[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    gex.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xi, "constrmf");

                    if (gex.ListDataset.Tables[0].Rows.Count > 0)
                    {
                        DefaultClass.Global.SqlHelper[] xt = new DefaultClass.Global.SqlHelper[5];
                        xt[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                        xt[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTPURPOSE", typeof(string));
                        xt[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                        xt[3] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 50, gex.ListDataset.Tables[0].Rows[0]["LinkPurpose"].ToString(), typeof(string));
                        xt[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xt, "constrmf");

                        ddlPurpose.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        ddlPurpose.DataTextField = "Purpose";
                        ddlPurpose.DataValueField = "KodePurpose";
                        ddlPurpose.DataBind();



                        ddlLinkPurpose.SelectedValue = gex.ListDataset.Tables[0].Rows[0]["LinkPurpose"].ToString();
                        txtPdf1.Text = gex.ListDataset.Tables[0].Rows[0]["FilePathPdf"].ToString();
                        string namefile = gex.ListDataset.Tables[0].Rows[0]["FileNamePdf"].ToString();

                        txtfilename1.Text = namefile;
                        txtfilename1.NavigateUrl = ResolveUrl("~/Files/Kresun/Disposisi/" + namefile);
                        string purpose = gex.ListDataset.Tables[0].Rows[0]["Purpose"].ToString();

                        string[] selectedPurpose = purpose.Split(',');

                        foreach (ListItem item in ddlPurpose.Items)
                        {
                            item.Selected = selectedPurpose.Contains(item.Value);
                        }

                    }

                    // if (gex.ListDataset.Table)



                    txtReason.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreason")).Text;

                    txtPrihal.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblperihal")).Text;
                    hdnEditorContent.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbleditor")).Text;

                    string safeValue = hdnEditorContent.Value.Replace("'", "\\'");
                    string script = "setTimeout(function() { if(window.quill) quill.root.innerHTML = '" + safeValue + "'; }, 500);";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetQuillContent", script, true);

                    PnlFront.Visible = false;
                    pnlData.Visible = true;
                    pnlNasabah.Visible = true;
                    pnlUploadDokument.Visible = true;
                    pnlHeader.Visible = false;
                    ddlLinkPurpose.Enabled = false;
                    ddlPurpose.Enabled = false;
                    btnSimpan.Visible = false;
                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "disablePurpose",
                        "$('#" + ddlPurpose.ClientID + "').prop('disabled', true).selectpicker('refresh');",
                        true
                    ); DivReasonVisibility();

                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                    gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }
                break;

        }


    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("CreateDeviasi.aspx");

    }


    protected string btnafterDelete()
    {

        return Page.ClientScript.GetPostBackEventReference(LinkButton1, string.Empty, true);
    }


    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        string STATE = (string.IsNullOrEmpty(txtNoBukti.Text) ? "INSERTDEVIASI" : "UPDATEDEVIASI");
        string editorContent =  hdnEditorContent.Value;

        // Contoh: simpan ke database atau tampilkan


        try
        {

            if (txtNoBukti.Text == "")
            {
                txtNamaDebitur.Text = HDNamaDebiturVal.Value;
            }

            if (string.IsNullOrWhiteSpace(txtnonasabah.Text) || string.IsNullOrWhiteSpace(txtNamaDebitur.Text))
            {
                ScriptManager.RegisterStartupScript( 
                    this,
                    this.GetType(),
                    "Javascript",
                    "Alertfailed('Error!', 'Mohon Pilih Nomor Nasabah dan Nama Nasabah berdasarkan List', 'warning', 'true');",
                    true
                );

                return;
            }

            if(ddlPurpose.SelectedValue == string.Empty)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "Javascript",
                    "Alertfailed('Error!', 'Mohon Pilih Purpose berdasarkan List', 'warning', 'true');",
                    true
                );

                return;

            }          
            
            if(editorContent.ToString() == string.Empty)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "Javascript",
                    "Alertfailed('Error!', 'Mohon Isi Kolom Editor terlebih dahulu', 'warning', 'true');",
                    true
                );

                return;

            }

            string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();
            string bukti = "DEV" + date.ToString();

            string nobukti = (string.IsNullOrEmpty(txtNoBukti.Text) ? bukti : txtNoBukti.Text);



            List<string> selectedValues = new List<string>();

            foreach (ListItem item in ddlPurpose.Items)
            {
                if (item.Selected)
                {
                    selectedValues.Add(item.Value);
                }
            }

            string purpose = string.Join(",", selectedValues);


            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[19];
            var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, STATE, typeof(string));
            var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            var1[4] = gb.CreateSPParameter("@To", ParameterDirection.Input, SqlDbType.VarChar, 50, txtTo.Text, typeof(string));
            var1[5] = gb.CreateSPParameter("@Title", ParameterDirection.Input, SqlDbType.VarChar, 100, txtTitle.Text, typeof(string));
            var1[6] = gb.CreateSPParameter("@Dept", ParameterDirection.Input, SqlDbType.VarChar, 100, ddlDept.SelectedValue, typeof(string));
            //var1[7] = gb.CreateSPParameter("@Purpose", ParameterDirection.Input, SqlDbType.VarChar, 50, txtPurpose.Text, typeof(string));
            var1[7] = gb.CreateSPParameter("@Purpose", ParameterDirection.Input, SqlDbType.VarChar, 100, purpose.ToString(), typeof(string));
            var1[8] = gb.CreateSPParameter("@Perihal", ParameterDirection.Input, SqlDbType.VarChar, 100, txtPrihal.Text, typeof(string));
            var1[9] = gb.CreateSPParameter("@Editor", ParameterDirection.Input, SqlDbType.Text, -1, editorContent, typeof(string));
            var1[10] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
            var1[11] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
            var1[12] = gb.CreateSPParameter("@Reason", ParameterDirection.Input, SqlDbType.VarChar, 100, txtReason.Text, typeof(string));
            var1[13] = gb.CreateSPParameter("@NoNasabah", ParameterDirection.Input, SqlDbType.VarChar, 100, HDNoNasabah.Value, typeof(string));
            var1[14] = gb.CreateSPParameter("@NamaDebitur", ParameterDirection.Input, SqlDbType.VarChar, 100, txtNamaDebitur.Text, typeof(string));
            var1[15] = gb.CreateSPParameter("@NoPensiun", ParameterDirection.Input, SqlDbType.VarChar, 100, txtNoPen.Text, typeof(string));
            var1[16] = gb.CreateSPParameter("@FileName", ParameterDirection.Input, SqlDbType.VarChar, 100, txtfilename1.Text, typeof(string));
            var1[17] = gb.CreateSPParameter("@FilePath", ParameterDirection.Input, SqlDbType.VarChar, 1000, txtPdf1.Text, typeof(string));
            var1[18] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 1000, ddlLinkPurpose.SelectedValue, typeof(string));
            ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", var1, "constrmf");
            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','','top-right','success','true');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string NoBukti = txtNoBukti.Text;

                    DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[5];
                    x[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
                    x[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "DELETEDEVIASI", typeof(string));
                    x[2] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, NoBukti, typeof(string));
                    x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    x[4] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("KP_DEVIASI", x, "constrmf");
        if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Delete Done!','','top-right','success','true');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

        }
    }


    [WebMethod]
    public static string GetNoNasabah(string InputText, string SessionBranchID,string kodelinkpurpose)
    {
        List<string[]> listResult = new List<string[]>();

        string no_nasabah = InputText;

        // empResult.Add(KDBRG);
        DefaultClass.Global gb = new DefaultClass.Global();
        EntitiesClass.GlobalEntities ge = new EntitiesClass.GlobalEntities();

        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
        //Params[0] = gb.CreateSPParameter("@WhereCond", ParameterDirection.Input, SqlDbType.VarChar, 0, InputText, typeof(String));
        Params[0] = gb.CreateSPParameter("@kodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 3, SessionBranchID, typeof(String));
        Params[1] = gb.CreateSPParameter("@no_nasabah", ParameterDirection.Input, SqlDbType.VarChar, 50, no_nasabah, typeof(String));
        Params[2] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 50, kodelinkpurpose, typeof(String));   

        ge.ListDataset = gb.GetDataJustOutPut("dbo.KP_getCustomer_Disposisi", Params, "constrmf");

        listResult = gb.ConvertTable(ge.ListDataset.Tables[0]);

        var jsonSerialiser = new JavaScriptSerializer();
        var json = jsonSerialiser.Serialize(listResult);

        return json;

    }

    protected void btnPdf1_Click(object sender, EventArgs e)
    {
        try
        {
            if(txtNoBukti.Text == "")
            {
                txtNamaDebitur.Text = HDNamaDebiturVal.Value;
            }
            string extension = Path.GetExtension(fileuploadpdf1.FileName).ToLower();
            if (extension != ".pdf")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Hanya file PDF yang diperbolehkan!');", true);
                return;
            }

            int maxSize = 4 * 1024 * 1024; // 5 MB
            if (fileuploadpdf1.PostedFile.ContentLength > maxSize)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Ukuran file maksimal 4 MB!');", true);
                return;
            }

            string folderPath = Server.MapPath("~/Files/Kresun/Disposisi/");
            DateTime now = DateTime.Now;

            string namefile = SessBranchID +"_"+ fileuploadpdf1.FileName;
            txtfilename1.Text = namefile ;

            txtfilename1.NavigateUrl = ResolveUrl("~/Files/Kresun/Disposisi/" + namefile);



            //Check whether Directory (Folder) exists.
            if (!Directory.Exists(folderPath))
            {
                //If Directory (Folder) does not exists. Create it.
                Directory.CreateDirectory(folderPath);
            }

            txtPdf1.Text = "";

            string uploadedFile = Path.Combine(folderPath, namefile);
            string compressedFile = Path.Combine(folderPath, "tmp_" + namefile);

            fileuploadpdf1.SaveAs(uploadedFile);

            CompressPdf(uploadedFile, compressedFile);
            File.Delete(uploadedFile);
            File.Move(compressedFile, uploadedFile);

            txtPdf1.Text = "~/Files/Kresun/Disposisi/" + namefile;
            ScriptManager.RegisterStartupScript(this, this.GetType(),
            "scrollToImage",
            "setTimeout(function(){ document.getElementById('" + txtPdf1.ClientID + "').scrollIntoView({behavior: 'auto'}); }, 150);",
            true);

        }

        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }

    private void CompressPdf(string inputPath, string outputPath)
    {
        using (var reader = new PdfReader(inputPath))
        {
            reader.RemoveUnusedObjects();

            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                using (var document = new iTextSharp.text.Document(reader.GetPageSizeWithRotation(1)))
                {
                    PdfCopy copy = new PdfCopy(document, fs);
                    copy.SetFullCompression();
                    document.Open();

                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        PdfImportedPage page = copy.GetImportedPage(reader, i);
                        copy.AddPage(page);
                    }

                    document.Close();
                }
            }
        }
    }






    protected void ddlLinkPurpose_SelectedIndexChanged(object sender, EventArgs e)
    {

            DefaultClass.Global.SqlHelper[] xi = new DefaultClass.Global.SqlHelper[5];
            xi[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
            xi[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTPURPOSE", typeof(string));
            xi[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            xi[3] = gb.CreateSPParameter("@kodelinkpurpose", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlLinkPurpose.SelectedValue, typeof(string));
            xi[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            gex.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", xi, "constrmf");

            ddlPurpose.DataSource = gex.ListDataset.Tables[0].DefaultView.ToTable();
            ddlPurpose.DataTextField = "Purpose";
            ddlPurpose.DataValueField = "KodePurpose";
            ddlPurpose.DataBind();
            
            txtnonasabah.Text = string.Empty;
            txtNamaDebitur.Text = string.Empty;

    }
}