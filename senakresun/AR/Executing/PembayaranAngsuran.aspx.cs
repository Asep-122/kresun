using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Net;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;

public partial class AR_Executing_PembayaranAngsuran : Page
{
    private readonly Global gb = new Global();
    private readonly GlobalEntities ge = new GlobalEntities();

    #region Session

    private string SessLoginID { get { return Convert.ToString(Session["SessLoginID"]); } }
    private string SessBranchID { get { return Convert.ToString(Session["SessBranchID"]); } }
    private string SessKoperasiID { get { return Convert.ToString(Session["SessKoperasiID"]); } }
    private string SessKdpersh { get { return Convert.ToString(Session["SessKdpersh"]); } }

    #endregion

    #region Page Lifecycle

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtTanggalBayar.Text = DateTime.Today.ToString("yyyy-MM-dd");
            pnlJournalPreview.Visible = false;
            btnSimpan.Enabled = false;
            LoadCoaBank();
            LoadData();
        }
    }

    #endregion

    #region Load Data

    private void LoadData()
    {
        Guid idPengajuan;
        Guid idKartuAngsuran;

        if (!Guid.TryParse(Request.QueryString["id_pengajuan"], out idPengajuan))
        {
            Warn("ID pengajuan tidak valid.");
            DisableForm();
            return;
        }

        if (!Guid.TryParse(Request.QueryString["id_kartu_angsuran"], out idKartuAngsuran))
        {
            Warn("ID kartu angsuran tidak valid.");
            DisableForm();
            return;
        }

        hfIdPengajuan.Value = idPengajuan.ToString();
        hfIdKartuAngsuran.Value = idKartuAngsuran.ToString();

        DataSet ds = Execute(
            "DETAIL_PEMBAYARAN_EXECUTING",
            idPengajuan,
            idKartuAngsuran,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            SessLoginID
        );

        string errorMessage = GetErrorMessage(ds);

        if (!String.IsNullOrWhiteSpace(errorMessage))
        {
            Warn(errorMessage);
            DisableForm();
            return;
        }

        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        {
            Warn("Data pembayaran tidak ditemukan.");
            DisableForm();
            return;
        }

        LoadHeader(ds.Tables[0].Rows[0]);

        if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
        {
            rptAngsuran.DataSource = ds.Tables[1];
            rptAngsuran.DataBind();
        }
        else
        {
            Warn("Detail angsuran tidak ditemukan.");
        }
    }

    private void LoadHeader(DataRow row)
    {
        txtNomorPengajuan.Text = GetValue(row, "nomor_pengajuan");
        txtKoperasi.Text = GetValue(row, "koperasi");
        txtTotalNOA.Text = GetValue(row, "jumlah_noa");
        txtPlafon.Text = GetValue(row, "total_plafond");
    }

    private void LoadCoaBank()
    {
        List<Global.SqlHelper> parameters = new List<Global.SqlHelper>
    {
        gb.CreateSPParameter("@State", ParameterDirection.Input, SqlDbType.VarChar, 100, "LIST_COA_BANK", typeof(string)),
        gb.CreateSPParameter("@SessionID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)),
        gb.CreateSPParameter("@SessionBranchID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
        gb.CreateSPParameter("@SessKoperasiID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string))
    };

        DataSet dt = gb.GetDataJustOutPut(
            "EXECUTING_PEMBAYARAN_ANGSURAN",
            parameters.ToArray(),
            "constrmf"
        );

        ddlCoaBank.DataSource = dt.Tables[0];
        ddlCoaBank.DataTextField = "Text";
        ddlCoaBank.DataValueField = "Value";
        ddlCoaBank.DataBind();
    }

    #endregion

    #region Save Payment

    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        Guid idPengajuan;
        Guid idKartuAngsuran;
        short nomorAngsuran;
        DateTime tanggalBayar;

        if (!ValidatePaymentSelection())
        {
            return;
        }

        Guid.TryParse(hfIdPengajuan.Value, out idPengajuan);
        Guid.TryParse(hfIdKartuAngsuran.Value, out idKartuAngsuran);
        Int16.TryParse(hfNomorAngsuran.Value, out nomorAngsuran);
        DateTime.TryParseExact(
            txtTanggalBayar.Text,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out tanggalBayar);

        try
        {
            DataSet paymentResult = Execute(
                "SAVE_PEMBAYARAN_EXECUTING",
                idPengajuan,
                idKartuAngsuran,
                nomorAngsuran,
                tanggalBayar,
                null,
                null,
                null,
                null,
                ddlCoaBank.SelectedValue.Trim(),
                "BANK",
                txtNoReferensi.Text.Trim(),
                txtKeterangan.Text.Trim(),
                SessLoginID
            );

            string paymentError = GetErrorMessage(paymentResult);

            if (!String.IsNullOrWhiteSpace(paymentError) && !String.Equals(paymentError, "Success", StringComparison.OrdinalIgnoreCase))
            {
                Warn(paymentError);
                return;
            }

            Success("Pembayaran angsuran dan jurnal berhasil disimpan.");
            ClearPaymentForm();
            LoadData();
        }
        catch (Exception ex)
        {
            Warn(ex.Message);
        }
    }

    #endregion

    #region Execute Stored Procedure

    private DataSet Execute(
        string state,
        Guid idPengajuan,
        Guid idKartuAngsuran,
        short? nomorAngsuran,
        DateTime? tanggalPembayaran,
        decimal? nominalPembayaran,
        decimal? nominalPokok,
        decimal? nominalBunga,
        decimal? nominalDenda,
        string coaBank,
        string metodePembayaran,
        string noReferensi,
        string keterangan,
        string createdBy)
    {

        List<Global.SqlHelper> parameters = new List<Global.SqlHelper>
        {
            gb.CreateSPParameter("@State", ParameterDirection.Input, SqlDbType.VarChar, 100, state, typeof(string)),
            gb.CreateSPParameter("@SessionID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)),
            gb.CreateSPParameter("@SessionBranchID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
            gb.CreateSPParameter("@SessKoperasiID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string)),
            gb.CreateSPParameter("@SessKdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string)),
            gb.CreateSPParameter("@IdPembayaran", ParameterDirection.Input, SqlDbType.UniqueIdentifier, 0, DBNull.Value, typeof(Guid)),
            gb.CreateSPParameter("@IdPengajuan", ParameterDirection.Input, SqlDbType.UniqueIdentifier, 0, idPengajuan == Guid.Empty ? (object)DBNull.Value : idPengajuan, typeof(Guid)),
            gb.CreateSPParameter("@IdKartuAngsuran", ParameterDirection.Input, SqlDbType.UniqueIdentifier, 0, idKartuAngsuran == Guid.Empty ? (object)DBNull.Value : idKartuAngsuran, typeof(Guid)),
            gb.CreateSPParameter("@NomorAngsuran", ParameterDirection.Input, SqlDbType.SmallInt, 0, nomorAngsuran.HasValue ? (object)nomorAngsuran.Value : DBNull.Value, typeof(short)),
            gb.CreateSPParameter("@TanggalPembayaran", ParameterDirection.Input, SqlDbType.Date, 0, tanggalPembayaran.HasValue ? (object)tanggalPembayaran.Value : DBNull.Value, typeof(DateTime)),
            gb.CreateSPParameter("@NominalPembayaran", ParameterDirection.Input, SqlDbType.Money, 0, nominalPembayaran.HasValue ? (object)nominalPembayaran.Value : DBNull.Value, typeof(decimal)),
            gb.CreateSPParameter("@NominalPokok", ParameterDirection.Input, SqlDbType.Money, 0, nominalPokok.HasValue ? (object)nominalPokok.Value : DBNull.Value, typeof(decimal)),
            gb.CreateSPParameter("@NominalBunga", ParameterDirection.Input, SqlDbType.Money, 0, nominalBunga.HasValue ? (object)nominalBunga.Value : DBNull.Value, typeof(decimal)),
            gb.CreateSPParameter("@NominalDenda", ParameterDirection.Input, SqlDbType.Money, 0, nominalDenda.HasValue ? (object)nominalDenda.Value : DBNull.Value, typeof(decimal)),
            gb.CreateSPParameter("@CoaBank", ParameterDirection.Input, SqlDbType.VarChar, 10, String.IsNullOrWhiteSpace(coaBank) ? (object)DBNull.Value : coaBank.Trim(), typeof(string)),
            gb.CreateSPParameter("@MetodePembayaran", ParameterDirection.Input, SqlDbType.VarChar, 30, String.IsNullOrWhiteSpace(metodePembayaran) ? (object)DBNull.Value : metodePembayaran.Trim(), typeof(string)),
            gb.CreateSPParameter("@NoReferensi", ParameterDirection.Input, SqlDbType.VarChar, 100, String.IsNullOrWhiteSpace(noReferensi) ? (object)DBNull.Value : noReferensi.Trim(), typeof(string)),
            gb.CreateSPParameter("@Keterangan", ParameterDirection.Input, SqlDbType.VarChar, 500, String.IsNullOrWhiteSpace(keterangan) ? (object)DBNull.Value : keterangan.Trim(), typeof(string)),
            gb.CreateSPParameter("@CreatedBy", ParameterDirection.Input, SqlDbType.VarChar, 20, String.IsNullOrWhiteSpace(createdBy) ? (object)DBNull.Value : createdBy.Trim(), typeof(string))
        };

        return gb.GetDataJustOutPut("EXECUTING_PEMBAYARAN_ANGSURAN", parameters.ToArray(), "constrmf");
    }

    #endregion

    #region Data Helpers

    private string GetValue(DataRow row, string columnName)
    {
        if (row == null || row.Table == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value) return String.Empty;
        return Convert.ToString(row[columnName]);
    }

    private string GetErrorMessage(DataSet ds)
    {
        if (ds == null || ds.Tables.Count == 0) return String.Empty;

        foreach (DataTable table in ds.Tables)
        {
            if (table == null || table.Rows.Count == 0 || !table.Columns.Contains("ErrMsg")) continue;

            string message = Convert.ToString(table.Rows[0]["ErrMsg"]);

            if (!String.IsNullOrWhiteSpace(message)) return message;
        }

        return String.Empty;
    }

    #endregion

    private bool ValidatePaymentSelection()
    {
        Guid idPengajuan;
        Guid idKartuAngsuran;
        short nomorAngsuran;
        DateTime tanggalBayar;

        if (!Guid.TryParse(hfIdPengajuan.Value, out idPengajuan))
        {
            Warn("ID pengajuan tidak valid.");
            return false;
        }

        if (!Guid.TryParse(hfIdKartuAngsuran.Value, out idKartuAngsuran))
        {
            Warn("Pilih angsuran terlebih dahulu.");
            return false;
        }

        if (!Int16.TryParse(hfNomorAngsuran.Value, out nomorAngsuran))
        {
            Warn("Nomor angsuran tidak valid.");
            return false;
        }

        if (String.IsNullOrWhiteSpace(ddlCoaBank.SelectedValue))
        {
            Warn("COA Bank wajib dipilih.");
            return false;
        }

        if (!DateTime.TryParseExact(
            txtTanggalBayar.Text,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out tanggalBayar))
        {
            Warn("Tanggal pembayaran tidak valid.");
            return false;
        }

        return true;
    }

    #region Form Helpers

    private void ClearPaymentForm()
    {
        hfIdPengajuan.Value = String.Empty;
        hfIdKartuAngsuran.Value = String.Empty;
        hfNomorAngsuran.Value = String.Empty;

        ddlCoaBank.SelectedIndex = 0;
        txtTanggalBayar.Text = DateTime.Today.ToString("yyyy-MM-dd");
        txtNoReferensi.Text = String.Empty;
        txtKeterangan.Text = String.Empty;

        pnlJournalPreview.Visible = false;
        btnSimpan.Enabled = false;
    }

    private void DisableForm()
    {
        if (btnSimpan != null) btnSimpan.Enabled = false;
    }

    #endregion

    #region Alert Helpers

    private void Warn(string message)
    {
        RegisterAlert("WarningAlert", message);
    }

    private void Success(string message)
    {
        RegisterAlert("SweetAlert", message);
    }

    private void RegisterAlert(string functionName, string message)
    {
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        string safeMessage = serializer.Serialize(message ?? String.Empty);
        string script = functionName + "(" + safeMessage + ");";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), script, true);
    }

    #endregion


    private sealed class PaymentJournalLine
    {
        public string KodeGL { get; set; }
        public string NamaGL { get; set; }
        public string Keterangan { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }

    protected void btnPreviewJournal_Click(object sender, EventArgs e)
    {
        Guid idPengajuan;
        Guid idKartuAngsuran;
        short nomorAngsuran;
        DateTime tanggalBayar;

        pnlJournalPreview.Visible = false;
        btnSimpan.Enabled = false;

        if (!ValidatePaymentSelection())
        {
            return;
        }

        Guid.TryParse(hfIdPengajuan.Value, out idPengajuan);
        Guid.TryParse(hfIdKartuAngsuran.Value, out idKartuAngsuran);
        Int16.TryParse(hfNomorAngsuran.Value, out nomorAngsuran);
        DateTime.TryParseExact(
            txtTanggalBayar.Text,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out tanggalBayar);

        try
        {
            DataSet ds = Execute(
                "PREVIEW_JOURNAL_PEMBAYARAN",
                idPengajuan,
                idKartuAngsuran,
                nomorAngsuran,
                tanggalBayar,
                null,
                null,
                null,
                null,
                ddlCoaBank.SelectedValue.Trim(),
                "BANK",
                txtNoReferensi.Text.Trim(),
                txtKeterangan.Text.Trim(),
                SessLoginID
            );

            BindJournalPreview(ds);
        }
        catch (Exception ex)
        {
            pnlJournalPreview.Visible = false;
            btnSimpan.Enabled = false;
            Warn(ex.Message);
        }
    }

    //private void BindJournalPreview(DataSet ds)
    //{
    //    if (ds == null || ds.Tables.Count < 2)
    //        throw new Exception("Data preview journal tidak lengkap.");

    //    DataTable journalTable = ds.Tables[1];

    //    if (journalTable == null || journalTable.Rows.Count == 0)
    //        throw new Exception("Detail journal tidak ditemukan.");

    //    DataView debitView = new DataView(journalTable);
    //    debitView.RowFilter = "TypeJournal = 'D'";

    //    DataView creditView = new DataView(journalTable);
    //    creditView.RowFilter = "TypeJournal = 'C'";

    //    GRJournalDebit.DataSource = debitView;
    //    GRJournalDebit.DataBind();

    //    GRJournalCredit.DataSource = creditView;
    //    GRJournalCredit.DataBind();

    //    decimal totalDebit = 0m;
    //    decimal totalCredit = 0m;

    //    foreach (DataRow row in journalTable.Rows)
    //    {
    //        if (journalTable.Columns.Contains("Debit") &&
    //            row["Debit"] != DBNull.Value)
    //        {
    //            totalDebit += Convert.ToDecimal(row["Debit"]);
    //        }

    //        if (journalTable.Columns.Contains("Credit") &&
    //            row["Credit"] != DBNull.Value)
    //        {
    //            totalCredit += Convert.ToDecimal(row["Credit"]);
    //        }
    //    }

    //    lblJournalTotalDebit.Text =
    //        totalDebit.ToString("N0", new CultureInfo("id-ID"));

    //    lblJournalTotalCredit.Text =
    //        totalCredit.ToString("N0", new CultureInfo("id-ID"));

    //    bool isBalanced = totalDebit == totalCredit;

    //    lblJournalBalanceStatus.Text =
    //        isBalanced ? "Status: BALANCE" : "Status: NOT BALANCE";

    //    lblJournalBalanceDescription.Text =
    //        isBalanced
    //            ? "Total debit dan credit sudah seimbang."
    //            : "Total debit dan credit belum seimbang.";

    //    pnlJournalPreview.Visible = true;
    //    btnSimpan.Enabled = isBalanced;
    //}

    private void BindJournalPreview(DataSet ds)
    {
        if (ds == null || ds.Tables.Count < 2)
        {
            throw new Exception("Data preview journal tidak lengkap.");
        }

        DataTable journalTable = ds.Tables[1];

        if (journalTable == null || journalTable.Rows.Count == 0)
        {
            throw new Exception("Detail journal tidak ditemukan.");
        }

        DataView debitView = new DataView(journalTable);
        debitView.RowFilter = "TypeJournal = 'D'";

        DataView creditView = new DataView(journalTable);
        creditView.RowFilter = "TypeJournal = 'C'";

        GRJournalDebit.DataSource = debitView;
        GRJournalDebit.DataBind();

        GRJournalCredit.DataSource = creditView;
        GRJournalCredit.DataBind();

        decimal totalDebit = 0m;
        decimal totalCredit = 0m;

        foreach (DataRow row in journalTable.Rows)
        {
            if (journalTable.Columns.Contains("Debit") && row["Debit"] != DBNull.Value)
            {
                totalDebit += Convert.ToDecimal(row["Debit"]);
            }

            if (journalTable.Columns.Contains("Credit") && row["Credit"] != DBNull.Value)
            {
                totalCredit += Convert.ToDecimal(row["Credit"]);
            }
        }

        lblJournalTotalDebit.Text = totalDebit.ToString("N0", new CultureInfo("id-ID")); 
        lblJournalTotalCredit.Text = totalCredit.ToString("N0", new CultureInfo("id-ID"));

        bool isBalanced = totalDebit == totalCredit;

        lblJournalBalanceStatus.Text = isBalanced ? "Status: BALANCE" : "Status: NOT BALANCE"; 
        lblJournalBalanceDescription.Text = isBalanced
            ? "Total debit dan credit sudah seimbang."
            : "Total debit dan credit belum seimbang.";

        pnlJournalPreview.Visible = true;
        btnSimpan.Enabled = isBalanced;
    }

    protected void rptAngsuran_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "CETAK_JOURNAL")
            return;

        string[] args = Convert.ToString(e.CommandArgument).Split('|');

        if (args.Length != 3)
        {
            Warn("Parameter journal pembayaran tidak valid.");
            return;
        }

        string no_referensi = args[2].Trim().ToString();

        Guid idKartuAngsuran;
        if (!Guid.TryParse(args[0], out idKartuAngsuran))
        {
            Warn("ID kartu angsuran tidak valid.");
            return;
        }

        short nomorAngsuran;
        if (!short.TryParse(args[1], out nomorAngsuran))
        {
            Warn("Nomor angsuran tidak valid.");
            return;
        }

        if (string.IsNullOrEmpty(args[2]))
        {
            Warn("Nomor referensi tidak valid.");
            return;
        }

        ReportDocument rprt = new ReportDocument();
        try
        {

            var paramJournal = new List<DefaultClass.Global.SqlHelper>
                {
                    gb.CreateSPParameter("@NoReferensi", ParameterDirection.Input, SqlDbType.VarChar, 40, no_referensi, typeof(string)),
                    gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "JOURNAL_PEMBAYARAN", typeof(string)),
                    gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string)),
                    gb.CreateSPParameter("@SESSKDPERSH", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string)),
                    gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string))
                    //gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))
                };

            ge.ListDataTable = gb.GetDataJustOutPut("dbo.EXECUTING_PEMBAYARAN_ANGSURAN", paramJournal.ToArray(), "constrmf").Tables[0];

            if (ge.ListDataTable.Rows.Count > 0)
            {
                rprt.Load(Server.MapPath("~/AR/Executing/Report/GL.STD.RPT.010.rpt"));
                rprt.SetDataSource(ge.ListDataTable);
                //Response.Buffer = false;
                // Clear the response content and headers
                Response.ClearContent();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");
                Response.End();

            }

            return;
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
                GC.Collect();
            }
        }
    }
}