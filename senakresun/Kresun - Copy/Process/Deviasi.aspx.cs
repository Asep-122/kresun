using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Text.RegularExpressions;
using System.Globalization;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Activities.Statements;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data.SqlClient;



public partial class KP_Process_Deviasi : System.Web.UI.Page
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

    private string SessKdpersh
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
            Status_SelectedIndexChanged(sender, e);
        }


    }

    public void BindGridEntity()
    {


/*        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[4];
        x[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        x[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTDEVIASI", typeof(string));
        x[2] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));        
        x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", x, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "CreateDate desc";


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;*/
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        pnlHeader.Visible = false;
        PnlFront.Visible = false;
        pnlData.Visible = true;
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
                    txtTo.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblto")).Text;
                    txtTitle.Text= ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltitle")).Text;
                    ddlDept.SelectedValue = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldept")).Text;
                    txtPurpose.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpurpose")).Text;
                    txtNoBukti.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    txtPrihal.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblperihal")).Text;
                    hdnEditorContent.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbleditor")).Text;
/*                    var serializer = new JavaScriptSerializer();
                    string jsPerihal = serializer.Serialize(hdnEditorContent.Value);

                    ScriptManager.RegisterStartupScript(this, GetType(), "SetQuill",
                        $"setQuillContent({jsPerihal});", true);*/
                    PnlFront.Visible = false;
                    pnlData.Visible = true;
                    pnlUploadDokument.Visible = true;
                    pnlHeader.Visible = false;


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
                    string Level = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLevel")).Text;
                    //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;


                    DefaultClass.Global.SqlHelper[] Paramsc =    new DefaultClass.Global.SqlHelper[6];

                    Paramsc[0] = gb.CreateSPParameter(
                        "@NoBukti",
                        ParameterDirection.Input,
                        SqlDbType.VarChar, 50, nobukti, typeof(string));

                    Paramsc[1] = gb.CreateSPParameter(
                        "@STATE",
                        ParameterDirection.Input,
                        SqlDbType.VarChar, 50, "REPORTDEVIASI", typeof(string));

                    Paramsc[2] = gb.CreateSPParameter(
                        "@kdpersh",
                        ParameterDirection.Input,
                        SqlDbType.VarChar, 10, SessKdpersh, typeof(string));

                    Paramsc[3] = gb.CreateSPParameter(
                        "@kodecabang",
                        ParameterDirection.Input,
                        SqlDbType.VarChar, 10, SessBranchID, typeof(string));

                    Paramsc[4] = gb.CreateSPParameter(
                        "@Level",
                        ParameterDirection.Input,
                        SqlDbType.Int, 10, Convert.ToInt32(Level), typeof(int));

                    Paramsc[5] = gb.CreateSPParameter(
                        "@ErrMsg",
                        ParameterDirection.Output,
                        SqlDbType.VarChar, 8000,
                        ParameterDirection.Output, typeof(string));


                    ge.ListDataTable = gb.GetDataJustOutPut(
                        "KP_Deviasi", Paramsc, "constrmf"
                    ).Tables[0];

                    DataTable dtAsli = ge.ListDataTable;

                    if (dtAsli.Rows.Count > 0)
                    {

                        try
                        {
                            // 1. Generate Crystal Report
                            rprt.Load(Server.MapPath("~/Kresun/Report/Deviasi.rpt"));

                            rprt.SetDataSource(dtAsli);

                            // 2. Export Crystal Report ke MemoryStream
                            byte[] reportPdf;

                            using (Stream reportStream = rprt.ExportToStream(
                                ExportFormatType.PortableDocFormat))
                            {
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    reportStream.CopyTo(ms);
                                    reportPdf = ms.ToArray();
                                }
                            }

                            byte[] disposisiPdf = GetPdfDisposisi(nobukti);

                            byte[] finalPdf;

                            if (disposisiPdf == null || disposisiPdf.Length == 0)
                            {
                                // Jika PDF disposisi tidak ditemukan, tampilkan reportPdf saja
                                finalPdf = reportPdf;
                            }
                            else
                            {
                                // Jika PDF disposisi ditemukan, gabungkan kedua PDF
                                finalPdf = MergePdf(reportPdf, disposisiPdf);
                            }

                            // 5. Kirim PDF hasil gabungan ke browser
                            Response.Clear();
                            Response.Buffer = true;
                            Response.ContentType = "application/pdf";

                            Response.AddHeader(
                                "Content-Disposition",
                                "inline;filename=ReportDeviasi.pdf"
                            );

                            Response.BinaryWrite(finalPdf);
                            Response.Flush();

                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                        }
                        finally
                        {
                            rprt.Close();
                            rprt.Dispose();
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
                        rprt.Close();
                        rprt.Dispose();
                    }


                }

                break;
            case "Approve":
                try
                {
                    string NoBukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    string Level = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLevel")).Text;
                    string keteranganapprove = hdnKeteranganApprove.Value.ToString();
                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[8];
                    var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "APPROVEDEVIASI", typeof(string));
                    var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    var1[4] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, NoBukti, typeof(string));
                    var1[5] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
                    var1[6] = gb.CreateSPParameter("@Note", ParameterDirection.Input, SqlDbType.VarChar, -1, keteranganapprove, typeof(string));
                    var1[7] = gb.CreateSPParameter("@Level", ParameterDirection.Input, SqlDbType.Int, 50, Convert.ToInt32(Level) + 1, typeof(int));
                    ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", var1, "constrmf");
                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','You successfully Approve data','top-right','success','true');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

                    }
                }
                catch(Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                    gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }
                break;            
            case "Tolak":
                try
                {
                    string NoBukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    string Level = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLevel")).Text;
                    string keteranganapprove = hdnKeteranganApprove.Value.ToString();
                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[8];
                    var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "TOLAKDEVIASI", typeof(string));
                    var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
                    var1[4] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, NoBukti, typeof(string));
                    var1[5] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
                    var1[6] = gb.CreateSPParameter("@Note", ParameterDirection.Input, SqlDbType.VarChar, -1, keteranganapprove, typeof(string));
                    var1[7] = gb.CreateSPParameter("@Level", ParameterDirection.Input, SqlDbType.Int, 50, Convert.ToInt32(Level) + 1, typeof(int));
                    ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", var1, "constrmf");
                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','You successfully Approve data','top-right','success','true');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

                    }
                }
                catch(Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                    gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }
                break;

        }


    }


    private byte[] GetPdfDisposisi(string noBukti)
    {
        byte[] pdfData = null;

        using (SqlConnection conn = new SqlConnection(
            System.Configuration.ConfigurationManager
            .ConnectionStrings["constrmf"].ConnectionString))
        {
            string query = @"
            SELECT FilePathPdf
            FROM Deviasi
            WHERE NoBukti = @NoBukti
        ";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@NoBukti", SqlDbType.VarChar, 50).Value = noBukti;

                conn.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    // Ambil lokasi file dari database
                    string pdfPath = result.ToString();

                    // Convert virtual path menjadi physical path
                    string physicalPath = Server.MapPath(pdfPath);

                    // Pastikan file tersedia
                    if (File.Exists(physicalPath))
                    {
                        // Baca file PDF menjadi byte[]
                        pdfData = File.ReadAllBytes(physicalPath);
                    }
                    else
                    {
                        throw new Exception("File PDF tidak ditemukan: " + pdfPath);
                    }
                }
            }
        }

        return pdfData;
    }

    private byte[] MergePdf(byte[] reportPdf, byte[] disposisiPdf)
    {
        using (MemoryStream outputStream = new MemoryStream())
        {
            Document document = new Document();
            PdfCopy pdfCopy = new PdfCopy(document, outputStream);

            document.Open();

            // PDF 1: Crystal Report Deviasi
            PdfReader reader1 = new PdfReader(reportPdf);

            for (int i = 1; i <= reader1.NumberOfPages; i++)
            {
                pdfCopy.AddPage(pdfCopy.GetImportedPage(reader1, i));
            }

            reader1.Close();

            // PDF 2: PDF Disposisi
            PdfReader reader2 = new PdfReader(disposisiPdf);

            for (int i = 1; i <= reader2.NumberOfPages; i++)
            {
                pdfCopy.AddPage(pdfCopy.GetImportedPage(reader2, i));
            }

            reader2.Close();

            document.Close();

            return outputStream.ToArray();
        }
    }

    private DataTable BuatTabelFoto(string htmlQuill, string kdDokumen)
    {
        DataTable dtFoto = new DataTable("dtFoto");

        dtFoto.Columns.Add("KdDokumen", typeof(string));
        dtFoto.Columns.Add("NoUrut", typeof(int));
        dtFoto.Columns.Add("Foto", typeof(byte[]));

        if (string.IsNullOrWhiteSpace(htmlQuill))
            return dtFoto;

        MatchCollection matches = Regex.Matches(
            htmlQuill,
            @"<img[^>]+src\s*=\s*[""'](?<src>[^""']+)[""']",
            RegexOptions.IgnoreCase
        );

        int noUrut = 1;

        foreach (Match match in matches)
        {
            try
            {
                string src = HttpUtility.HtmlDecode(match.Groups["src"].Value);
                byte[] imageBytes = null;

                // Gambar Quill dalam bentuk Base64
                if (src.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                {
                    string base64 = src.Substring(src.IndexOf(",") + 1);
                    imageBytes = Convert.FromBase64String(base64);
                }

                if (imageBytes != null)
                {
                    DataRow row = dtFoto.NewRow();
                    row["KdDokumen"] = kdDokumen;
                    row["NoUrut"] = noUrut;
                    row["Foto"] = imageBytes;
                    dtFoto.Rows.Add(row);

                    noUrut++;
                }
            }
            catch
            {
                // Jika ada gambar Base64 rusak, lewati gambar tersebut
            }
        }

        return dtFoto;
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("Deviasi.aspx");

    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string editorContent = hdnEditorContent.Value;

            // Contoh: simpan ke database atau tampilkan
            Response.Write("<pre>" + Server.HtmlEncode(editorContent) + "</pre>");

            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[10];
            var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            var1[8] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATEFILE", typeof(string));
            var1[9] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            ge.ListDataset = gb.GetDataJustOutPut("KP_MASTER_PERMOHONAN_NEW", var1, "constrmf");
            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','You successfully delete data','top-right','success','true');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

            }
        }
        catch(Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }

    protected string btnafterDelete()
    {

        return Page.ClientScript.GetPostBackEventReference(LinkButton1, string.Empty, true);
    }


    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        string editorContent =  hdnEditorContent.Value;

        // Contoh: simpan ke database atau tampilkan


        try
        {
            string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();
            string nobukti = "DEV" + date.ToString();

            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[12];
            var1[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "INSERTDEVIASI", typeof(string));
            var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            var1[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            var1[4] = gb.CreateSPParameter("@To", ParameterDirection.Input, SqlDbType.VarChar, 50, txtTo.Text, typeof(string));
            var1[5] = gb.CreateSPParameter("@Title", ParameterDirection.Input, SqlDbType.VarChar, 50, txtTitle.Text, typeof(string));
            var1[6] = gb.CreateSPParameter("@Dept", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlDept.SelectedValue, typeof(string));
            var1[7] = gb.CreateSPParameter("@Purpose", ParameterDirection.Input, SqlDbType.VarChar, 50, txtPurpose.Text, typeof(string));
            var1[8] = gb.CreateSPParameter("@Perihal", ParameterDirection.Input, SqlDbType.VarChar, 50, txtPrihal.Text, typeof(string));
            var1[9] = gb.CreateSPParameter("@Editor", ParameterDirection.Input, SqlDbType.Text, 0, editorContent, typeof(string));
            var1[10] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
            var1[11] = gb.CreateSPParameter("@NoBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
            ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", var1, "constrmf");
            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Save Done!','You successfully simpan data','top-right','success','true');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertfailed('Error!','" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "','success','true');", true);

            }
        }
        catch(Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

        }
    }

    protected void Status_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlStatus.SelectedValue == "-" )
            {
                return;
            }

            DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[6];
            x[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
            x[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LISTSTATUSDEVIASI", typeof(string));
            x[2] = gb.CreateSPParameter("@UserLogin", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string));
            x[3] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlStatus.SelectedValue, typeof(string));
            x[4] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            x[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("KP_Deviasi", x, "constrmf");

            DataView dv = ge.ListDataset.Tables[0].DefaultView;
            dv.Sort = "CreateDate desc";

            DataTable dt = dv.ToTable();
                
            GRData.DataSource = dt;
            GRData.DataBind();

            for (int i = 0; i < GRData.Rows.Count; i++)
            {
                GridViewRow row = GRData.Rows[i];

                LinkButton btnApprove = (LinkButton)row.FindControl("btnApproveAntrian");
                LinkButton btnTolak = (LinkButton)row.FindControl("BtnTolak");

                if (btnApprove == null)
                    continue;

                string userLogin = dt.Rows[i]["UserLogin"].ToString().Trim();

                bool isAuthorized = false;

                string[] users = userLogin.Split(',');

                foreach (string user in users)
                {
                    if (user.Trim().Equals(
                        SessLoginID.ToString().Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        isAuthorized = true;
                        break;
                    }
                }

                if (ddlStatus.SelectedValue == "Progress" && isAuthorized)
                {
                    btnApprove.Visible = true;

                    if (btnTolak != null)
                        btnTolak.Visible = true;
                }
                else
                {
                    btnApprove.Visible = false;

                    if (btnTolak != null)
                        btnTolak.Visible = false;
                }
            }

            if (GRData.Rows.Count > 0)
            {
                GRData.UseAccessibleHeader = true;
                GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "Javascript",
                "javascript:SweetAlert('" + ex.Message.Replace("'", "") + "');",
                true);

            gb.SaveErroLog(
                ex.Message,
                Path.GetFileName(Request.Path),
                SessLoginID,
                Server.MapPath("~/ErrorLog/" +
                "ErrorLog" +
                DateTime.Now.ToString("MMyyyy") +
                ".xml"));
        }
    }
}