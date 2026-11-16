using DefaultClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI;

public partial class AR_Executing_KartuAngsuran : Page
{
    private readonly Global gb = new Global();

    private string SessLoginID { get { return Session["SessLoginID"].ToString(); } }
    private string SessBranchID { get { return Session["SessBranchID"].ToString(); } }
    private string SessKoperasiID { get { return Session["SessKoperasiID"].ToString(); } }
    private string SessKdpersh { get { return Session["SessKdpersh"].ToString(); } }

    //private const string KodeBank = "A005";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) LoadPengajuan();
    }
    private void LoadPengajuan()
    {
        Guid idPengajuan;
        string queryId = Request.QueryString["id_pengajuan"];
        if (!Guid.TryParse(queryId, out idPengajuan))
        {
            Warn("ID pengajuan tidak valid.");
            DisableForm();
            return;
        }
        hfIdPengajuan.Value = idPengajuan.ToString();
        DataSet ds = Execute("DETAIL_KARTU_ANGSURAN", idPengajuan, null);
        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        {
            Warn("Data pengajuan tidak ditemukan.");
            DisableForm();
            return;
        }
        DataRow r = ds.Tables[0].Rows[0];
        txtNomorPengajuan.Text = GetValue(r, "nomor_pengajuan");
        hfKodeBank.Value = GetValue(r, "bank_facility");
        txtKoperasi.Text = GetValue(r, "koperasi");
        txtTotalNOA.Text = GetValue(r, "jumlah_noa");
        txtPlafon.Text = GetValue(r, "total_plafond");
        txtTenor.Text = GetValue(r, "tenor_bulan");
        txtTanggalPencairan.Text = DateTime.Today.ToString("yyyy-MM-dd");
        txtTanggalPertama.Text = DateTime.Today.AddMonths(1).ToString("yyyy-MM-dd");
        bool existing = ds.Tables.Count > 2 && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0;
        if (existing)
        {
            LoadExistingKartu(ds.Tables[1].Rows[0]);
            LoadExistingSchedule(ds.Tables[2]);
            hfExisting.Value = "1";
            btnGenerate.Visible = false;
            btnSimpan.Visible = false;
            SetReadOnly(true);
        }
        else
        {
            hfExisting.Value = "0";
            btnGenerate.Visible = true;
            btnSimpan.Visible = true;
        }
    }
    private void SetReadOnly(bool value)
    {
        txtTenor.ReadOnly = value;
        txtBunga.ReadOnly = value;
        txtTanggalPencairan.ReadOnly = value;
        txtTanggalPertama.ReadOnly = value;
        txtGrace.ReadOnly = value;
        ddlMetode.Enabled = !value;
    }
    private void LoadExistingKartu(DataRow r)
    {
        if (r == null) return;
        txtPlafon.Text = GetValue(r, "plafon");
        txtTenor.Text = GetValue(r, "tenor_bulan");
        txtBunga.Text = GetValue(r, "bunga_tahunan");
        txtTanggalPencairan.Text = GetDateValue(r, "tanggal_pencairan");
        txtTanggalPertama.Text = GetDateValue(r, "tanggal_angsuran_pertama");
        txtGrace.Text = GetValue(r, "grace_period_pokok");
        string metode = GetValue(r, "metode_bunga");

        if (!String.IsNullOrWhiteSpace(metode) && ddlMetode.Items.FindByValue(metode) != null) 
            ddlMetode.SelectedValue = metode;

        RegisterExistingSummary(GetValue(r, "total_pokok"), GetValue(r, "total_bunga"), GetValue(r, "total_angsuran"));
    }
    private void LoadExistingSchedule(DataTable table)
    {
        if (table == null || table.Rows.Count == 0)
        {
            hfSchedule.Value = "";
            return;
        }

        var rows = new List<Dictionary<string, object>>();

        foreach (DataRow r in table.Rows)
        {
            var x = new Dictionary<string, object>();

            x["no"] = GetIntValue(r, "nomor_angsuran");
            x["date"] = GetDateValue(r, "tanggal_jatuh_tempo");
            x["opening"] = GetDecimalValue(r, "saldo_awal");
            x["principal"] = GetDecimalValue(r, "pokok");
            x["interest"] = GetDecimalValue(r, "bunga");
            x["payment"] = GetDecimalValue(r, "payment");
            x["ending"] = GetDecimalValue(r, "ending");

            rows.Add(x);
        }

        hfSchedule.Value = new JavaScriptSerializer().Serialize(rows);
        RegisterStartupScript("loadExistingSchedule();");
    }
    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        if (hfExisting.Value == "1")
        {
            Warn("Kartu angsuran sudah pernah dibuat.");
            return;
        }
        decimal plafon, bunga;
        int tenor, grace;
        DateTime firstDate;
        if (!TryDecimal(txtPlafon.Text, out plafon) || plafon <= 0)
        {
            Warn("Plafon tidak valid.");
            return;
        }
        if (!Int32.TryParse(txtTenor.Text, out tenor) || tenor <= 0)
        {
            Warn("Tenor tidak valid.");
            return;
        }
        if (!TryDecimal(txtBunga.Text, out bunga) || bunga < 0)
        {
            Warn("Bunga tahunan tidak valid.");
            return;
        }
        if (!Int32.TryParse(txtGrace.Text, out grace) || grace < 0 || grace >= tenor)
        {
            Warn("Grace period harus lebih kecil dari tenor.");
            return;
        }
        if (!DateTime.TryParse(txtTanggalPertama.Text, out firstDate))
        {
            Warn("Tanggal angsuran pertama tidak valid.");
            return;
        }
        Dictionary<string, string> formulas = LoadFormulas();
        if (formulas.Count == 0)
        {
            Warn("Formula KARTU_ANGSURAN belum dikonfigurasi.");
            return;
        }

        //int periods = tenor - grace;
        //decimal rate = bunga / 1200m;
        //decimal annuityFactor = rate == 0 ? 0 : (rate * (decimal)Math.Pow((double)(1m + rate), periods)) / (1m - (decimal)Math.Pow((double)(1m + rate), -periods));
        //decimal balance = plafon, totalPrincipal = 0, totalInterest = 0, totalPayment = 0;

        int periods = tenor - grace;
        decimal rate = bunga / 1200m;
        decimal annuityFactor = rate == 0 ? 1m / periods : rate / (1m - (decimal)Math.Pow((double)(1m + rate), -periods));
        decimal balance = plafon, totalPrincipal = 0, totalInterest = 0, totalPayment = 0;

        var rows = new List<Dictionary<string, object>>();
        try
        {
            for (int n = 1; n <= tenor; n++)
            {
                var v = new Dictionary<string,
                  decimal>(StringComparer.OrdinalIgnoreCase);
                v["PLAFON"] = plafon;
                v["BUNGA_TAHUNAN"] = bunga;
                v["TENOR"] = tenor;
                v["GRACE"] = grace;
                v["PERIODE_POKOK"] = periods;
                v["SALDO_AWAL"] = balance;
                v["RATE_BULANAN"] = rate;
                v["FAKTOR_ANUITAS"] = annuityFactor;
                decimal interest = EvaluateFormula("BUNGA_PERIODE", formulas, v), principal = 0, payment = interest;
                if (n > grace)
                {
                    if (String.Equals(ddlMetode.SelectedValue, "ANUITAS", StringComparison.OrdinalIgnoreCase))
                    {
                        decimal pmt = EvaluateFormula("ANGSURAN_ANUITAS", formulas, v);
                        principal = pmt - interest;
                    }
                    else principal = EvaluateFormula("POKOK_PER_BULAN", formulas, v);
                    if (n == tenor) principal = balance;
                    if (principal < 0) principal = 0;
                    if (principal > balance) principal = balance;
                    v["POKOK_ANGSURAN"] = principal;
                    v["BUNGA_PERIODE"] = interest;
                    payment = EvaluateFormula("TOTAL_ANGSURAN", formulas, v);
                }
                var endingValues = new Dictionary<string, decimal>(v);
                endingValues["POKOK_ANGSURAN"] = principal;
                decimal ending = EvaluateFormula("SALDO_AKHIR", formulas, endingValues);

                if (ending < 0) 
                    ending = 0; 

                rows.Add(new Dictionary<string, object> 
                {
                  { "no", n },
                  { "date", firstDate.AddMonths(n - 1).ToString("yyyy-MM-dd") },
                  { "opening", balance },
                  { "principal", principal },
                  { "interest", interest },
                  { "payment", payment },
                  { "ending", ending }
                });

                totalPrincipal += principal;
                totalInterest += interest;
                totalPayment += payment;
                balance = ending;
            }
        }
        catch (Exception ex)
        {
            Warn(ex.Message);
            return;
        }

        hfSchedule.Value = new JavaScriptSerializer().Serialize(rows);

        RegisterScheduleSummary(totalPrincipal, totalInterest, totalPayment);
        RegisterStartupScript("loadExistingSchedule();");

        btnSimpan.Visible = true;
    }
    //private Dictionary<string, string> LoadFormulas()
    //{
    //    //DataSet ds = ExecuteFormula("KARTU_ANGSURAN", KodeBank);
    //    DataSet ds = ExecuteFormula("KARTU_ANGSURAN", hfKodeBank.Value.Trim());
    //    var result = new Dictionary<string,
    //      string>(StringComparer.OrdinalIgnoreCase);
    //    if (ds == null || ds.Tables.Count == 0) return result;
    //    DataTable t = ds.Tables.Count > 1 ? ds.Tables[1] : ds.Tables[0];
    //    foreach (DataRow r in t.Rows)
    //    {
    //        string code = GetValue(r, "KodeFormula"), formula = GetValue(r, "Formula");
    //        if (!String.IsNullOrWhiteSpace(code) && !String.IsNullOrWhiteSpace(formula)) result[code] = formula;
    //    }
    //    return result;
    //}
    private Dictionary<string, string> LoadFormulas()
    {
        DataSet ds = ExecuteFormula("KARTU_ANGSURAN", hfKodeBank.Value.Trim());
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (ds == null || ds.Tables.Count == 0) return result;
        DataTable t = ds.Tables[0];

        foreach (DataRow r in t.Rows)
        {
            string code = GetValue(r, "KodeFormula"), formula = GetValue(r, "Formula");
            if (!String.IsNullOrWhiteSpace(code) && !String.IsNullOrWhiteSpace(formula))
                result[code] = formula;
        }

        return result;
    }

    private decimal EvaluateFormula(string code, Dictionary<string, string> formulas, Dictionary<string, decimal> values)
    {
        string formula;
        if (!formulas.TryGetValue(code, out formula)) throw new InvalidOperationException("Formula '" + code + "' tidak ditemukan.");
        return EvaluateExpression(formula, values);
    }
    //private decimal EvaluateExpression(string formula, Dictionary<string, decimal> values)
    //{
    //    string expression = formula;
    //    MatchCollection matches = Regex.Matches(formula, @"\[(.*?)\]");
    //    foreach (Match m in matches)
    //    {
    //        string key = m.Groups[1].Value;
    //        decimal value;
    //        if (!values.TryGetValue(key, out value)) throw new InvalidOperationException("Variable '" + key + "' tidak tersedia.");
    //        expression = Regex.Replace(expression, @"\[" + Regex.Escape(key) + @"\]", value.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase);
    //    }
    //    object x = new DataTable().Compute(expression, "");
    //    return Convert.ToDecimal(x, CultureInfo.InvariantCulture);
    //}
    private decimal EvaluateExpression(string formula, Dictionary<string, decimal> values)
    {
        string expression = formula;

        MatchCollection matches = Regex.Matches(formula, @"\[(.*?)\]");
        foreach (Match m in matches)
        {
            string key = m.Groups[1].Value;
            decimal value;

            if (!values.TryGetValue(key, out value))
                throw new InvalidOperationException("Variable '" + key + "' tidak tersedia.");

            expression = Regex.Replace(
                expression,
                @"\[" + Regex.Escape(key) + @"\]",
                value.ToString(CultureInfo.InvariantCulture),
                RegexOptions.IgnoreCase);
        }

        Match ceiling = Regex.Match(
            expression,
            @"^CEILING\s*\((.*),\s*(\d+(?:\.\d+)?)\)$",
            RegexOptions.IgnoreCase);

        if (ceiling.Success)
        {
            decimal value = Convert.ToDecimal(
                new DataTable().Compute(ceiling.Groups[1].Value, ""),
                CultureInfo.InvariantCulture);

            decimal multiple = decimal.Parse(
                ceiling.Groups[2].Value,
                CultureInfo.InvariantCulture);

            if (multiple <= 0)
                throw new InvalidOperationException("Nilai pembulatan CEILING harus lebih besar dari 0.");

            return Math.Ceiling(value / multiple) * multiple;
        }

        object x = new DataTable().Compute(expression, "");

        return Convert.ToDecimal(x, CultureInfo.InvariantCulture);
    }
    private DataSet ExecuteFormula(string kodeForm, string kodeBank)
    {
        var p = new List<Global.SqlHelper>();
        p.Add(gb.CreateSPParameter("@KodeForm", ParameterDirection.Input, SqlDbType.VarChar, 50, kodeForm, typeof(string)));
        p.Add(gb.CreateSPParameter("@KodeBank", ParameterDirection.Input, SqlDbType.VarChar, 10, kodeBank, typeof(string)));
        return gb.GetDataJustOutPut("EXECUTING_FORMULA_GET", p.ToArray(), "constrmf");
    }
    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        if (hfExisting.Value == "1")
        {
            Warn("Kartu angsuran untuk pengajuan ini sudah pernah dibuat.");
            return;
        }
        Guid id;
        if (!Guid.TryParse(hfIdPengajuan.Value, out id))
        {
            Warn("ID pengajuan tidak valid.");
            return;
        }
        if (String.IsNullOrWhiteSpace(hfSchedule.Value))
        {
            Warn("Generate kartu angsuran terlebih dahulu.");
            return;
        }
        DataSet ds = Execute("SAVE_KARTU_ANGSURAN", id, hfSchedule.Value);
        string error = GetErrorMessage(ds);
        if (!String.IsNullOrWhiteSpace(error))
        {
            Warn(error);
            return;
        }
        Success("Kartu angsuran berhasil disimpan.");
        btnGenerate.Visible = false;
        btnSimpan.Visible = false;
        hfExisting.Value = "1";
    }
    private DataSet Execute(string state, Guid idPengajuan, string scheduleJson)
    {
        var p = new List<Global.SqlHelper>();
        p.Add(gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, state, typeof(string)));
        p.Add(gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)));
        p.Add(gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)));
        p.Add(gb.CreateSPParameter("@ID_PENGAJUAN", ParameterDirection.Input, SqlDbType.UniqueIdentifier, 0, idPengajuan, typeof(Guid)));
        p.Add(gb.CreateSPParameter("@SCHEDULE_JSON", ParameterDirection.Input, SqlDbType.VarChar, -1, scheduleJson ?? "", typeof(string)));
        p.Add(gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string)));
        return gb.GetDataJustOutPut("EXECUTING_KARTU_ANGSURAN_PEMBIAYAAN", p.ToArray(), "constrmf");
    }
    private void RegisterScheduleSummary(decimal p, decimal i, decimal t)
    {
        RegisterStartupScript("document.getElementById('sumPokok').innerText='" + Money(p) + "';document.getElementById('sumBunga').innerText='" + Money(i) + "';document.getElementById('sumAngsuran').innerText='" + Money(t) + "';");
    }
    private void RegisterExistingSummary(string p, string i, string t)
    {
        RegisterScheduleSummary(ParseDecimal(p), ParseDecimal(i), ParseDecimal(t));
    }
    private string Money(decimal value)
    {
        return "Rp" + value.ToString("N0", new CultureInfo("id-ID"));
    }
    //private bool TryDecimal(string s, out decimal v)
    //{
    //    s = (s ?? "").Trim();
    //    if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return true;
    //    return decimal.TryParse(s, NumberStyles.Any, new CultureInfo("id-ID"), out v);
    //}
    private bool TryDecimal(string s, out decimal v)
    {
        s = (s ?? "").Trim();
        v = 0;

        if (String.IsNullOrWhiteSpace(s)) return false;

        CultureInfo id = new CultureInfo("id-ID");

        if (s.Contains(","))
            return decimal.TryParse(s, NumberStyles.Number, id, out v);

        if (s.Contains("."))
        {
            int lastDot = s.LastIndexOf('.');
            int digitsAfter = s.Length - lastDot - 1;

            if (digitsAfter == 2)
                return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v);

            return decimal.TryParse(s, NumberStyles.Number, id, out v);
        }

        return decimal.TryParse(s, NumberStyles.Number, id, out v);
    }
    private decimal ParseDecimal(string s)
    {
        decimal v;
        return TryDecimal(s, out v) ? v : 0;
    }
    private int GetIntValue(DataRow r, string c)
    {
        int v;
        if (r == null || r.Table == null || !r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return 0;
        return Int32.TryParse(Convert.ToString(r[c]), out v) ? v : 0;
    }
    private decimal GetDecimalValue(DataRow r, string c)
    {
        decimal v;
        if (r == null || r.Table == null || !r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return 0;
        return TryDecimal(Convert.ToString(r[c]), out v) ? v : 0;
    }
    private string GetDateValue(DataRow r, string c)
    {
        if (r == null || r.Table == null || !r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return "";
        DateTime d;
        return DateTime.TryParse(Convert.ToString(r[c]), out d) ? d.ToString("yyyy-MM-dd") : "";
    }
    private string GetValue(DataRow r, string c)
    {
        if (r == null || r.Table == null || !r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return "";
        return Convert.ToString(r[c]);
    }
    private string GetErrorMessage(DataSet ds)
    {
        if (ds == null || ds.Tables.Count == 0) return "";
        DataTable t = ds.Tables[ds.Tables.Count - 1];
        if (t == null || t.Rows.Count == 0 || !t.Columns.Contains("ErrMsg") || t.Rows[0]["ErrMsg"] == DBNull.Value) return "";
        return Convert.ToString(t.Rows[0]["ErrMsg"]);
    }
    private void RegisterStartupScript(string script)
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), script, true);
    }
    private void Warn(string m)
    {
        RegisterAlert("WarningAlert", m);
    }
    private void Success(string m)
    {
        RegisterAlert("SweetAlert", m);
    }
    private void RegisterAlert(string f, string m)
    {
        string safe = new JavaScriptSerializer().Serialize(m ?? "");
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), f + "(" + safe + ");", true);
    }
    private void DisableForm()
    {
        if (btnSimpan != null) btnSimpan.Enabled = false;
    }
}