
using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Net;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;


public partial class AR_Executing_ApprovalExecuting : System.Web.UI.Page
{
    private string SessLoginID { get { return Session["SessLoginID"].ToString(); } }
    private string SessBranchID { get { return Session["SessBranchID"].ToString(); } }
    private string SessKoperasiID { get { return Session["SessKoperasiID"].ToString(); } }
    private string SessKdpersh { get { return Session["SessKdpersh"].ToString(); } }


    private Global gb = new Global();
    private GlobalEntities ge = new GlobalEntities();

    private ExecutingCalculationResult _currentCalculation;

    private sealed class ExecutingConfiguration
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public DataTable FormulaTable { get; set; }
        public DataTable MappingTable { get; set; }
        public DataTable ValidationTable { get; set; }
    }

    public sealed class ExecutingJournalLine
    {
        public int Nomor { get; set; }
        public string FieldName { get; set; }
        public string KodeGL { get; set; }
        public string NamaGL { get; set; }
        public string Description { get; set; }
        public string CostCenter { get; set; }
        public decimal JlhDebit { get; set; }
        public decimal JlhKredit { get; set; }
    }

    private sealed class ExecutingJournalResult
    {
        public List<ExecutingJournalLine> Lines { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public bool IsBalanced { get; set; }

        public ExecutingJournalResult()
        {
            Lines = new List<ExecutingJournalLine>();
        }
    }

    private ExecutingConfiguration ReadExecutingConfiguration(DataSet ds)
    {
        if (ds == null)
            throw new Exception("Response konfigurasi executing kosong.");

        if (ds.Tables.Count < 3)
            throw new Exception("Response konfigurasi executing tidak lengkap. " + "Minimal membutuhkan 3 result set.");

        DataTable statusTable = ds.Tables[0];

        if (statusTable == null || statusTable.Rows.Count == 0)
            throw new Exception("Status validasi konfigurasi executing tidak ditemukan.");

        DataRow statusRow = statusTable.Rows[0];

        bool isValid = false;

        if (statusTable.Columns.Contains("IsValid") && statusRow["IsValid"] != DBNull.Value)
            isValid = Convert.ToBoolean(statusRow["IsValid"]);

        string message = "";

        if (statusTable.Columns.Contains("Message") && statusRow["Message"] != DBNull.Value)
            message = Convert.ToString(statusRow["Message"]);

        var configuration = new ExecutingConfiguration
        {
            IsValid = isValid,
            Message = message,
            FormulaTable = ds.Tables[1],
            MappingTable = ds.Tables[2],
            ValidationTable = ds.Tables.Count > 3 ? ds.Tables[3] : null
        };

        if (!configuration.IsValid)
            throw new Exception("Konfigurasi executing tidak valid. " + configuration.Message);

        if (configuration.FormulaTable == null || configuration.FormulaTable.Rows.Count == 0)
            throw new Exception("Formula executing tidak ditemukan.");

        if (configuration.MappingTable == null || configuration.MappingTable.Rows.Count == 0)
            throw new Exception("Mapping jurnal COA executing tidak ditemukan.");

        if (!configuration.MappingTable.Columns.Contains("MappingType"))
            throw new Exception("Kolom MappingType tidak tersedia pada result Mapping EXECUTING_CONFIGURATION_GET.");

        return configuration;
    }

    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadListApproval(); }

    private DefaultClass.Global.SqlHelper[] GetParameters(string state, Guid? id, string keterangan)
    {
        var list = new List<DefaultClass.Global.SqlHelper>
        {
            gb.CreateSPParameter("@STATE",ParameterDirection.Input,SqlDbType.VarChar,50,state,typeof(string)),
            gb.CreateSPParameter("@SESSIONID",ParameterDirection.Input,SqlDbType.VarChar,50,SessLoginID,typeof(string)),
            gb.CreateSPParameter("@SESSIONBRANCHID",ParameterDirection.Input,SqlDbType.VarChar,10,SessBranchID,typeof(string)),
            gb.CreateSPParameter("@SESSIONKOPERASIID",ParameterDirection.Input,SqlDbType.VarChar,10,SessKoperasiID,typeof(string)),
            gb.CreateSPParameter("@ID",ParameterDirection.Input,SqlDbType.UniqueIdentifier,0,id.HasValue ? (object)id.Value : DBNull.Value,typeof(Guid)),
            gb.CreateSPParameter("@BANK",ParameterDirection.Input,SqlDbType.VarChar,10,string.IsNullOrWhiteSpace(hfKodeBankFacility.Value) ? (object)DBNull.Value : hfKodeBankFacility.Value.Trim(),typeof(string)),
            gb.CreateSPParameter("@KETERANGAN",ParameterDirection.Input,SqlDbType.VarChar,-1,string.IsNullOrWhiteSpace(keterangan) ? (object)DBNull.Value : keterangan,typeof(string)),
            gb.CreateSPParameter("@KODE_TRANSAKSI",ParameterDirection.Input,SqlDbType.VarChar,10,"EX",typeof(string)),
            gb.CreateSPParameter("@NOMOR_BUKTI_GL",ParameterDirection.Input,SqlDbType.VarChar,40,DBNull.Value,typeof(string)),

            gb.CreateSPParameter("@NOMOR_SPK",ParameterDirection.Input,SqlDbType.VarChar,100,string.IsNullOrWhiteSpace(txtPersetujuan.Text) ? (object)DBNull.Value : txtPersetujuan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@NOMOR_JAMINAN_REALISASI",ParameterDirection.Input,SqlDbType.VarChar,100,string.IsNullOrWhiteSpace(txtNoJaminan.Text) ? (object)DBNull.Value : txtNoJaminan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@TOTAL_REALISASI",ParameterDirection.Input,SqlDbType.Decimal,0,GetTotalRealisasiParameter(),typeof(decimal)),
            gb.CreateSPParameter("@TENOR_REALISASI",ParameterDirection.Input,SqlDbType.SmallInt,0,GetTenorRealisasiParameter(),typeof(short)),
            gb.CreateSPParameter("@BUNGA_REALISASI",ParameterDirection.Input,SqlDbType.Decimal,0,GetBungaRealisasiParameter(),typeof(decimal)),
            gb.CreateSPParameter("@TANGGAL_REALISASI",ParameterDirection.Input,SqlDbType.Date,0,GetTanggalRealisasiParameter(),typeof(DateTime)),

            gb.CreateSPParameter("@ErrMsg",ParameterDirection.Output,SqlDbType.VarChar,8000,ParameterDirection.Output,typeof(string))
        };

        return list.ToArray();
    }

    private decimal GetTotalRealisasiParameter()
    {
        if (string.IsNullOrWhiteSpace(txtTerRealisasi.Text))
            return 0m;

        return ParseDecimal(txtTerRealisasi.Text);
    }

    private short GetTenorRealisasiParameter()
    {
        short value;

        if (short.TryParse(txtRealisasiTenor.Text.Trim(), out value))
            return value;

        return 0;
    }

    private decimal GetBungaRealisasiParameter()
    {
        if (string.IsNullOrWhiteSpace(txtBungaAnuitas.Text))
            return 0m;

        return ParseDecimal(txtBungaAnuitas.Text);
    }

    private DateTime GetTanggalRealisasiParameter()
    {
        DateTime value;

        if (DateTime.TryParse(txtTglRealisasi.Text.Trim(), out value))
            return value.Date;

        return DateTime.Now.Date;
    }

    private DataSet Execute(string state, Guid? id, string keterangan)
    {
        return gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", GetParameters(state, id, keterangan), "constrmf");
    }

    private void LoadListApproval()
    {
        pnlList.Visible = true;
        pnlDetail.Visible = false;

        try
        {
            DataSet ds = Execute("LIST_APPROVAL_PENGAJUAN", null, null);

            GRListApproval.DataSource = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : null;
            GRListApproval.DataBind();
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e) { LoadListApproval(); }

    protected void GRListApproval_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DETAIL")
        {
            Guid id;
            if (!Guid.TryParse(Convert.ToString(e.CommandArgument), out id))
            {
                ShowWarning("ID pengajuan tidak valid.");
                return;
            }

            LoadDetail(id);

            return;
        }
        else if (e.CommandName == "CETAK_JOURNAL")
        {

            ReportDocument rprt = new ReportDocument();

            try
            {

                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string nobukti = Convert.ToString(GRListApproval.DataKeys[rowIndex]["nomor_pengajuan"]).Trim();

                var paramJournal = new List<DefaultClass.Global.SqlHelper>
                {
                    gb.CreateSPParameter("@NOMOR_BUKTI_GL", ParameterDirection.Input, SqlDbType.VarChar, 40, nobukti, typeof(string)),
                    gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "JOURNAL_REALISASI", typeof(string)),
                    gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string)),
                    gb.CreateSPParameter("@SESSKDPERSH", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string)),
                    gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
                    gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))
                };

                ge.ListDataTable = gb.GetDataJustOutPut("dbo.EXECUTING_PENGAJUAN_PEMBIAYAAN", paramJournal.ToArray(), "constrmf").Tables[0];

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

        return;
    }

    private void LoadDetail(Guid id)
    {
        try
        {
            DataSet ds = Execute("DETAIL_APPROVAL_PENGAJUAN", id, null);
            if (ds == null || ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                ShowWarning("Data pengajuan tidak ditemukan.");
                return;
            }

            DataRow h = ds.Tables[0].Rows[0];
            hfIdPengajuan.Value = id.ToString();
            txtNomorPengajuan.Text = Value(h, "nomor_pengajuan");
            txtBank.Text = Value(h, "nama_bank_facility");
            hfKodeBankFacility.Value = Value(h, "bank_facility");
            //txtKoperasi.Text = Value(h, "koperasi");
            //txtPejabatBank.Text = Value(h, "pejabat_bank_facility");
            //txtPerihal.Text = Value(h, "perihal");
            //txtPlafon.Text = ds.Tables[1].Columns["plafond"];

            if (ds.Tables.Count > 1 && ds.Tables[1].Columns.Contains("plafond"))
            {
                // Menggunakan string kosong "" untuk parameter filter jika ingin menghitung seluruh baris
                object sumObject = ds.Tables[1].Compute("SUM(plafond)", "");

                // Tangani kemungkinan jika hasilnya DBNull (misal tabel kosong)
                decimal totalPlafond = sumObject != DBNull.Value ? Convert.ToDecimal(sumObject) : 0;

                // Tampilkan ke kontrol WebForm (contoh: Label)
                txtPlafon.Text = totalPlafond.ToString("N0");
                txtTerRealisasi.Text = totalPlafond.ToString("N0");
            }

            txtTenor.Text = Value(h, "tenor_bulan");
            txtBunga.Text = Value(h, "bunga");
            txtSkema.Text = Value(h, "skema");
            txtJaminan.Text = Value(h, "jaminan");
            txtNoJaminan.Text = Value(h, "jaminan");
            txtRealisasiTenor.Text = Value(h, "tenor_bulan");
            txtBungaAnuitas.Text = Value(h, "bunga");
            txtTglRealisasi.Text = DateTime.Now.ToString("yyyy-MM-dd");

            GRDetailNOA.DataSource = ds.Tables[1];
            GRDetailNOA.DataBind();

            pnlList.Visible = false;
            pnlDetail.Visible = true;
        }
        catch (Exception ex) { ShowWarning(ex.Message); }
    }

    private DataSet GetExecutingConfiguration()
    {
        var list = new List<DefaultClass.Global.SqlHelper>
        {
            gb.CreateSPParameter("@KodeForm", ParameterDirection.Input, SqlDbType.VarChar, 50, "EXECUTING_REALISASI", typeof(string)),
            gb.CreateSPParameter("@KodeBank", ParameterDirection.Input, SqlDbType.VarChar, 50, hfKodeBankFacility.Value.Trim(), typeof(string))
        };

        return gb.GetDataJustOutPut("EXECUTING_CONFIGURATION_GET", list.ToArray(), "constrmf");
    }

    private sealed class ExecutingCalculationResult
    {
        public Dictionary<string, decimal> Values { get; set; }
        public Dictionary<string, string> Formulas { get; set; }
        public ExecutingCalculationResult()
        {
            Values = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            Formulas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private string Value(DataRow row, string column)
    {
        return row.Table.Columns.Contains(column) && row[column] != DBNull.Value ? Convert.ToString(row[column]) : "";
    }

    private string GetColumnString(DataRow row, string column)
    {
        return row.Table.Columns.Contains(column) && row[column] != DBNull.Value ? Convert.ToString(row[column]) : null;
    }

    private decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        value = value.Trim().Replace("Rp", "").Replace("rp", "").Trim();

        decimal result;

        // Prioritaskan format invariant untuk nilai konfigurasi:
        // Misalkan: 0.5, 7.5, 386500000
        if (decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result))
        {
            return result;
        }

        // Fallback untuk format Indonesia:
        // 386.500.000
        if (decimal.TryParse(value, NumberStyles.Any, new CultureInfo("id-ID"), out result))
        {
            return result;
        }

        throw new Exception("Nilai bukan angka yang valid: " + value);
    }

    private string NormalizeFieldName(string field)
    {
        if (string.IsNullOrWhiteSpace(field))
            return null;

        return field.Trim().ToLowerInvariant();
    }


    private Dictionary<string, decimal> CalculateMappingValues(DataTable mapping, decimal plafond)
    {
        var values = new Dictionary<string, decimal>(
            StringComparer.OrdinalIgnoreCase
        );

        values["plafond"] = plafond;

        foreach (DataRow row in mapping.Rows)
        {
            string rawField = GetColumnString(row, "FieldName");

            if (string.IsNullOrWhiteSpace(rawField))
                rawField = GetColumnString(row, "field");

            if (string.IsNullOrWhiteSpace(rawField))
                continue;

            string field = NormalizeFieldName(rawField);
            string rawValue = GetColumnString(row, "Value");

            // NULL berarti field akan dihitung melalui formula.
            if (string.IsNullOrWhiteSpace(rawValue))
                continue;

            // 0.5 tetap 0.5, bukan 5 dan bukan hasil nominal.
            decimal value = ParseDecimal(rawValue);

            values[field] = value;
        }

        return values;
    }


    private Dictionary<string, string> GetFormulaDictionary(DataTable formulas)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (DataRow row in formulas.Rows)
        {
            string formulaCode = GetColumnString(row, "KodeFormula");
            string formula = GetColumnString(row, "Formula");

            if (string.IsNullOrWhiteSpace(formulaCode) || string.IsNullOrWhiteSpace(formula))
                continue;

            string fieldName = formulaCode.Trim().ToLowerInvariant();

            result[fieldName] = formula;
        }

        return result;
    }

    private decimal EvaluateFormula(string formula, Dictionary<string, decimal> values, Dictionary<string, string> formulas, HashSet<string> calculating)
    {
        /**
            Penting.
            KodeFormula pada table EXECUTING_FORMULA tidak boleh sama dengan field pada table EXECUTING_JURNAL_COA_MAPPING (berdasarkan KodeForm dan KodeBank)
            Selama Where KodeForm dan KodeBank tidak ada KodeFormula dan field yang sama tidak masalah.
         */

        if (string.IsNullOrWhiteSpace(formula)) return 0m;

        string expression = Regex.Replace(formula, @"\[([^\]]+)\](%)?", match =>
        {
            string field = NormalizeFieldName(match.Groups[1].Value);
            bool isPercent = match.Groups[2].Success;
            decimal value;

            if (formulas.ContainsKey(field))
            {
                if (calculating.Contains(field))
                    throw new Exception("Circular dependency pada formula field '" + field + "'.");

                calculating.Add(field);
                value = EvaluateFormula(formulas[field], values, formulas, calculating);
                calculating.Remove(field);

                values[field] = value;
            }
            else if (!values.TryGetValue(field, out value))
            {
                throw new Exception("Field '" + field + "' tidak ditemukan. Formula: " + formula);
            }

            return isPercent ? "(" + value.ToString(CultureInfo.InvariantCulture) + " / 100)" : value.ToString(CultureInfo.InvariantCulture);
        });

        try
        {
            using (var table = new DataTable())
            {
                object result = table.Compute(expression, null);

                if (result == null || result == DBNull.Value)
                    return 0m;

                return Convert.ToDecimal(result, CultureInfo.InvariantCulture);
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Gagal menghitung formula: " + formula + ". Expression: " + expression, ex);
        }
    }

    private ExecutingCalculationResult CalculateExecuting(ExecutingConfiguration configuration, decimal plafond)
    {
        if (configuration == null)
            throw new Exception("Konfigurasi executing tidak tersedia.");

        if (!configuration.IsValid)
            throw new Exception(configuration.Message);

        if (configuration.MappingTable == null || configuration.MappingTable.Rows.Count == 0)
            throw new Exception("Mapping jurnal COA tidak ditemukan.");

        if (configuration.FormulaTable == null || configuration.FormulaTable.Rows.Count == 0)
            throw new Exception("Formula executing tidak ditemukan.");

        var result = new ExecutingCalculationResult
        {
            Values = CalculateMappingValues(configuration.MappingTable, plafond),
            Formulas = GetFormulaDictionary(configuration.FormulaTable)
        };

        foreach (var formula in result.Formulas)
        {
            string field = formula.Key;

            if (result.Values.ContainsKey(field))
                continue;

            result.Values[field] = EvaluateFormula(
                formula.Value,
                result.Values,
                result.Formulas,
                new HashSet<string>(StringComparer.OrdinalIgnoreCase) { field }
            );
        }

        return result;
    }


    private decimal GetCalculationValue(
        Dictionary<string, decimal> values,
        string field)
    {
        if (string.IsNullOrWhiteSpace(field))
            throw new Exception("Nama field calculation kosong.");

        string normalizedField = NormalizeFieldName(field);

        decimal value;

        if (!values.TryGetValue(normalizedField, out value))
            throw new Exception("Field calculation tidak ditemukan: '" + field + "'. Field tersedia: " + string.Join(", ", values.Keys));

        return value;
    }

    private void SetMoney(TextBox textbox, decimal value) { textbox.Text = value.ToString("N0", new CultureInfo("id-ID")); }

    private void SetCalculationResult(ExecutingCalculationResult result)
    {
        SetMoney(txtBankTerimaBersih, GetCalculationValue(result.Values, "pembayaran_bersih"));
        SetMoney(txtCashCollateral, GetCalculationValue(result.Values, "cash_collateral"));
        SetMoney(txtByNotaris, GetCalculationValue(result.Values, "biaya_notaris"));
        SetMoney(txtByProvisiBank, GetCalculationValue(result.Values, "provisi"));
        SetMoney(txtByProvisiAdmBank, GetCalculationValue(result.Values, "administrasi"));
        SetMoney(txtByMaterai, GetCalculationValue(result.Values, "biaya_materai"));
        SetMoney(txtHutangExecuting, GetCalculationValue(result.Values, "hutang_executing"));
    }

    protected void btnHitung_Click(object sender, EventArgs e)
    {
        try
        {
            ExecutingJournalResult journal = BuildCurrentJournal();
            DataTable preview = CreateJournalPreviewTable(journal);
            DataView debitView = new DataView(preview);
            debitView.RowFilter = "TypeJournal = 'D'";
            DataView creditView = new DataView(preview);
            creditView.RowFilter = "TypeJournal = 'C'";

            GRJournalDebit.DataSource = debitView;
            GRJournalDebit.DataBind();

            GRJournalCredit.DataSource = creditView;
            GRJournalCredit.DataBind();

            string totalDebit = journal.TotalDebit.ToString("N0", new CultureInfo("id-ID"));
            string totalCredit = journal.TotalCredit.ToString("N0", new CultureInfo("id-ID"));

            lblJournalTotalDebit.Text = totalDebit;
            lblJournalTotalDebitHeader.Text = totalDebit;
            lblJournalTotalCredit.Text = totalCredit;
            lblJournalTotalCreditHeader.Text = totalCredit;

            lblJournalBalanceStatus.Text = journal.IsBalanced ? "Status: BALANCE" : "Status: NOT BALANCE";
            lblJournalBalanceDescription.Text = journal.IsBalanced ? "Total Debit dan Credit sudah seimbang." : "Total Debit dan Credit belum seimbang.";
            lblJournalBalanceStatus.CssClass = journal.IsBalanced ? "text-success" : "text-danger";

            pnlJournalPreview.Visible = true;

            txtKeterangan.Text = "Perhitungan dan journal preview berhasil.";

            btnApprove.Visible = true;
        }
        catch (Exception ex)
        {
            txtKeterangan.Text = ex.Message;
            ShowWarning(ex.Message);
        }
    }

    //protected void btnApprove_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        ExecutingJournalResult journal = BuildCurrentJournal();

    //        if (!journal.IsBalanced)
    //            throw new Exception("Journal tidak balance.");

    //        bool approved = ProcessApproval("APPROVE_PENGAJUAN", "Pengajuan berhasil di-approve.");

    //        if (!approved) 
    //            return;

    //        DataTable detailTable = CreateJournalDataTable(journal.Lines);

    //        string errMsg;
    //        bool success = SaveExecutingJournal(
    //            detailTable,
    //            txtNomorPengajuan.Text.Trim(),
    //            //"EXECUTING",
    //            "EX",
    //            //hfKodeBankFacility.Value.Trim(),
    //            "-",
    //            1m,
    //            txtKeterangan.Text.Trim(),
    //            DateTime.Now,
    //            SessKdpersh,
    //            SessBranchID,
    //            //Guid.NewGuid().ToString(),
    //            txtNomorPengajuan.Text.Trim(),
    //            SessLoginID,
    //            out errMsg
    //        );

    //        if (!success)
    //        {
    //            ShowWarning(string.IsNullOrWhiteSpace(errMsg) ? "Gagal menyimpan journal." : errMsg);
    //            return;
    //        }

    //        ShowSuccess("Journal executing berhasil disimpan.");
    //        LoadListApproval();
    //    }
    //    catch (Exception ex)
    //    {
    //        ShowWarning(ex.Message);
    //    }
    //}

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            ExecutingJournalResult journal = BuildCurrentJournal();

            if (!journal.IsBalanced)
                throw new Exception("Journal tidak balance.");

            bool approved = ProcessApproval("APPROVE_PENGAJUAN", "Pengajuan berhasil di-approve.");

            if (!approved)
                return;

            DataTable detailTable = CreateJournalDataTable(journal.Lines);

            string errMsg;
            bool success = SaveExecutingJournal(
                detailTable,
                txtNomorPengajuan.Text.Trim(),
                "EX",
                "-",
                1m,
                txtKeterangan.Text.Trim(),
                DateTime.Now,
                SessKdpersh,
                SessBranchID,
                txtNomorPengajuan.Text.Trim(),
                SessLoginID,
                out errMsg
            );

            if (!success)
            {
                ShowWarning(string.IsNullOrWhiteSpace(errMsg) ? "Gagal menyimpan journal." : errMsg);
                return;
            }

            //SaveRealization(_currentCalculation, detailTable);

            ShowSuccess("Pengajuan, journal dan realisasi executing berhasil disimpan.");
            LoadListApproval();
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
        }
    }

    private void SaveRealization(ExecutingCalculationResult calculation, DataTable journal)
    {
        Guid pengajuanId;
        if (!Guid.TryParse(hfIdPengajuan.Value, out pengajuanId))
            throw new Exception("ID pengajuan tidak valid.");

        DateTime tanggalRealisasi;
        if (!DateTime.TryParse(txtTglRealisasi.Text, out tanggalRealisasi))
            throw new Exception("Tanggal realisasi tidak valid.");

        decimal plafon = ParseDecimal(txtTerRealisasi.Text);
        if (plafon <= 0)
            throw new Exception("Total realisasi harus lebih besar dari 0.");

        short tenor;
        if (!short.TryParse(txtRealisasiTenor.Text, out tenor) || tenor <= 0)
            throw new Exception("Tenor realisasi tidak valid.");

        decimal bunga = ParseDecimal(txtBungaAnuitas.Text);
        if (bunga < 0)
            throw new Exception("Bunga realisasi tidak valid.");

        decimal totalPotongan = GetCalculationValue(calculation.Values, "total_potongan");
        decimal pembayaranBersih = GetCalculationValue(calculation.Values, "pembayaran_bersih");

        var parameters = new List<Global.SqlHelper>
        {
            gb.CreateSPParameter("@PengajuanId",ParameterDirection.Input,SqlDbType.UniqueIdentifier,0,pengajuanId,typeof(Guid)),
            gb.CreateSPParameter("@KodeTransaksi",ParameterDirection.Input,SqlDbType.VarChar,10,"EX",typeof(string)),
            gb.CreateSPParameter("@NomorPengajuan",ParameterDirection.Input,SqlDbType.VarChar,50,txtNomorPengajuan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@NomorPersetujuan",ParameterDirection.Input,SqlDbType.VarChar,50,txtPersetujuan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@NomorJaminan",ParameterDirection.Input,SqlDbType.VarChar,100,txtNoJaminan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@TenorRealisasi",ParameterDirection.Input,SqlDbType.SmallInt,0,tenor,typeof(short)),
            gb.CreateSPParameter("@BungaRealisasi",ParameterDirection.Input,SqlDbType.Decimal,0,bunga,typeof(decimal)),
            gb.CreateSPParameter("@TanggalRealisasi",ParameterDirection.Input,SqlDbType.Date,0,tanggalRealisasi.Date,typeof(DateTime)),
            gb.CreateSPParameter("@KodeBank",ParameterDirection.Input,SqlDbType.VarChar,10,hfKodeBankFacility.Value.Trim(),typeof(string)),
            gb.CreateSPParameter("@Plafon",ParameterDirection.Input,SqlDbType.Decimal,0,plafon,typeof(decimal)),
            gb.CreateSPParameter("@TotalPotongan",ParameterDirection.Input,SqlDbType.Decimal,0,totalPotongan,typeof(decimal)),
            gb.CreateSPParameter("@PembayaranBersih",ParameterDirection.Input,SqlDbType.Decimal,0,pembayaranBersih,typeof(decimal)),
            gb.CreateSPParameter("@Keterangan",ParameterDirection.Input,SqlDbType.VarChar,-1,txtKeterangan.Text.Trim(),typeof(string)),
            gb.CreateSPParameter("@CreatedBy",ParameterDirection.Input,SqlDbType.VarChar,50,SessLoginID,typeof(string)),
            gb.CreateSPParameter("@ErrMsg",ParameterDirection.Output,SqlDbType.VarChar,8000,ParameterDirection.Output,typeof(string))
        };

        DataSet ds = gb.GetDataJustOutPut("EXECUTING_REALISASI_SAVE", parameters.ToArray(), "constrmf");
        string error = GetError(ds);
        if (!string.IsNullOrWhiteSpace(error))
            throw new Exception(error);
    }

    private bool SaveExecutingJournal(DataTable detailTable, string noBukti, string typeTrn, string kodeCrc, decimal kursStd, string note, DateTime tglTrn, string kdPersh, string kodeCabang, string nourut, string kodeUser, out string errMsg)
    {
        errMsg = string.Empty;

        try
        {
            var parameters = new List<Global.SqlHelper>
            {
                gb.CreateSPParameter("@NoBuktiKns", ParameterDirection.Input, SqlDbType.VarChar, 40, noBukti, typeof(string)),
                gb.CreateSPParameter("@TypeTrn", ParameterDirection.Input, SqlDbType.VarChar, 50, typeTrn, typeof(string)),
                gb.CreateSPParameter("@KodeCrc", ParameterDirection.Input, SqlDbType.VarChar, 50, kodeCrc, typeof(string)),
                gb.CreateSPParameter("@KursStd", ParameterDirection.Input, SqlDbType.Decimal, 18, kursStd, typeof(decimal)),
                gb.CreateSPParameter("@Note", ParameterDirection.Input, SqlDbType.VarChar, -1, note, typeof(string)),
                gb.CreateSPParameter("@tgltrn", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, tglTrn, typeof(DateTime)),
                gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, kdPersh, typeof(string)),
                gb.CreateSPParameter("@Kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, kodeCabang, typeof(string)),
                gb.CreateSPParameter("@Nourut", ParameterDirection.Input, SqlDbType.VarChar, 40, nourut, typeof(string)),
                gb.CreateSPParameter("@KodeUser", ParameterDirection.Input, SqlDbType.VarChar, 30, kodeUser, typeof(string)),
                gb.CreateSPParameter("@GL_Transaction_Detail", ParameterDirection.Input, SqlDbType.Structured, 0, detailTable, typeof(DataTable))
            };

            var output = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            parameters.Add(output);

            DataSet ds = gb.GetDataJustOutPut("GL_EXECUTING_INSERT_REALISASI", parameters.ToArray(), "constrmf");
            errMsg = GetError(ds);
            return string.IsNullOrWhiteSpace(errMsg);
        }
        catch (Exception ex)
        {
            errMsg = ex.Message;
            return false;
        }
    }

    protected void btnReject_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtKeterangan.Text))
        {
            ShowWarning("Keterangan reject wajib diisi.");
            return;
        }

        ProcessApproval("REJECT_PENGAJUAN", "Pengajuan berhasil di-reject.");
    }

    private bool ProcessApproval(string state, string success)
    {
        Guid id;
        if (!Guid.TryParse(hfIdPengajuan.Value, out id))
        {
            ShowWarning("ID pengajuan tidak valid.");
            return false;
        }
        try
        {
            DataSet ds = Execute(state, id, txtKeterangan.Text.Trim());
            string error = GetError(ds);
            if (!string.IsNullOrWhiteSpace(error))
            {
                ShowWarning(error);
                return false;
            }
            ShowSuccess(success);
            LoadListApproval();
            return true;
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
            return false;
        }
    }

    private string GetError(DataSet ds)
    {
        if (ds == null || ds.Tables.Count == 0) return "";
        DataTable dt = ds.Tables[ds.Tables.Count - 1];
        if (dt.Rows.Count == 0 || !dt.Columns.Contains("ErrMsg") || dt.Rows[0]["ErrMsg"] == DBNull.Value) return "";
        return Convert.ToString(dt.Rows[0]["ErrMsg"]);
    }

    private static DataTable CreateJournalDataTable(
        IEnumerable<ExecutingJournalLine> lines)
    {
        DataTable table = new DataTable();

        table.Columns.Add("nomor", typeof(int));
        table.Columns.Add("KodeGL", typeof(string));
        table.Columns.Add("NamaGL", typeof(string));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("costcenter", typeof(string));
        table.Columns.Add("jlhdebit", typeof(decimal));
        table.Columns.Add("jlhkredit", typeof(decimal));

        foreach (ExecutingJournalLine line in lines)
        {
            DataRow row = table.NewRow();

            row["nomor"] = line.Nomor;
            row["KodeGL"] = line.KodeGL ?? string.Empty;
            row["NamaGL"] = line.NamaGL ?? string.Empty;
            row["Description"] = line.Description ?? string.Empty;
            row["costcenter"] = line.CostCenter ?? string.Empty;
            row["jlhdebit"] = line.JlhDebit;
            row["jlhkredit"] = line.JlhKredit;

            table.Rows.Add(row);
        }

        return table;
    }

    private ExecutingJournalResult GenerateExecutingJournal(ExecutingConfiguration configuration, ExecutingCalculationResult calculation)
    {
        if (configuration == null)
            throw new Exception("Konfigurasi executing belum tersedia.");

        if (calculation == null)
            throw new Exception("Hasil perhitungan executing belum tersedia.");

        if (configuration.MappingTable == null || configuration.MappingTable.Rows.Count == 0)
            throw new Exception("Mapping journal belum tersedia.");

        ExecutingJournalResult journal = new ExecutingJournalResult();
        int nomor = 1;

        foreach (DataRow row in configuration.MappingTable.Rows)
        {
            string mappingType = GetColumnString(row, "MappingType");

            if (!string.Equals(mappingType, "JOURNAL", StringComparison.OrdinalIgnoreCase))
                continue;

            string fieldName = GetColumnString(row, "FieldName");

            if (string.IsNullOrWhiteSpace(fieldName))
                fieldName = GetColumnString(row, "field");

            string coa = GetColumnString(row, "COA");
            string typeJournal = GetColumnString(row, "TypeJournal");
            string keterangan = GetColumnString(row, "Keterangan");
            string costCenter = GetColumnString(row, "CostCenter");

            fieldName = NormalizeFieldName(fieldName);
            coa = (coa ?? string.Empty).Trim();
            typeJournal = (typeJournal ?? string.Empty).Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(fieldName))
                continue;

            if (string.IsNullOrWhiteSpace(coa))
                throw new Exception("COA tidak ada untuk field '" + fieldName + "'.");

            if (typeJournal != "D" && typeJournal != "C")
                throw new Exception("TypeJournal harus D atau C untuk field '" + fieldName + "'.");

            decimal nominal = GetCalculationValue(calculation.Values, fieldName);

            if (nominal < 0)
                throw new Exception("Nominal journal tidak boleh negatif untuk field '" + fieldName + "'.");

            journal.Lines.Add(new ExecutingJournalLine
            {
                Nomor = nomor++,
                FieldName = fieldName,
                KodeGL = coa,
                NamaGL = GetColumnString(row, "NamaGL") ?? coa,
                Description = keterangan,
                CostCenter = costCenter,
                JlhDebit = typeJournal == "D" ? nominal : 0m,
                JlhKredit = typeJournal == "C" ? nominal : 0m
            });
        }

        journal.TotalDebit = journal.Lines.Sum(x => x.JlhDebit);
        journal.TotalCredit = journal.Lines.Sum(x => x.JlhKredit);
        journal.IsBalanced = journal.Lines.Count > 0 && journal.TotalDebit == journal.TotalCredit;

        if (journal.Lines.Count == 0)
            throw new Exception("Tidak ada mapping dengan MappingType = 'JOURNAL'.");

        if (!journal.IsBalanced)
        {
            string detail = string.Join(
                Environment.NewLine,
                journal.Lines.Select(x =>
                    x.Nomor + " | " +
                    x.FieldName + " | " +
                    x.KodeGL + " | " +
                    x.Description + " | D=" +
                    x.JlhDebit.ToString("N2", new CultureInfo("id-ID")) + " | C=" +
                    x.JlhKredit.ToString("N2", new CultureInfo("id-ID"))));

            throw new Exception(
                "Journal tidak balance. Debit: " +
                journal.TotalDebit.ToString("N0", new CultureInfo("id-ID")) +
                ", Kredit: " +
                journal.TotalCredit.ToString("N0", new CultureInfo("id-ID")) +
                Environment.NewLine +
                "DETAIL:" +
                Environment.NewLine +
                detail);
        }

        return journal;
    }

    private DataTable CreateJournalPreviewTable(
        ExecutingJournalResult journal)
    {
        DataTable table = new DataTable();

        table.Columns.Add("FieldName", typeof(string));
        table.Columns.Add("COA", typeof(string));
        table.Columns.Add("TypeJournal", typeof(string));
        table.Columns.Add("Debit", typeof(decimal));
        table.Columns.Add("Credit", typeof(decimal));
        table.Columns.Add("Keterangan", typeof(string));
        table.Columns.Add("CostCenter", typeof(string));

        foreach (ExecutingJournalLine line in journal.Lines)
        {
            DataRow row = table.NewRow();

            row["FieldName"] = line.FieldName ?? string.Empty;
            row["COA"] = line.KodeGL ?? string.Empty;
            row["TypeJournal"] = line.JlhDebit > 0m ? "D" : "C";
            row["Debit"] = line.JlhDebit;
            row["Credit"] = line.JlhKredit;
            row["Keterangan"] = line.Description ?? string.Empty;
            row["CostCenter"] = line.CostCenter ?? string.Empty;

            table.Rows.Add(row);
        }

        return table;
    }

    //private ExecutingJournalResult BuildCurrentJournal()
    //{
    //    decimal plafond = ParseDecimal(txtTerRealisasi.Text);

    //    if (plafond <= 0) 
    //        throw new Exception("Plafon realisasi harus lebih besar dari 0.");

    //    if (string.IsNullOrWhiteSpace(hfKodeBankFacility.Value))
    //        throw new Exception("Kode bank facility belum tersedia.");

    //    DataSet ds = GetExecutingConfiguration();

    //    ExecutingConfiguration configuration = ReadExecutingConfiguration(ds);

    //    ExecutingCalculationResult calculation = CalculateExecuting(configuration, plafond);

    //    SetCalculationResult(calculation);

    //    return GenerateExecutingJournal(configuration, calculation);
    //}
    private ExecutingJournalResult BuildCurrentJournal()
    {
        decimal plafond = ParseDecimal(txtTerRealisasi.Text);

        if (plafond <= 0)
            throw new Exception("Plafon realisasi harus lebih besar dari 0.");

        if (string.IsNullOrWhiteSpace(hfKodeBankFacility.Value))
            throw new Exception("Kode bank facility belum tersedia.");

        DataSet ds = GetExecutingConfiguration();
        ExecutingConfiguration configuration = ReadExecutingConfiguration(ds);
        _currentCalculation = CalculateExecuting(configuration, plafond);
        SetCalculationResult(_currentCalculation);

        return GenerateExecutingJournal(configuration, _currentCalculation);
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        LoadListApproval();
    }

    private void ShowWarning(string message)
    {
        ClientScript.RegisterStartupScript(GetType(), "WarningAlert", "WarningAlert(" + ToJs(message) + ");", true);
    }

    private void ShowSuccess(string message)
    {
        ClientScript.RegisterStartupScript(GetType(), "SuccessAlert", "SweetAlert(" + ToJs(message) + ");", true);
    }

    private string ToJs(string value)
    {
        return "'" + (value ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", "").Replace("\n", "\\n") + "'";
    }
}