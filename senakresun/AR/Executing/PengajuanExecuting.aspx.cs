using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;

public partial class AR_Executing_PengajuanExecuting : System.Web.UI.Page
{
    private string SessLoginID
    {
        get { return Session["SessLoginID"].ToString(); }
        set { ViewState["SessLoginID"] = value; }
    }

    private string SessKoperasiID
    {
        get { return Session["SessKoperasiID"].ToString(); }
        set { ViewState["SessKoperasiID"] = value; }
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

    // =========================================================
    // DETAIL MODEL
    // =========================================================
    private class ExecutingDetail
    {
        public string NOA { get; set; }
        public decimal Plafond { get; set; }
        public decimal SisaOS { get; set; }
    }

    // =========================================================
    // PAGE LOAD
    // =========================================================

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {

            //LoadBank(); 
            //LoadPembiayaanSendiri(); 
            //CalculateSummary();

            ShowListPengajuan();

        }

    }

    private void ShowListPengajuan()
    {
        pnlListPengajuan.Visible = true;
        pnlPengajuan.Visible = false;

        LoadListPengajuan();
    }

    private void ShowFormPengajuan()
    {
        pnlListPengajuan.Visible = false;
        pnlPengajuan.Visible = true;
    }

    private DefaultClass.Global.SqlHelper[] GetListPengajuanParameter()
    {
        var varx = new List<DefaultClass.Global.SqlHelper>
    {
        gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LIST_PENGAJUAN", typeof(string)), 
        gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)), 
        gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)), 
        gb.CreateSPParameter("@SESSIONKOPERASIID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string)), 
        gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))
    };

        return varx.ToArray();
    }

    private void LoadListPengajuan()
    {
        try
        {
            ge.ListDataset = gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", GetListPengajuanParameter(), "constrmf");

            if (ge.ListDataset == null || ge.ListDataset.Tables.Count == 0)
            {
                GRListPengajuan.DataSource = null;
                GRListPengajuan.DataBind();
                return;
            }

            DataTable dt = ge.ListDataset.Tables[0];

            GRListPengajuan.DataSource = dt;
            GRListPengajuan.DataBind();
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
        }
    }

    protected void btnCreatePengajuan_Click(object sender, EventArgs e)
    {
        ShowFormPengajuan();

        LoadBank();

        ClearFormPengajuan();

        LoadPembiayaanSendiri();

        CalculateSummary();

        SetCreateMode();
    }

    private void ClearFormPengajuan()
    {
        ddlBank.SelectedIndex = 0;

        txtKepada.Text = "";
        txtJabatan1.Text = "";

        txtPejabatKoperasi.Text = "";
        txtJabatanPejabatKoperasi.Text = "";

        txtPerihal.Text = "";
        txtNoFasilitas.Text = "";

        txtTujuanPembiayaan.Text = "";
        txtTenor.Text = "";
        txtBunga.Text = "";

        txtSkema.Text = "";
        txtJaminan.Text = "";

        lblTotalNOA.Text = "0";
        lblTotalPlafon.Text = "Rp0";
        lblTotalOutstanding.Text = "Rp0";
    }

    private Guid? GetIdKartuAngsuran(Guid idPengajuan)
    {
        var parameters = new List<Global.SqlHelper>();

        parameters.Add(
            gb.CreateSPParameter(
                "@State",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                "GET_KARTU_ANGSURAN_BY_PENGAJUAN",
                typeof(string)
            )
        );

        parameters.Add(
            gb.CreateSPParameter(
                "@IdPengajuan",
                ParameterDirection.Input,
                SqlDbType.UniqueIdentifier,
                0,
                idPengajuan,
                typeof(Guid)
            )
        );

        DataSet ds = gb.GetDataJustOutPut(
            "EXECUTING_PEMBAYARAN_ANGSURAN",
            parameters.ToArray(),
            "constrmf"
        );

        if (ds == null ||
            ds.Tables.Count == 0 ||
            ds.Tables[0] == null ||
            ds.Tables[0].Rows.Count == 0)
        {
            return null;
        }

        DataTable table = ds.Tables[0];

        if (!table.Columns.Contains("id_kartu_angsuran") ||
            table.Rows[0]["id_kartu_angsuran"] == DBNull.Value)
        {
            return null;
        }

        Guid idKartuAngsuran;

        if (!Guid.TryParse(
            Convert.ToString(table.Rows[0]["id_kartu_angsuran"]),
            out idKartuAngsuran))
        {
            return null;
        }

        return idKartuAngsuran;
    }

    protected void GRListPengajuan_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Guid idPengajuan;

        if (e.CommandName == "DETAIL")
        {
            if (!Guid.TryParse(Convert.ToString(e.CommandArgument), out idPengajuan))
            {
                ShowWarning("ID pengajuan tidak valid.");
                return;
            }

            LoadDetailPengajuan(idPengajuan);
            return;
        }

        if (e.CommandName == "GENERATE_KARTU")
        {
            if (!Guid.TryParse(Convert.ToString(e.CommandArgument), out idPengajuan))
            {
                ShowWarning("ID pengajuan tidak valid.");
                return;
            }

            Response.Redirect("KartuAngsuran.aspx?id_pengajuan=" + idPengajuan.ToString(), false);

            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (e.CommandName == "PEMBAYARAN")
        {
            if (!Guid.TryParse(Convert.ToString(e.CommandArgument), out idPengajuan))
            {
                ShowWarning("ID pengajuan tidak valid.");
                return;
            }

            Guid? idKartuAngsuran = GetIdKartuAngsuran(idPengajuan);

            if (!idKartuAngsuran.HasValue)
            {
                ShowWarning("Kartu angsuran belum ditemukan untuk pengajuan ini.");

                return;
            }

            string url =
                "PembayaranAngsuran.aspx" +
                "?id_pengajuan=" +
                idPengajuan.ToString() +
                "&id_kartu_angsuran=" +
                idKartuAngsuran.Value.ToString();

            Response.Redirect(url, false);

            Context.ApplicationInstance.CompleteRequest();
            return;
        }
    }

    private DefaultClass.Global.SqlHelper[] GetDetailPengajuanParameter(Guid id)
    {
        var varx = new List<DefaultClass.Global.SqlHelper>{
        
            gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "DETAIL_PENGAJUAN", typeof(string)),
            gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)),
            gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
            gb.CreateSPParameter("@SESSIONKOPERASIID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string)),
            gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.UniqueIdentifier, 0, id, typeof(Guid)),
            gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))  

        };

        return varx.ToArray();
    }

    private void LoadDetailPengajuan(Guid id)
    {
        ShowFormPengajuan();

        LoadBank();

        SetDetailMode();

        LoadDetailHeader(id);
        LoadDetailNOA(id);
    }

    private void LoadDetailHeader(Guid id)
    {
        try
        {
            ge.ListDataset = gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", GetDetailPengajuanParameter(id), "constrmf");

            if (ge.ListDataset == null || ge.ListDataset.Tables.Count == 0)
            {
                ShowWarning("Data pengajuan tidak ditemukan.");
                return;
            }

            DataTable dtHeader = ge.ListDataset.Tables[0];

            if (dtHeader == null || dtHeader.Rows.Count == 0)
            {
                ShowWarning("Data pengajuan tidak ditemukan.");
                return;
            }

            DataRow row = dtHeader.Rows[0];


            /* =====================================================
               HEADER
               ===================================================== */

            txtKepada.Text = row["pejabat_bank_facility"] == DBNull.Value ? "" : Convert.ToString(row["pejabat_bank_facility"]); 
            txtJabatan1.Text = row["jabatan_pejabat_bank_facility"] == DBNull.Value ? "" : Convert.ToString(row["jabatan_pejabat_bank_facility"]);
            txtPejabatKoperasi.Text = row["pejabat_koperasi"] == DBNull.Value ? "" : Convert.ToString(row["pejabat_koperasi"]);
            txtJabatanPejabatKoperasi.Text = row["jabatan_pejabat_koperasi"] == DBNull.Value ? "" : Convert.ToString(row["jabatan_pejabat_koperasi"]);
            txtPerihal.Text = row["perihal"] == DBNull.Value ? "" : Convert.ToString(row["perihal"]);
            txtNoFasilitas.Text = row["no_fasilitas"] == DBNull.Value ? "" : Convert.ToString(row["no_fasilitas"]);
            txtTujuanPembiayaan.Text = row["tujuan_pembiayaan"] == DBNull.Value ? "" : Convert.ToString(row["tujuan_pembiayaan"]);
            txtTenor.Text = row["tenor_bulan"] == DBNull.Value ? "" : Convert.ToString(row["tenor_bulan"]);
            txtBunga.Text = row["bunga"] == DBNull.Value ? "" : Convert.ToString(row["bunga"]);
            txtSkema.Text = row["skema"] == DBNull.Value ? "" : Convert.ToString(row["skema"]);
            txtJaminan.Text = row["jaminan"] == DBNull.Value ? "" : Convert.ToString(row["jaminan"]);

            /* =====================================================
               BANK
               ===================================================== */

            string bank = row["bank_facility"] == DBNull.Value ? "" : Convert.ToString(row["bank_facility"]);

            if (!String.IsNullOrWhiteSpace(bank))
            {
                ListItem item = ddlBank.Items.FindByValue(bank);

                if (item != null)
                {
                    ddlBank.SelectedValue = bank;
                }
            }
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
        }
    }

    private void LoadDetailNOA(Guid id)
    {
        try
        {
            if (ge.ListDataset == null || ge.ListDataset.Tables.Count < 2)
            {
                GRData.DataSource = null;
                GRData.DataBind();

                CalculateSummary();

                return;
            }

            DataTable dtSource = ge.ListDataset.Tables[1];

            DataTable dt = new DataTable();

            dt.Columns.Add("NOA", typeof(string));
            dt.Columns.Add("Cabang", typeof(string));
            dt.Columns.Add("NamaNasabah", typeof(string));
            dt.Columns.Add("NoSK", typeof(string));
            dt.Columns.Add("TglLahir", typeof(DateTime));
            dt.Columns.Add("NominalGaji", typeof(decimal));
            dt.Columns.Add("Plafond", typeof(decimal));
            dt.Columns.Add("SisaOS", typeof(decimal));
            dt.Columns.Add("SisaJK", typeof(int));
            dt.Columns.Add("Keterangan", typeof(string));


            foreach (DataRow row in dtSource.Rows)
            {
                DataRow newRow = dt.NewRow();

                newRow["NOA"] = row["no_rekening"] == DBNull.Value ? "" : Convert.ToString(row["no_rekening"]); 
                newRow["Cabang"] = ""; 
                newRow["NamaNasabah"] = row["nama_nasabah"] == DBNull.Value ? "" : Convert.ToString(row["nama_nasabah"]); 
                newRow["NoSK"] = row["no_sk"] == DBNull.Value ? "" : Convert.ToString(row["no_sk"]); 
                newRow["TglLahir"] = row["tgl_lahir"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDateTime(row["tgl_lahir"]); 
                newRow["NominalGaji"] = row["nominal_gaji"] == DBNull.Value ? 0m : Convert.ToDecimal(row["nominal_gaji"]);
                newRow["Plafond"] = row["plafond"] == DBNull.Value ? 0m : Convert.ToDecimal(row["plafond"]); 
                newRow["SisaOS"] = row["sisa_outstanding"] == DBNull.Value ? 0m : Convert.ToDecimal(row["sisa_outstanding"]);
                newRow["SisaJK"] = row["sisa_jangka"] == DBNull.Value ? 0 : Convert.ToInt32(row["sisa_jangka"]);
                newRow["Keterangan"] = row["keterangan_jaminan"] == DBNull.Value ? "" : Convert.ToString(row["keterangan_jaminan"]);
                dt.Rows.Add(newRow);
            }
             
            GRData.DataKeyNames = new string[] { "NOA", "Plafond", "SisaOS" };
             
            GRData.DataSource = dt;
            GRData.DataBind();
             
            CalculateSummary();
        }
        catch (Exception ex)
        {
            ShowWarning(ex.Message);
        }
    }

    private void SetDetailMode()
    {
        ddlBank.Enabled = false;

        txtKepada.Enabled = false;
        txtJabatan1.Enabled = false;

        txtPejabatKoperasi.Enabled = false;
        txtJabatanPejabatKoperasi.Enabled = false;

        txtPerihal.Enabled = false;
        txtNoFasilitas.Enabled = false;

        txtTujuanPembiayaan.Enabled = false;
        txtTenor.Enabled = false;
        txtBunga.Enabled = false;
        txtSkema.Enabled = false;
        txtJaminan.Enabled = false;

        btnAjukan.Visible = false;
        btnKembaliList.Visible = true;
    }

    private void SetCreateMode()
    {
        ddlBank.Enabled = true;

        txtKepada.Enabled = true;
        txtJabatan1.Enabled = true;

        txtPejabatKoperasi.Enabled = true;
        txtJabatanPejabatKoperasi.Enabled = true;

        txtPerihal.Enabled = true;
        txtNoFasilitas.Enabled = true;

        txtTujuanPembiayaan.Enabled = true;
        txtTenor.Enabled = true;
        txtBunga.Enabled = true;
        txtSkema.Enabled = true;
        txtJaminan.Enabled = true;

        btnAjukan.Visible = true;
        btnKembaliList.Visible = true;
    }

    // =========================================================
    // MASTER
    // =========================================================

    private void LoadBank()
    {
        ge.ListDataset = gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", GetBankParameter(), "constrmf");

        if (ge.ListDataset == null || ge.ListDataset.Tables.Count == 0)
        {
            ddlBank.Items.Clear();

            ddlBank.Items.Add(new ListItem("-- Pilih Bank --", ""));

            return;
        }

        gb.FillDDL(ge.ListDataset.Tables[0], ddlBank, "-- Pilih Bank --", "");
    }

    private DefaultClass.Global.SqlHelper[] GetBankParameter(){
        var varx = new List<DefaultClass.Global.SqlHelper>
        {
            gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "LIST_BANK", typeof(string)), 
            gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)), 
            gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)), 
            gb.CreateSPParameter("@SESSIONKOPERASIID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string)),
            gb.CreateSPParameter("@START_DATE", ParameterDirection.Input, SqlDbType.Date, 0, DateTime.Now.Date, typeof(DateTime)),
            gb.CreateSPParameter("@END_DATE", ParameterDirection.Input, SqlDbType.Date, 0, DateTime.Now.Date, typeof(DateTime)),
            gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string)),
        };

        return varx.ToArray();
    }


    // =========================================================
    // PEMBIAYAAN SENDIRI
    // =========================================================

    private void LoadPembiayaanSendiri()
    {

        DataTable dt = GetPembiayaanData();

        /*
         * IMPORTANT
         *
         * DataKey digunakan sebagai sumber data
         * untuk perhitungan dan proses submit.
         *
         * Jangan mengambil angka dari Label
         * yang sudah diformat.
         */

        GRData.DataKeyNames = new string[] { "NOA", "Plafond", "SisaOS" };
        GRData.DataSource = dt; 
        GRData.DataBind(); 
    }


    // =========================================================
    // DATA
    // =========================================================
    private DefaultClass.Global.SqlHelper[] GetPembiayaanParameter()
    {
        DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1); 
        DateTime endDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        var varx = new List<DefaultClass.Global.SqlHelper>
        {
            gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "DAFTAR_PIUTANG", typeof(string)),
            gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)),
            gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
            gb.CreateSPParameter("@START_DATE", ParameterDirection.Input, SqlDbType.Date, 0, startDate, typeof(DateTime)),
            gb.CreateSPParameter("@END_DATE", ParameterDirection.Input, SqlDbType.Date, 0, endDate, typeof(DateTime)),
            gb.CreateSPParameter("@NOMOR_SURAT", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string)),
            gb.CreateSPParameter("@KEPADA", ParameterDirection.Input, SqlDbType.VarChar, 100, "", typeof(string)),
            gb.CreateSPParameter("@JABATAN", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string)),
            gb.CreateSPParameter("@BANK", ParameterDirection.Input, SqlDbType.VarChar, 10, "", typeof(string)),
            gb.CreateSPParameter("@PERIHAL", ParameterDirection.Input, SqlDbType.VarChar, 255, "", typeof(string)),
            gb.CreateSPParameter("@NO_FASILITAS", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string)),
            gb.CreateSPParameter("@TUJUAN_PEMBIAYAAN", ParameterDirection.Input, SqlDbType.VarChar, 255, "", typeof(string)),
            gb.CreateSPParameter("@TENOR", ParameterDirection.Input, SqlDbType.Decimal, 0, 0m, typeof(decimal)),
            gb.CreateSPParameter("@BUNGA", ParameterDirection.Input, SqlDbType.Decimal, 0, 0m, typeof(decimal)),
            gb.CreateSPParameter("@SKEMA", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string)),
            gb.CreateSPParameter("@JAMINAN", ParameterDirection.Input, SqlDbType.VarChar, 100, "", typeof(string)),
            gb.CreateSPParameter("@NO_REKENING", ParameterDirection.Input, SqlDbType.VarChar, -1, "", typeof(string)),
            gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))
        };

        return varx.ToArray();
    }

    private DataTable GetPembiayaanData()
    {
        DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[0];

        ge.ListDataset = gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", GetPembiayaanParameter(), "constrmf");

        if (ge.ListDataset == null || ge.ListDataset.Tables.Count == 0)
        {
            return new DataTable();
        }

        DataTable dtSource = ge.ListDataset.Tables[0];
        DataTable dt = new DataTable();

        dt.Columns.Add("NOA", typeof(string));
        dt.Columns.Add("Cabang", typeof(string));
        dt.Columns.Add("NamaNasabah", typeof(string));
        dt.Columns.Add("NoSK", typeof(string));
        dt.Columns.Add("TglLahir", typeof(DateTime));
        dt.Columns.Add("NominalGaji", typeof(decimal));
        dt.Columns.Add("Plafond", typeof(decimal));
        dt.Columns.Add("SisaOS", typeof(decimal));
        dt.Columns.Add("SisaJK", typeof(int));
        dt.Columns.Add("Keterangan", typeof(string));


        foreach (DataRow row in dtSource.Rows)
        {
            DataRow newRow = dt.NewRow();

            newRow["NOA"] = row["NOA"] == DBNull.Value ? "" : row["NOA"].ToString();
            newRow["Cabang"] = row["cabang"] == DBNull.Value ? "" : row["cabang"].ToString();
            newRow["NamaNasabah"] = row["nama_nasabah"] == DBNull.Value ? "" : row["nama_nasabah"].ToString();
            newRow["NoSK"] = row["no_sk"] == DBNull.Value ? "" : row["no_sk"].ToString();
            newRow["TglLahir"] = row["tanggal_lahir"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDateTime(row["tanggal_lahir"]);
            newRow["NominalGaji"] = row["nominal_bersih"] == DBNull.Value ? 0m : Convert.ToDecimal(row["nominal_bersih"]);
            newRow["Plafond"] = row["plafon"] == DBNull.Value ? 0m : Convert.ToDecimal(row["plafon"]);
            newRow["SisaOS"] = row["sisa_os"] == DBNull.Value ? 0m : Convert.ToDecimal(row["sisa_os"]);
            newRow["SisaJK"] = row["sisa_jk"] == DBNull.Value ? 0 : Convert.ToInt32(row["sisa_jk"]);
            newRow["Keterangan"] = row["ket_jmn"] == DBNull.Value ? "" : row["ket_jmn"].ToString();

            dt.Rows.Add(newRow);
        }

        return dt;
    }


    // =========================================================
    // SELECTION
    // =========================================================

    protected void chkSelect_CheckedChanged(
        object sender,
        EventArgs e)
    {

        /*
         * Jangan melakukan SyncSelectAllCheckbox()
         * di sini.
         *
         * Checkbox individual cukup menghitung ulang
         * summary.
         */
        SyncSelectAllCheckbox();

        CalculateSummary();

    }

    // =========================================================
    // SYNC SELECT ALL
    // =========================================================

    private void SyncSelectAllCheckbox()
    {
        if (GRData.HeaderRow == null)
        {
            return;
        }


        CheckBox chkSelectAll = GRData.HeaderRow.FindControl("chkSelectAll") as CheckBox;


        if (chkSelectAll == null)
        {
            return;
        }


        bool hasData = false;
        bool allChecked = true;

        foreach (GridViewRow row in GRData.Rows)
        {
            CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;

            if (chkSelect == null)
            {
                continue;
            }

            hasData = true;

            /*
             * Begitu menemukan satu row yang tidak selected,
             * Select All langsung harus false.
             */
            if (!chkSelect.Checked)
            {
                allChecked = false;
                break;
            }
        }


        /*
         * Select All hanya checked jika:
         *
         * 1. Ada data
         * 2. Semua row checked
         */
        chkSelectAll.Checked = hasData && allChecked;
    }


    // =========================================================
    // SELECT ALL
    // =========================================================

    protected void chkSelectAll_CheckedChanged(
        object sender,
        EventArgs e)
    {

        CheckBox chkSelectAll = sender as CheckBox;


        if (chkSelectAll == null)
        {
            return;
        }


        bool selected = chkSelectAll.Checked;


        /*
         * Set SEMUA row checkbox sesuai kondisi
         * checkbox header.
         *
         * Kalau header checked:
         *     semua row checked
         *
         * Kalau header unchecked:
         *     semua row unchecked
         */

        //foreach (
        //    GridViewRow row
        //    in GRData.Rows)
        //{

        //    CheckBox chkSelect =
        //        row.FindControl(
        //            "chkSelect"
        //        ) as CheckBox;


        //    if (chkSelect == null)
        //    {
        //        continue;
        //    }


        //    chkSelect.Checked =
        //        selected;

        //}

        foreach (GridViewRow row in GRData.Rows)
        {
            CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;


            if (chkSelect != null)
            {
                chkSelect.Checked = selected;
            }
        }


        /*
         * Hitung ulang setelah seluruh checkbox
         * selesai diubah.
         */

        CalculateSummary();

    }


    // =========================================================
    // SUMMARY
    // =========================================================

    //private void CalculateSummary()
    //{

    //    int totalNoa = 0;
    //    decimal totalPlafon = 0m;
    //    decimal totalOutstanding = 0m;

    //    foreach (GridViewRow row in GRData.Rows)
    //    {

    //        CheckBox chkSelect = row.FindControl(
    //            "chkSelect"
    //        ) as CheckBox;


    //        /*
    //         * Hanya row yang dipilih.
    //         */

    //        if (chkSelect == null || !chkSelect.Checked)
    //        {
    //            continue;
    //        }


    //        /*
    //         * =================================================
    //         * AMBIL DATA DARI DATAKEY
    //         * =================================================
    //         *
    //         * DataKeyNames:
    //         *
    //         * 0 = NOA
    //         * 1 = Plafond
    //         * 2 = SisaOS
    //         *
    //         */

    //        if (GRData.DataKeys == null || GRData.DataKeys.Count <= row.RowIndex)
    //        {
    //            continue;
    //        }

    //        DataKey key = GRData.DataKeys[row.RowIndex];


    //        /*
    //         * Plafond
    //         */

    //        decimal plafond = 0m;

    //        if (key.Values["Plafond"] != null && key.Values["Plafond"] != DBNull.Value)
    //        {
    //            plafond = Convert.ToDecimal(key.Values["Plafond"]);
    //        }

    //        /*
    //         * Sisa OS
    //         */

    //        decimal sisaOS = 0m;


    //        if (key.Values["SisaOS"] != null && key.Values["SisaOS"] != DBNull.Value)
    //        {
    //            sisaOS = Convert.ToDecimal(key.Values["SisaOS"]);
    //        }

    //        /*
    //         * Tambahkan.
    //         */

    //        totalNoa++;
    //        totalPlafon += plafond;
    //        totalOutstanding += sisaOS;
    //    }


    //    // =====================================================
    //    // DISPLAY
    //    // =====================================================

    //    lblTotalNOA.Text = totalNoa.ToString("N0");
    //    lblTotalPlafon.Text = String.Format("Rp{0:N0}", totalPlafon);
    //    lblTotalOutstanding.Text = String.Format("Rp{0:N0}", totalOutstanding);

    //}

    private void CalculateSummary()
    {
        int totalNOA = 0;
        decimal totalPlafon = 0m;
        decimal totalOutstanding = 0m;

        foreach (GridViewRow row in GRData.Rows)
        {
            if (row.RowType != DataControlRowType.DataRow)
                continue;

            if (btnAjukan.Visible)
            {
                CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;

                if (chkSelect == null || !chkSelect.Checked)
                    continue;
            }

            if (GRData.DataKeys == null ||
                GRData.DataKeys.Count <= row.RowIndex)
            {
                continue;
            }

            DataKey key = GRData.DataKeys[row.RowIndex];

            decimal plafond = 0m;
            decimal sisaOS = 0m;

            if (key.Values["Plafond"] != null && key.Values["Plafond"] != DBNull.Value)
            {
                Decimal.TryParse(Convert.ToString(key.Values["Plafond"]), out plafond);
            }

            if (key.Values["SisaOS"] != null && key.Values["SisaOS"] != DBNull.Value)
            {
                Decimal.TryParse(Convert.ToString(key.Values["SisaOS"]), out sisaOS);
            }

            totalNOA++;
            totalPlafon += plafond;
            totalOutstanding += sisaOS;
        }

        lblTotalNOA.Text = totalNOA.ToString("N0"); 
        lblTotalPlafon.Text = String.Format("Rp{0:N0}", totalPlafon); 
        lblTotalOutstanding.Text = String.Format("Rp{0:N0}", totalOutstanding);
    }


    // =========================================================
    // SUBMIT
    // =========================================================
    protected void btnAjukan_Click(object sender, EventArgs e)
    {
        ClearMessage();

        /*
         * =========================================================
         * VALIDASI HEADER
         * =========================================================
         */

        if (String.IsNullOrWhiteSpace(ddlBank.SelectedValue))
        {
            ShowWarning("Bank belum dipilih.");
            return;
        }

        if (String.IsNullOrWhiteSpace(txtKepada.Text))
        {
            ShowWarning("Nama pejabat bank belum diisi.");
            return;
        }

        if (String.IsNullOrWhiteSpace(txtJabatan1.Text))
        {
            ShowWarning("Jabatan pejabat bank belum diisi.");
            return;
        }

        if (String.IsNullOrWhiteSpace(txtPerihal.Text))
        {
            ShowWarning("Perihal belum diisi.");
            return;
        }

        /*
         * =========================================================
         * VALIDASI TENOR
         * =========================================================
         */

        decimal tenor;

        if (!Decimal.TryParse(
            txtTenor.Text.Trim(),
            out tenor))
        {
            ShowWarning("Tenor tidak valid.");
            return;
        }

        if (tenor <= 0)
        {
            ShowWarning("Tenor harus lebih besar dari 0.");
            return;
        }

        /*
         * =========================================================
         * VALIDASI BUNGA
         * =========================================================
         */

        decimal bunga;

        if (!Decimal.TryParse(
            txtBunga.Text.Trim(),
            out bunga))
        {
            ShowWarning("Bunga tidak valid.");
            return;
        }

        if (bunga < 0)
        {
            ShowWarning("Bunga tidak boleh negatif.");
            return;
        }

        /*
         * =========================================================
         * AMBIL NOA TERPILIH
         * =========================================================
         */

        List<string> selectedNOA =
            GetSelectedNOA();

        if (selectedNOA == null ||
            selectedNOA.Count == 0)
        {
            ShowWarning("Minimal satu pembiayaan harus dipilih.");

            return;
        }

        /*
         * =========================================================
         * SUBMIT
         * =========================================================
         */

        string nomorPengajuan = SubmitPengajuan(selectedNOA);

        if (String.IsNullOrWhiteSpace(nomorPengajuan))
        {
            return;
        }

        /*
         * =========================================================
         * SUCCESS
         * =========================================================
         */

        ShowSuccess("Pengajuan berhasil dibuat. Nomor Pengajuan: " + nomorPengajuan);

        /*
         * Reload nominatif.
         *
         * SP akan mengembalikan data yang masih dapat
         * digunakan setelah NOA yang berhasil diajukan
         * menjadi used.
         */

        //LoadPembiayaanSendiri();
        //CalculateSummary();

        ShowSuccess("Pengajuan berhasil dibuat. Nomor Pengajuan: " + nomorPengajuan);

        ShowListPengajuan();
    }

    private List<string> GetSelectedNOA()
    {
        List<string> result = new List<string>();

        foreach (GridViewRow row in GRData.Rows)
        {
            CheckBox chkSelect =
                row.FindControl("chkSelect") as CheckBox;

            if (chkSelect == null || !chkSelect.Checked)
                continue;

            if (GRData.DataKeys == null ||
                GRData.DataKeys.Count <= row.RowIndex)
                continue;

            DataKey key = GRData.DataKeys[row.RowIndex];

            string noa = Convert.ToString(key.Values["NOA"]);

            if (!String.IsNullOrWhiteSpace(noa))
                result.Add(noa);
        }

        return result;
    }

    private DefaultClass.Global.SqlHelper[] GetSubmitParameter(string noaList)
    {
        DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1); 
        DateTime endDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        var varx = new List<DefaultClass.Global.SqlHelper>
        {
            gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SUBMIT", typeof(string)),
            gb.CreateSPParameter("@SESSIONID", ParameterDirection.Input, SqlDbType.VarChar, 50, SessLoginID, typeof(string)),
            gb.CreateSPParameter("@SESSIONBRANCHID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string)),
            gb.CreateSPParameter("@SESSIONKOPERASIID", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKoperasiID, typeof(string)),
            gb.CreateSPParameter("@SessKdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string)),
            gb.CreateSPParameter("@START_DATE", ParameterDirection.Input, SqlDbType.Date, 0, startDate, typeof(DateTime)),
            gb.CreateSPParameter("@END_DATE", ParameterDirection.Input, SqlDbType.Date, 0, endDate, typeof(DateTime)),
            gb.CreateSPParameter("@PERIODE", ParameterDirection.Input, SqlDbType.Date, 0, endDate, typeof(DateTime)),
            gb.CreateSPParameter("@NOMOR_SURAT", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string)),
            gb.CreateSPParameter("@KEPADA", ParameterDirection.Input, SqlDbType.VarChar, 100, txtKepada.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@JABATAN", ParameterDirection.Input, SqlDbType.VarChar, 50, txtJabatan1.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@BANK", ParameterDirection.Input, SqlDbType.VarChar, 10, ddlBank.SelectedValue, typeof(string)),
            gb.CreateSPParameter("@PEJABAT_KOPERASI", ParameterDirection.Input, SqlDbType.VarChar, 100, txtPejabatKoperasi.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@JABATAN_PEJABAT_KOPERASI", ParameterDirection.Input, SqlDbType.VarChar, 50, txtJabatanPejabatKoperasi.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@PERIHAL", ParameterDirection.Input, SqlDbType.VarChar, 255, txtPerihal.Text.Trim(), typeof(string)),
            //gb.CreateSPParameter("@NO_FASILITAS", ParameterDirection.Input, SqlDbType.VarChar, 50, txtNoFasilitas.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@TUJUAN_PEMBIAYAAN", ParameterDirection.Input, SqlDbType.VarChar, 255, txtTujuanPembiayaan.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@TENOR", ParameterDirection.Input, SqlDbType.Decimal, 0, Convert.ToDecimal(txtTenor.Text), typeof(decimal)),
            gb.CreateSPParameter("@BUNGA", ParameterDirection.Input, SqlDbType.Decimal, 0, Convert.ToDecimal(txtBunga.Text), typeof(decimal)),
            gb.CreateSPParameter("@SKEMA", ParameterDirection.Input, SqlDbType.VarChar, 50, txtSkema.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@JAMINAN", ParameterDirection.Input, SqlDbType.VarChar, 100, txtJaminan.Text.Trim(), typeof(string)),
            gb.CreateSPParameter("@NO_REKENING", ParameterDirection.Input, SqlDbType.VarChar, -1, noaList, typeof(string)),

            gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string))
        };

        return varx.ToArray();
    }

    private string SubmitPengajuan(List<string> selectedNOA)
    {
        if (selectedNOA == null || selectedNOA.Count == 0)
        {
            ShowWarning("Minimal satu pembiayaan harus dipilih.");

            return null;
        }

        string noaList = String.Join(",", selectedNOA.ToArray());

        DefaultClass.Global.SqlHelper[] parameters = GetSubmitParameter(noaList);

        try
        {
            ge.ListDataset = gb.GetDataJustOutPut("EXECUTING_PENGAJUAN_PEMBIAYAAN", parameters, "constrmf");

            /*
             * =========================================================
             * CEK OUTPUT PARAMETER @ErrMsg
             * =========================================================
             *
             * GetDataJustOutPut() membuat DataTable tambahan
             * bernama "dtOutput".
             *
             * Nama parameter @ErrMsg menjadi kolom:
             *
             *     ErrMsg
             *
             * berdasarkan:
             *
             * ArgumentName.Replace("@", "")
             *
             */

            if (ge.ListDataset == null)
            {
                ShowWarning("Pengajuan gagal dibuat.");

                return null;
            }

            if (ge.ListDataset.Tables.Count == 0)
            {
                ShowWarning("Pengajuan gagal dibuat.");

                return null;
            }

            DataTable dtOutput = ge.ListDataset.Tables[ge.ListDataset.Tables.Count - 1];

            string errMsg = "";

            if (dtOutput != null && dtOutput.Rows.Count > 0 && dtOutput.Columns.Contains("ErrMsg"))
            {
                if (dtOutput.Rows[0]["ErrMsg"] != DBNull.Value)
                {
                    errMsg = Convert.ToString(dtOutput.Rows[0]["ErrMsg"]);
                }
            }

            /*
             * Jika SP mengembalikan error melalui @ErrMsg,
             * tampilkan ke user dan hentikan proses.
             */

            if (!String.IsNullOrWhiteSpace(errMsg))
            {
                ShowWarning(errMsg);
                return null;
            }

            /*
             * =========================================================
             * RESULT DATASET
             * =========================================================
             *
             * GetDataJustOutPut() akan menambahkan dtOutput
             * sebagai table terakhir.
             *
             * Result dari SELECT SP berada di Tables[0].
             */

            if (ge.ListDataset.Tables.Count == 0)
            {
                ShowWarning("Pengajuan gagal dibuat."); 
                return null;
            }

            DataTable dt = ge.ListDataset.Tables[0];

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowWarning("Pengajuan gagal dibuat."); 
                return null;
            }

            /*
             * =========================================================
             * NOMOR PENGAJUAN
             * =========================================================
             */

            if (!dt.Columns.Contains("nomor_pengajuan"))
            {
                ShowWarning("Response pengajuan tidak memiliki nomor pengajuan."); 
                return null;
            }

            DataRow row = dt.Rows[0]; 
            string nomorPengajuan = row["nomor_pengajuan"] == DBNull.Value ? "" : Convert.ToString(row["nomor_pengajuan"]);

            if (String.IsNullOrWhiteSpace(nomorPengajuan))
            {
                ShowWarning("Nomor pengajuan tidak berhasil dibuat."); 
                return null;
            }

            return nomorPengajuan;
        }
        catch (Exception ex)
        {
            string message = ex.Message;

            if (String.IsNullOrWhiteSpace(message))
            {
                message = "Terjadi kesalahan saat membuat pengajuan.";
            }

            ShowWarning(message); 
            return null;
        }
    }


    // =========================================================
    // GET SELECTED DETAIL
    // =========================================================

    private List<ExecutingDetail> GetSelectedDetails()
    {

        List<ExecutingDetail> result = new List<ExecutingDetail>();

        foreach (GridViewRow row in GRData.Rows)
        {

            CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;

            if (chkSelect == null || !chkSelect.Checked)
            {
                continue;
            }

            if (GRData.DataKeys == null || GRData.DataKeys.Count <= row.RowIndex)
            {
                continue;
            }

            DataKey key = GRData.DataKeys[row.RowIndex];
            string noa = Convert.ToString(key.Values["NOA"]);

            if (String.IsNullOrWhiteSpace(noa))
            {
                continue;
            }

            decimal plafond = 0m;
            decimal sisaOS = 0m;

            if (key.Values["Plafond"] != null && key.Values["Plafond"] != DBNull.Value)
            {
                plafond = Convert.ToDecimal(key.Values["Plafond"]);
            }

            if (key.Values["SisaOS"] != null && key.Values["SisaOS"] != DBNull.Value)
            {
                sisaOS = Convert.ToDecimal(key.Values["SisaOS"]);
            }

            result.Add(new ExecutingDetail { NOA = noa, Plafond = plafond, SisaOS = sisaOS });
        }

        return result;
    }

    // =========================================================
    // MESSAGE
    // =========================================================

    private void ClearMessage()
    {

        /*
         * Saat ini menggunakan SweetAlert.
         *
         * Tidak perlu label message.
         */

    }


    private void ShowWarning(string message)
    {

        ClientScript.RegisterStartupScript(this.GetType(), "WarningAlert", "WarningAlert(" + ToJavaScriptString(message) + ");", true);

    }


    private void ShowSuccess(string message)
    {

        ClientScript.RegisterStartupScript(this.GetType(), "SuccessAlert", "SweetAlert(" + ToJavaScriptString(message) + ");", true);

    }


    private string ToJavaScriptString(string value)
    {

        if (value == null)
        {
            return "''";
        }


        return "'" + value
            .Replace("\\", "\\\\")
            .Replace("'", "\\'")
            .Replace("\r", "")
            .Replace("\n", "\\n")
            + "'";

    }


    // =========================================================
    // GRIDVIEW
    // =========================================================

    protected void GRData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        CheckBox chkSelect = e.Row.FindControl("chkSelect") as CheckBox;

        if (chkSelect != null)
        {
            chkSelect.Enabled = btnAjukan.Visible;
            chkSelect.Visible = btnAjukan.Visible;
        }
    }


    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);

        if (GRData != null && GRData.HeaderRow != null)
        {
            GRData.UseAccessibleHeader = true;
            GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    protected void btnKembaliList_Click(object sender, EventArgs e)
    {
        ShowListPengajuan();
    }
}
