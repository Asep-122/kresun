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

public partial class Kresun_Process_FrontingAprove : System.Web.UI.Page
{
    Global gb = new DefaultClass.Global();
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

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //string pathFolder = Server.MapPath("~/Files/Fronting/Pengajuan");

            //if (Directory.Exists(pathFolder))
            //{
            //    Response.Write("Folder ditemukan:<br/>");
            //    Response.Write(pathFolder);
            //}
            //else
            //{
            //    Response.Write("Folder tidak ditemukan:<br/>");
            //    Response.Write(pathFolder);
            //}
            BindDropdownMarketing();
        }
    }

    private void BindDropdownMarketing()
    {
        try
        {
            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[13];
            param[0] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            param[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "DDLPENGAJUAN", typeof(string));
            param[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            param[3] = gb.CreateSPParameter("@id", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[4] = gb.CreateSPParameter("@nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[5] = gb.CreateSPParameter("@nomor_wa_pengajuan", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[6] = gb.CreateSPParameter("@nomor_hp", ParameterDirection.Input, SqlDbType.VarChar, 16, DBNull.Value, typeof(string));
            param[7] = gb.CreateSPParameter("@catatan_memo", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[8] = gb.CreateSPParameter("@file_ktp", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[9] = gb.CreateSPParameter("@path_file", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[10] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            param[11] = gb.CreateSPParameter("@full_URL", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[12] = gb.CreateSPParameter("@sumber_dana", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));


            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            //if (ge.ListDataset.Tables.Count > 0 && ge.ListDataset.Tables[0].Rows.Count > 0)
            //{
            //    ddlNomorMarketing.DataSource = ge.ListDataset.Tables[0];
            //    ddlNomorMarketing.DataTextField = "NamaKry";
            //    ddlNomorMarketing.DataValueField = "NamaKry"; 
            //    ddlNomorMarketing.DataBind();
            //    ddlNomorMarketing.Items.Insert(0, new ListItem("-- Pilih Marketing --", ""));
            //}

            if (ge.ListDataset.Tables.Count > 0 && ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                ddlNomorMarketing.DataSource = ge.ListDataset.Tables[0];
                ddlNomorMarketing.DataTextField = "id";
                ddlNomorMarketing.DataValueField = "id";
                ddlNomorMarketing.DataBind();
                ddlNomorMarketing.Items.Insert(0, new ListItem("-- Pilih Marketing --", ""));
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                //    "javascript:Alert('Simpan Berhasil!','Tidak Ada Nomor Marketing Yang Ditemukan','top-right','success');", true);
                string pesan = ge.ListDataset.Tables[0].Rows[0][0].ToString();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Tidak Ada Nomor Marketing Yang Ditemukan');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "\\'") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }
    protected void ddlNomorMarketing_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string selectedId = ddlNomorMarketing.SelectedValue.Trim();

            if (string.IsNullOrEmpty(selectedId))
            {
                txtNoHPCalonNasabah.Text = "";
                txtNominalPengajuan.Text = "";
                imgktp.Visible = false;
                pdfKtp.Visible = false;
                return;
            }

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[13];
            param[0] = gb.CreateSPParameter("@id", ParameterDirection.Input, SqlDbType.VarChar, 50, selectedId, typeof(string));
            param[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            param[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            param[3] = gb.CreateSPParameter("@nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[4] = gb.CreateSPParameter("@nomor_wa_pengajuan", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[5] = gb.CreateSPParameter("@nomor_hp", ParameterDirection.Input, SqlDbType.VarChar, 16, DBNull.Value, typeof(string));
            param[6] = gb.CreateSPParameter("@catatan_memo", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[7] = gb.CreateSPParameter("@file_ktp", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[8] = gb.CreateSPParameter("@path_file", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[9] = gb.CreateSPParameter("@full_URL", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[10] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTFronting", typeof(string));
            param[11] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            param[12] = gb.CreateSPParameter("@sumber_dana", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables.Count > 0 && ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                DataRow row = ge.ListDataset.Tables[0].Rows[0];

                txtNoHPCalonNasabah.Text = row["nomor_hp"] == DBNull.Value ? "" : row["nomor_hp"].ToString();

                txtNominalPengajuan.Text = row["nominal_pengajuan"] == DBNull.Value
                    ? ""
                    : Convert.ToDecimal(row["nominal_pengajuan"]).ToString("N0", new System.Globalization.CultureInfo("id-ID"));

                string pathFile = row["path_file"] == DBNull.Value ? null : row["path_file"].ToString();
                TampilkanPreviewFile(pathFile);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Data pengajuan tidak ditemukan.');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "\\'") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    private void TampilkanPreviewFile(string pathFile)
    {
        if (string.IsNullOrEmpty(pathFile))
        {
            imgktp.Visible = false;
            pdfKtp.Visible = false;
            return;
        }

        string ext = Path.GetExtension(pathFile).ToLower();

        if (ext == ".pdf")
        {
            pdfKtp.Visible = true;
            pdfKtp.Attributes["src"] = pathFile;


            pdfKtp.Attributes["style"] = "display: block; width: 550px; height: 500px; border: 1px solid #ddd;";

            imgktp.Visible = false;
        }
        else
        {
            imgktp.Visible = true;
            imgktp.ImageUrl = pathFile;

            imgktp.Style["display"] = "block";
            imgktp.Style["object-fit"] = "contain";

            pdfKtp.Visible = false;
        }
    }

    protected void approve_Click(object sender, EventArgs e)
    {
        try
        {
            string selectedId = ddlNomorMarketing.SelectedValue.Trim();

            if (string.IsNullOrEmpty(selectedId))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Silakan pilih nomor pengajuan terlebih dahulu.');", true);
                return;
            }

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[13];
            param[0] = gb.CreateSPParameter("@id", ParameterDirection.Input, SqlDbType.VarChar, 50, selectedId, typeof(string));
            param[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            param[2] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            param[3] = gb.CreateSPParameter("@nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[4] = gb.CreateSPParameter("@nomor_wa_pengajuan", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[5] = gb.CreateSPParameter("@nomor_hp", ParameterDirection.Input, SqlDbType.VarChar, 16, DBNull.Value, typeof(string));
            param[6] = gb.CreateSPParameter("@catatan_memo", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[7] = gb.CreateSPParameter("@file_ktp", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[8] = gb.CreateSPParameter("@path_file", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[9] = gb.CreateSPParameter("@full_URL", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[10] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "APROVE", typeof(string));
            param[11] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            param[12] = gb.CreateSPParameter("@sumber_dana", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            string hasil = ge.ListDataset.Tables[0].Rows[0][0].ToString();

            if (hasil.Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:Alert('Approve Berhasil!','Data pengajuan berhasil di-approve','top-right','success');", true);

                // Refresh dropdown & bersihkan form setelah approve sukses
                txtNoHPCalonNasabah.Text = "";
                txtNominalPengajuan.Text = "";
                imgktp.Visible = false;
                pdfKtp.Visible = false;
                BindDropdownMarketing();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('" + hasil.Replace("'", "\\'") + "');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "\\'") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

}