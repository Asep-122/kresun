using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Kresun_FrontingPengajuan : System.Web.UI.Page
{
    Global gb = new DefaultClass.Global();
    GlobalEntities ge = new GlobalEntities();

    string KodeKonter = "FR01";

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
        try
        {
            if (!Page.IsPostBack)
            {
                pnlHeader.Visible = true;
                PnlFront.Visible = true;
                Pnlsearch.Visible = false;
                Pnlfooter4.Visible = false;

                BindDropdownMarketing();
                BindSD();
                BindGridEntity(); 
            }

            if (GRData.Rows.Count > 0)
            {
                GRData.UseAccessibleHeader = true;
                GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
            }

            // ======================================
            // HITUNG FEE SERVER-SIDE
            // ======================================
            // Fee Sena
            //decimal psnFeeSena = ParseDecimal(FeeSena.Text);
            //decimal psnFeeSenaAO = ParseDecimal(FeeAo.Text);
            //decimal psnFeeSenaPendapatan = ParseDecimal(FeeBonus.Text);
            string nominalBersih = txtNominalPengajuan.Text.Replace(".", "").Replace(",", "");
            decimal nominalPengajuan;
            if (!decimal.TryParse(nominalBersih, out nominalPengajuan))
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                //    "javascript:SweetAlert('Nominal Pengajuan tidak valid.');", true);
                //return;
            }
            decimal psnFeeSena = ParseDecimal(FeeSena.Text);
            decimal psnFeeSenaAO = ParseDecimal(FeeAo.Text);
            decimal psnFeeSenaPendapatan = ParseDecimal(FeeBonus.Text);

    


            decimal totalFeeSena =
                nominalPengajuan * psnFeeSena / 100m;

            // Fee AO
            decimal totalFeeSenaAO =
                nominalPengajuan * psnFeeSenaAO / 100m;

            // Fee Pendapatan / Perubahan
            decimal totalFeeSenaPendapatan =
                nominalPengajuan * psnFeeSenaPendapatan / 100m;

            NilaiFeeSena.Text = totalFeeSena.ToString();
            NilaiFeeAo.Text = totalFeeSenaAO.ToString();
            txtPerubahan.Text = totalFeeSenaPendapatan.ToString();
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        pnlHeader.Visible = false;
        PnlFront.Visible = false;
        Pnlsearch.Visible = true;
        Pnlfooter4.Visible = false;
        UpdatePanel1.Visible = true;
        btnBatalEdit.Visible = true;


        //  kosongkan form supaya siap diisi pengajuan baru
        ddlNomorMarketing.SelectedValue = "";
        txtNamaAo.Text = "";
        txtTelpAo.Text = "";
        DDLSD.SelectedValue = "";
        NamaSd.Text = "";
        FeeSena.Text = "4";
        FeeAo.Text = "2,5";
        FeeBonus.Text = "1,5";
        NamaNasabah.Text = "";
        NoKtp.Text = "";
        TxtNoTelponNasabah.Text = "";
        txtNopen.Text = "";
        txtNominalPengajuan.Text = "";
        txtPerubahan.Text = "";
        NilaiFeeSena.Text = "";
        NilaiFeeAo.Text = "";
        txtCatatan.Text = "";
    }

    private void BindDropdownMarketing()
    {
        try
        {

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter(
                "@kdpersh",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessKdpersh,
                typeof(string)
            );

            param[1] = gb.CreateSPParameter(
                "@kodecabang",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessBranchID,
                typeof(string)
            );

            param[2] = gb.CreateSPParameter(
                "@nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[3] = gb.CreateSPParameter(
                "@nomor_wa_pengajuan",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                16,
                DBNull.Value,
                typeof(string)
            );

            param[4] = gb.CreateSPParameter(
                "@catatan_memo",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[5] = gb.CreateSPParameter(
                "@file_ktp",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[6] = gb.CreateSPParameter(
                "@path_file",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[7] = gb.CreateSPParameter(
                "@full_URL",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[8] = gb.CreateSPParameter(
                "@STATE",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                "DROPDOWNMARKETINGTES",
                typeof(string)
            );

            param[9] = gb.CreateSPParameter(
                "@KodeSumberDana",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[10] = gb.CreateSPParameter(
                "@KodeKonter",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[11] = gb.CreateSPParameter(
                "@realisasi_nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[12] = gb.CreateSPParameter(
                "@TotalFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[13] = gb.CreateSPParameter(
                "@TotalFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[14] = gb.CreateSPParameter(
                "@TotalFeeSenaPendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[15] = gb.CreateSPParameter(
                "@PsnFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[16] = gb.CreateSPParameter(
                "@PsnFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[17] = gb.CreateSPParameter(
                "@PsnFeeSenapendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[18] = gb.CreateSPParameter(
                "@NamaNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                80,
                DBNull.Value,
                typeof(string)
            );

            param[19] = gb.CreateSPParameter(
                "@NotelponNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[20] = gb.CreateSPParameter(
                "@nipnopen",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[21] = gb.CreateSPParameter(
                "@KodenikAO",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[22] = gb.CreateSPParameter(
                "@ErrMsg",
                ParameterDirection.Output,
                SqlDbType.VarChar,
                8000,
                ParameterDirection.Output,
                typeof(string)
            );

            param[23] = gb.CreateSPParameter(
            "@IdKTP",
            ParameterDirection.Input,
            SqlDbType.VarChar,
            30,
            DBNull.Value,
            typeof(string));

            param[24] = gb.CreateSPParameter(
           "@id",
           ParameterDirection.Input,
           SqlDbType.VarChar,
           30,
           DBNull.Value,
           typeof(string));

            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );


            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables.Count > 0 &&
    ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ge.ListDataset.Tables[0];
                ViewState["DT_Marketing"] = dt;

                // [DIUBAH] value pakai index array (bukan "notelpon"), karena notelpon
                // bisa duplikat/kosong antar AO -> ASP.NET salah restore SelectedItem
                // saat postback (root cause bug "pilih 0009 tersimpan jadi 0002")
                ddlNomorMarketing.Items.Clear();
                ddlNomorMarketing.Items.Add(new ListItem("-- Pilih Marketing --", ""));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string detailKry = dt.Rows[i]["detailKry"].ToString();
                    string notelpon = dt.Rows[i]["notelpon"].ToString();

                    ListItem li = new ListItem(detailKry, i.ToString());
                    li.Attributes["data-notelpon"] = notelpon; // [BARU] dipakai JS untuk isi txtTelpAo
                    ddlNomorMarketing.Items.Add(li);

                    System.Diagnostics.Debug.WriteLine(
                        "detailKry = [" + detailKry + "] | notelpon = [" + notelpon + "]"
                    );
                }
            }


            else
            {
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
            if (string.IsNullOrEmpty(ddlNomorMarketing.SelectedValue))
            {
                txtNamaAo.Text = "";
                txtTelpAo.Text = "";
                return;
            }

            DataTable dtMarketing = ViewState["DT_Marketing"] as DataTable;
            if (dtMarketing == null)
            {
                txtTelpAo.Text = "";
                return;
            }

            // [DIUBAH] SelectedValue sekarang index ke DT_Marketing, bukan notelpon
            int idx = int.Parse(ddlNomorMarketing.SelectedValue);
            DataRow row = dtMarketing.Rows[idx];

            txtNamaAo.Text = ddlNomorMarketing.SelectedItem.Text.Split('-')[0].Trim();
            txtTelpAo.Text = row["notelpon"].ToString();
        }
        catch (Exception X)
        {
            txtTelpAo.Text = "";
            ScriptManager.RegisterStartupScript(
                this, this.GetType(), "MarketingError",
                "SweetAlert('" + X.Message.Replace("'", "\\'") + "');", true
            );
        }
    }


    protected void ddlSumberDana_SelectedIndexChanged(object sender, EventArgs e)
    {
        string value = DDLSD.SelectedValue;
        string text = DDLSD.SelectedItem.Text;

        NamaSd.Text = text;
    }
    private void BindSD()
    {
        try
        {


            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter(
                "@kdpersh",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessKdpersh,
                typeof(string)
            );

            param[1] = gb.CreateSPParameter(
                "@kodecabang",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessBranchID,
                typeof(string)
            );

            param[2] = gb.CreateSPParameter(
                "@nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[3] = gb.CreateSPParameter(
                "@nomor_wa_pengajuan",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                16,
                DBNull.Value,
                typeof(string)
            );

            param[4] = gb.CreateSPParameter(
                "@catatan_memo",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[5] = gb.CreateSPParameter(
                "@file_ktp",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[6] = gb.CreateSPParameter(
                "@path_file",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[7] = gb.CreateSPParameter(
                "@full_URL",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[8] = gb.CreateSPParameter(
                "@STATE",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                "DDLSD",
                typeof(string)
            );

            param[9] = gb.CreateSPParameter(
                "@KodeSumberDana",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[10] = gb.CreateSPParameter(
                "@KodeKonter",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[11] = gb.CreateSPParameter(
                "@realisasi_nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[12] = gb.CreateSPParameter(
                "@TotalFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[13] = gb.CreateSPParameter(
                "@TotalFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[14] = gb.CreateSPParameter(
                "@TotalFeeSenaPendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[15] = gb.CreateSPParameter(
                "@PsnFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[16] = gb.CreateSPParameter(
                "@PsnFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[17] = gb.CreateSPParameter(
                "@PsnFeeSenapendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[18] = gb.CreateSPParameter(
                "@NamaNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                80,
                DBNull.Value,
                typeof(string)
            );

            param[19] = gb.CreateSPParameter(
                "@NotelponNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[20] = gb.CreateSPParameter(
                "@nipnopen",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[21] = gb.CreateSPParameter(
                "@KodenikAO",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[22] = gb.CreateSPParameter(
                "@ErrMsg",
                ParameterDirection.Output,
                SqlDbType.VarChar,
                8000,
                ParameterDirection.Output,
                typeof(string)
            );
            param[23] = gb.CreateSPParameter(
                "@IdKTP",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string));

            param[24] = gb.CreateSPParameter(
           "@id",
           ParameterDirection.Input,
           SqlDbType.VarChar,
           30,
           DBNull.Value,
           typeof(string));

            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables.Count > 0 && ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                DataTable dtSumberDana = ge.ListDataset.Tables[0];


                // Alasan: DataValueField = "nohp" bisa duplikat/kosong antar baris,
                // yang menyebabkan ASP.NET salah pilih item saat restore postback.
                DDLSD.Items.Clear();
                DDLSD.Items.Add(new ListItem("-- Pilih Sumber Dana --", ""));

                for (int i = 0; i < dtSumberDana.Rows.Count; i++)
                {
                    string NamaBank = dtSumberDana.Rows[i]["NamaBankFull"].ToString();
                    DDLSD.Items.Add(new ListItem(NamaBank, i.ToString()));
                }

                // karena BindSD() tidak dipanggil ulang saat postback (hanya saat !IsPostBack).
                ViewState["DT_SumberDana"] = dtSumberDana;
            }
            else
            {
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

    private decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        return decimal.Parse(
            value.Trim(),
            NumberStyles.Number,
            CultureInfo.GetCultureInfo("id-ID")
        );
    }

    protected void btnSimpanPengajuan_Click(object sender, EventArgs e)
    {
        try
        {
          

            if (string.IsNullOrWhiteSpace(ddlNomorMarketing.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Nomor Marketing wajib diisi.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNoTelponNasabah.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('No. HP Calon Nasabah wajib diisi.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNominalPengajuan.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Nominal Pengajuan wajib diisi.');", true);
                return;
            }

            if (!fuKTP.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('File KTP wajib diupload.');", true);
                return;
            }

            string ekstensi = Path.GetExtension(fuKTP.FileName).ToLower();
            string[] ekstensiValid = { ".jpg", ".jpeg", ".png", ".pdf" };
            if (Array.IndexOf(ekstensiValid, ekstensi) < 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Format file KTP tidak didukung. Gunakan JPG, JPEG, PNG, atau PDF.');", true);
                return;
            }

            // Validasi ukuran file maksimal 2 MB
            const int maksUkuranBytes = 2 * 1024 * 1024;
            if (fuKTP.PostedFile.ContentLength > maksUkuranBytes)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Ukuran file KTP maksimal 2 MB.');", true);
                return;
            }


            string nominalBersih = txtNominalPengajuan.Text.Replace(".", "").Replace(",", "");
            decimal nominalPengajuan;
            if (!decimal.TryParse(nominalBersih, out nominalPengajuan))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Nominal Pengajuan tidak valid.');", true);
                return;
            }

            // ---------- Simpan file KTP ke folder server ----------
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string namaFileUnik = ddlNomorMarketing.SelectedItem.Text.Split('-')[1] + "_" + timestamp + ekstensi;
            string folderTujuan = Server.MapPath("~/Files/Fronting/Pengajuan"); 

            if (!Directory.Exists(folderTujuan))
            {
                Directory.CreateDirectory(folderTujuan);
            }

            string pathFisik = Path.Combine(folderTujuan, namaFileUnik);
            fuKTP.SaveAs(pathFisik);

            string pathRelatif = "/Files/Fronting/Pengajuan/" + namaFileUnik;
            //string id = ddlNomorMarketing.SelectedValue.Trim() + "_" + timestamp;


            string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
            // tidak berfungsi di lokal untuk kirim fullURL WA
            string fullURL = baseUrl + "/Files/Fronting/Pengajuan/" + namaFileUnik;
            int indexSumberDana = int.Parse(DDLSD.SelectedValue);

            DataTable dtSumberDana = ViewState["DT_SumberDana"] as DataTable;
            if (dtSumberDana == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Data Sumber Dana tidak valid, silakan muat ulang halaman.');", true);
                return;
            }
            string kodeSumberDanaTerpilih = dtSumberDana.Rows[indexSumberDana]["KodeBank"].ToString();
            string nohpSumberDanaTerpilih = dtSumberDana.Rows[indexSumberDana]["nohp"].ToString();

            // ======================================
            // HITUNG FEE SERVER-SIDE
            // ======================================

            //// Fee Sena
            decimal psnFeeSena = ParseDecimal(FeeSena.Text);
            decimal psnFeeSenaAO = ParseDecimal(FeeAo.Text);
            decimal psnFeeSenaPendapatan = ParseDecimal(FeeBonus.Text);
            decimal totalFeeSena =
                nominalPengajuan * psnFeeSena / 100m;

            // Fee AO
            decimal totalFeeSenaAO =
                nominalPengajuan * psnFeeSenaAO / 100m;

            // Fee Pendapatan / Perubahan
            decimal totalFeeSenaPendapatan =
                nominalPengajuan * psnFeeSenaPendapatan / 100m;

            // ---------- Simpan ke database ----------
            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter(
                "@kdpersh",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessKdpersh,
                typeof(string)
            );

            param[1] = gb.CreateSPParameter(
                "@kodecabang",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessBranchID,
                typeof(string)
            );

            param[2] = gb.CreateSPParameter(
                "@nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                nominalPengajuan,
                typeof(decimal)
            );

            param[3] = gb.CreateSPParameter(
                "@nomor_wa_pengajuan",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                16,
                nohpSumberDanaTerpilih, 
                //DBNull.Value,
                typeof(string)
            );

            param[4] = gb.CreateSPParameter(
                "@catatan_memo",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                txtCatatan.Text,
                typeof(string)
            );

            param[5] = gb.CreateSPParameter(
                "@file_ktp",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                namaFileUnik,
                typeof(string)
            );

            param[6] = gb.CreateSPParameter(
                "@path_file",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                pathRelatif,
                typeof(string)
            );

            param[7] = gb.CreateSPParameter(
                "@full_URL",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                fullURL,
                typeof(string)
            );

            param[8] = gb.CreateSPParameter(
                "@STATE",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                "INSERT",
                typeof(string)
            );

            param[9] = gb.CreateSPParameter(
                "@KodeSumberDana",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                kodeSumberDanaTerpilih,
                typeof(string)
            );

            param[10] = gb.CreateSPParameter(
                "@KodeKonter",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                KodeKonter,
                typeof(string)
            );

            param[11] = gb.CreateSPParameter(
     "@realisasi_nominal_pengajuan",
     ParameterDirection.Input,
     SqlDbType.Decimal,
     18,
     ParseDecimal(TxtRealisasi.Text),
     typeof(decimal)
 );

            param[12] = gb.CreateSPParameter(
                "@TotalFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                 totalFeeSena,
                typeof(decimal)
            );

            param[13] = gb.CreateSPParameter(
                "@TotalFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                 totalFeeSenaAO,
                typeof(decimal)
            );

            param[14] = gb.CreateSPParameter(
                "@TotalFeeSenaPendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                totalFeeSenaPendapatan,
                typeof(decimal)
            );

            param[15] = gb.CreateSPParameter(
     "@PsnFeeSena",
     ParameterDirection.Input,
     SqlDbType.Decimal,
     18,
     ParseDecimal(FeeSena.Text),
     typeof(decimal));

            param[16] = gb.CreateSPParameter(
                "@PsnFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                ParseDecimal(FeeAo.Text),
                typeof(decimal));

            param[17] = gb.CreateSPParameter(
                "@PsnFeeSenapendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                ParseDecimal(FeeBonus.Text),
                typeof(decimal));

            param[18] = gb.CreateSPParameter(
                "@NamaNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                80,
                NamaNasabah.Text,
                typeof(string)
            );

            param[19] = gb.CreateSPParameter(
                "@NotelponNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                30,
                TxtNoTelponNasabah.Text.Trim(),
                typeof(string)
            );

            param[20] = gb.CreateSPParameter(
                "@nipnopen",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                txtNopen.Text,
                typeof(string)
            );

            param[21] = gb.CreateSPParameter(
                "@KodenikAO",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                ddlNomorMarketing.SelectedItem.Text.Split('-')[1],
                typeof(string)
            );

            param[22] = gb.CreateSPParameter(
                "@ErrMsg",
                ParameterDirection.Output,
                SqlDbType.VarChar,
                8000,
                ParameterDirection.Output,
                typeof(string)
            );

            param[23] = gb.CreateSPParameter(
                "@IdKTP",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                NoKtp.Text,
                typeof(string));

            param[24] = gb.CreateSPParameter(
                   "@id",
                   ParameterDirection.Input,
                   SqlDbType.VarChar,
                   30,
                   DBNull.Value,
                   typeof(string));
            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             ParseDecimal(txtTelpAo.Text),
             typeof(decimal)
         );



            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");
            DataTable lastResult = ge.ListDataset.Tables[ge.ListDataset.Tables.Count - 1];

            if (lastResult.Rows[0][0].ToString().Contains("Success"))
            {
                //ddlNomorMarketing.SelectedValue = "";
                //DDLSD.SelectedValue = "";
                //TxtNoTelponNasabah.Text = "";
                //txtNominalPengajuan.Text = "";

                
                Pnlsearch.Visible = false;
                Pnlfooter4.Visible = false;
                pnlHeader.Visible = true;
                PnlFront.Visible = true;
                BindGridEntity();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:Alert('Simpan Berhasil!','Data pengajuan berhasil disimpan','top-right','success');", true);
            }
            else
            {
                string pesan = ge.ListDataset.Tables[0].Rows[0][0].ToString();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('" + pesan.Replace("'", "\\'") + "');", true);
            }


        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }

    }

    // ======================================PANEL GRID================================================== 
    public void BindGridEntity()
    {
        try
        {

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter(
                "@kdpersh",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessKdpersh,
                typeof(string)
            );

            param[1] = gb.CreateSPParameter(
                "@kodecabang",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessBranchID,
                typeof(string)
            );

            param[2] = gb.CreateSPParameter(
                "@nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[3] = gb.CreateSPParameter(
                "@nomor_wa_pengajuan",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                16,
                DBNull.Value,
                typeof(string)
            );

            param[4] = gb.CreateSPParameter(
                "@catatan_memo",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[5] = gb.CreateSPParameter(
                "@file_ktp",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[6] = gb.CreateSPParameter(
                "@path_file",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[7] = gb.CreateSPParameter(
                "@full_URL",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[8] = gb.CreateSPParameter(
                "@STATE",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                "DATAJURNAL",
                typeof(string)
            );

            param[9] = gb.CreateSPParameter(
                "@KodeSumberDana",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[10] = gb.CreateSPParameter(
                "@KodeKonter",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[11] = gb.CreateSPParameter(
                "@realisasi_nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[12] = gb.CreateSPParameter(
                "@TotalFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[13] = gb.CreateSPParameter(
                "@TotalFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[14] = gb.CreateSPParameter(
                "@TotalFeeSenaPendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[15] = gb.CreateSPParameter(
                "@PsnFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[16] = gb.CreateSPParameter(
                "@PsnFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[17] = gb.CreateSPParameter(
                "@PsnFeeSenapendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[18] = gb.CreateSPParameter(
                "@NamaNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                80,
                DBNull.Value,
                typeof(string)
            );

            param[19] = gb.CreateSPParameter(
                "@NotelponNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[20] = gb.CreateSPParameter(
                "@nipnopen",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[21] = gb.CreateSPParameter(
                "@KodenikAO",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[22] = gb.CreateSPParameter(
                "@ErrMsg",
                ParameterDirection.Output,
                SqlDbType.VarChar,
                8000,
                ParameterDirection.Output,
                typeof(string)
            );

            param[23] = gb.CreateSPParameter(
                "@IdKTP",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string));

            param[24] = gb.CreateSPParameter(
           "@id",
           ParameterDirection.Input,
           SqlDbType.VarChar,
           30,
           DBNull.Value,
           typeof(string));
            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );


            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
            GRData.DataBind();
            ViewState["DT_ApprovalData"] = ge.ListDataset.Tables[0].Copy();
            GRData.UseAccessibleHeader = true;
            GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    public void BindGridEntityx()
    {
        try
        {
            var WhereCond = "";
            string sign = txtSearch.Text.Trim().Contains("%") ? " like " : " = ";
            WhereCond = string.Format(" {0} ", txtSearch.Text.Trim() != "" ? ddlSearch.SelectedValue + sign + "'" + txtSearch.Text + "'" : "");

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@wherecond", ParameterDirection.Input, SqlDbType.VarChar, 0, WhereCond, typeof(String));
            Params[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            Params[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SEARCHBY", typeof(string));
            Params[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[4] = gb.CreateSPParameter("@form", ParameterDirection.Input, SqlDbType.VarChar, 8, "D1", typeof(string));
            Params[5] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
            ge.ListDataset = gb.GetDataJustOutPut("AR_GetSEARCH", Params, "constrmf");

            GRData.DataSource = ge.ListDataset.Tables[0];
            GRData.DataBind();

            GRData.UseAccessibleHeader = true;
            GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch (System.Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }
    protected void lnkCari_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == "")
        {
            BindGridEntity();
        }
        else
        {
            BindGridEntityx();
        }
    }



    protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "EDIT_DATA")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = GRData.Rows[rowIndex];

                Label lblId = row.FindControl("lblIdPengajuan") as Label;

                if (lblId == null)
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "EditError",
                        "SweetAlert('lblIdPengajuan tidak ditemukan');",
                        true
                    );
                    return;
                }

                string idPengajuan = lblId.Text.Trim();

                if (string.IsNullOrEmpty(idPengajuan))
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "EditError",
                        "SweetAlert('ID pengajuan kosong');",
                        true
                    );
                    return;
                }

                ShowEditReview(idPengajuan);
            }
            else if (e.CommandName == "APPROVE")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = GRData.Rows[rowIndex];

                Label lblId = row.FindControl("lblIdPengajuan") as Label;

                if (lblId == null)
                    return;

                string idPengajuan = lblId.Text.Trim();

                ShowApprovalReview(idPengajuan);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "RowCommandError",
                "SweetAlert('" +
                HttpUtility.JavaScriptStringEncode(ex.Message) +
                "');",
                true
            );

            gb.SaveErroLog(
                ex.Message,
                Path.GetFileName(Request.Path),
                SessLoginID,
                Server.MapPath(
                    "~/ErrorLog/ErrorLog" +
                    DateTime.Now.ToString("MM") +
                    DateTime.Now.ToString("yyyy") +
                    ".xml"
                )
            );
        }
    }

    private void ShowEditReview(string id)
    {
        DataTable dt = ViewState["DT_ApprovalData"] as DataTable;
        if (dt == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('Data tidak ditemukan, silakan muat ulang halaman.');", true);
            return;
        }

        DataRow row = dt.AsEnumerable().FirstOrDefault(r => r["id"].ToString().Trim() == id.Trim());
        if (row == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('Data pengajuan tidak ditemukan (id: " + id + ").');", true);
            return;
        }

        NamaNasabah.Text = GetColumnSafe(row, "NamaNasabah");
        NoKtp.Text = GetColumnSafe(row, "IdKTP");
        TxtNoTelponNasabah.Text = GetColumnSafe(row, "NotelponNasabah");
        txtNopen.Text = GetColumnSafe(row, "nipnopen");
        txtNominalPengajuan.Text = GetColumnSafe(row, "nominal_pengajuan");
        txtCatatan.Text = GetColumnSafe(row, "catatan_memo");
        FeeSena.Text = GetColumnSafe(row, "PsnFeeSena");
        FeeAo.Text = GetColumnSafe(row, "PsnFeeSenaAO");
        FeeBonus.Text = GetColumnSafe(row, "PsnFeeSenapendapatan");
        NilaiFeeSena.Text = GetColumnSafe(row, "TotalFeeSena");
        NilaiFeeAo.Text = GetColumnSafe(row, "TotalFeeSenaAO");
        txtPerubahan.Text = GetColumnSafe(row, "TotalFeeSenaPendapatan");
        NamaSd.Text = GetColumnSafe(row, "NamaBank");
        txtNamaAo.Text = GetColumnSafe(row, "NamaKry");
        txtTelpAo.Text = GetColumnSafe(row, "NotelponAo");
        TampilkanPreviewKTP(GetColumnSafe(row, "path_file"));
        TxtRealisasi.Text = GetColumnSafe(row, "realisasi_nominal_pengajuan");

        // Disable semua dulu, baru aktifkan field yang boleh diedit
        SetPengajuanFieldsEnabled(false);
        txtCatatan.Enabled = true;
        NamaNasabah.Enabled = true;
        NoKtp.Enabled = true;
        TxtNoTelponNasabah.Enabled = true;
        txtNopen.Enabled = true;
        FeeSena.Enabled = true;
        FeeAo.Enabled = true;
        FeeBonus.Enabled = true;

        fuKTP.Visible = true;

        hdnMode.Value = "EDIT";
        hdnIdApprove.Value = id;

        pnlHeader.Visible = false;
        PnlFront.Visible = false;
        Pnlsearch.Visible = true;
        Pnlfooter4.Visible = false;

        btnSimpanPengajuan.Visible = false;
        btnConfirmApprove.Visible = false;
        btnBatalApprove.Visible = false;
        btnConfirmEdit.Visible = true;
        btnBatalEdit.Visible = true;
    }

    protected void btnConfirmEdit_Click(object sender, EventArgs e)
    {
        try
        {
            string idPengajuan = hdnIdApprove.Value;

            if (string.IsNullOrWhiteSpace(NamaNasabah.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Nama Nasabah wajib diisi.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNoTelponNasabah.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('No. Telpon Nasabah wajib diisi.');", true);
                return;
            }

            string nominalBersih = txtNominalPengajuan.Text.Replace(".", "").Replace(",", "");
            decimal nominalPengajuan;
            if (!decimal.TryParse(nominalBersih, out nominalPengajuan))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('Nominal Pengajuan tidak valid.');", true);
                return;
            }


            

            decimal psnFeeSena = ParseDecimal(FeeSena.Text);
            decimal psnFeeSenaAO = ParseDecimal(FeeAo.Text);
            decimal psnFeeSenaPendapatan = ParseDecimal(FeeBonus.Text);

            decimal totalFeeSena = nominalPengajuan * psnFeeSena / 100m;
            decimal totalFeeSenaAO = nominalPengajuan * psnFeeSenaAO / 100m;
            decimal totalFeeSenaPendapatan = nominalPengajuan * psnFeeSenaPendapatan / 100m;

            string namaFileUnikBaru = null;
            string pathRelatifBaru = null;

            if (fuKTP.HasFile)
            {
                string ekstensi = Path.GetExtension(fuKTP.FileName).ToLower();
                string[] ekstensiValid = { ".jpg", ".jpeg", ".png", ".pdf" };

                if (Array.IndexOf(ekstensiValid, ekstensi) < 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                        "javascript:SweetAlert('Format file KTP tidak didukung. Gunakan JPG, JPEG, PNG, atau PDF.');", true);
                    return;
                }

                const int maksUkuranBytes = 2 * 1024 * 1024;
                if (fuKTP.PostedFile.ContentLength > maksUkuranBytes)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                        "javascript:SweetAlert('Ukuran file KTP maksimal 2 MB.');", true);
                    return;
                }
            

                string timestampBaru = DateTime.Now.ToString("yyyyMMddHHmmss");
                namaFileUnikBaru = idPengajuan.Trim() + "_" + timestampBaru + ekstensi;

                string folderTujuan = Server.MapPath("~/Files/Fronting/Pengajuan");
                if (!Directory.Exists(folderTujuan))
                    Directory.CreateDirectory(folderTujuan);

                string pathFisikBaru = Path.Combine(folderTujuan, namaFileUnikBaru);
                fuKTP.SaveAs(pathFisikBaru);

                pathRelatifBaru = "/Files/Fronting/Pengajuan/" + namaFileUnikBaru;
            }

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            param[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            param[2] = gb.CreateSPParameter("@nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, nominalPengajuan, typeof(decimal));
            param[3] = gb.CreateSPParameter("@nomor_wa_pengajuan", ParameterDirection.Input, SqlDbType.VarChar, 16, DBNull.Value, typeof(string));
            param[4] = gb.CreateSPParameter("@catatan_memo", ParameterDirection.Input, SqlDbType.VarChar, 50, txtCatatan.Text, typeof(string));
            param[5] = gb.CreateSPParameter("@file_ktp", ParameterDirection.Input, SqlDbType.VarChar, 50,
                namaFileUnikBaru != null ? (object)namaFileUnikBaru : DBNull.Value, typeof(string)); 
            param[6] = gb.CreateSPParameter("@path_file", ParameterDirection.Input, SqlDbType.VarChar, 100,
                pathRelatifBaru != null ? (object)pathRelatifBaru : DBNull.Value, typeof(string)); 
            param[7] = gb.CreateSPParameter("@full_URL", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[8] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATE", typeof(string));
            param[9] = gb.CreateSPParameter("@KodeSumberDana", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[10] = gb.CreateSPParameter("@KodeKonter", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[11] = gb.CreateSPParameter("@realisasi_nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, ParseDecimal(TxtRealisasi.Text), typeof(decimal));
            param[12] = gb.CreateSPParameter("@TotalFeeSena", ParameterDirection.Input, SqlDbType.Decimal, 18, totalFeeSena, typeof(decimal));
            param[13] = gb.CreateSPParameter("@TotalFeeSenaAO", ParameterDirection.Input, SqlDbType.Decimal, 18, totalFeeSenaAO, typeof(decimal));
            param[14] = gb.CreateSPParameter("@TotalFeeSenaPendapatan", ParameterDirection.Input, SqlDbType.Decimal, 18, totalFeeSenaPendapatan, typeof(decimal));
            param[15] = gb.CreateSPParameter("@PsnFeeSena", ParameterDirection.Input, SqlDbType.Decimal, 18, psnFeeSena, typeof(decimal));
            param[16] = gb.CreateSPParameter("@PsnFeeSenaAO", ParameterDirection.Input, SqlDbType.Decimal, 18, psnFeeSenaAO, typeof(decimal));
            param[17] = gb.CreateSPParameter("@PsnFeeSenapendapatan", ParameterDirection.Input, SqlDbType.Decimal, 18, psnFeeSenaPendapatan, typeof(decimal));
            param[18] = gb.CreateSPParameter("@NamaNasabah", ParameterDirection.Input, SqlDbType.NVarChar, 80, NamaNasabah.Text, typeof(string));
            param[19] = gb.CreateSPParameter("@NotelponNasabah", ParameterDirection.Input, SqlDbType.NVarChar, 30, TxtNoTelponNasabah.Text.Trim(), typeof(string));
            param[20] = gb.CreateSPParameter("@nipnopen", ParameterDirection.Input, SqlDbType.VarChar, 50, txtNopen.Text, typeof(string));
            param[21] = gb.CreateSPParameter("@KodenikAO", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[22] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            param[23] = gb.CreateSPParameter("@IdKTP", ParameterDirection.Input, SqlDbType.VarChar, 30, NoKtp.Text, typeof(string));
            param[24] = gb.CreateSPParameter("@id", ParameterDirection.Input, SqlDbType.VarChar, 30, idPengajuan, typeof(string));
            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:Alert('Perubahan Disimpan!','','top-right','success');", true);
                ResetToGridView();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString().Replace("'", "") + "');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    protected void btnBatalEdit_Click(object sender, EventArgs e)
    {
        ResetToGridView();
    }

    private void ShowApprovalReview(string id)
    {
        DataTable dt = ViewState["DT_ApprovalData"] as DataTable;
        if (dt == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('Data tidak ditemukan, silakan muat ulang halaman.');", true);
            return;
        }

        DataRow row = dt.AsEnumerable().FirstOrDefault(r => r["id"].ToString() == id);
        if (row == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('Data pengajuan tidak ditemukan.');", true);
            return;
        }

        // isi ulang field form pakai data existing (nama kolom sesuaikan sama hasil SP STATE=DATAJURNAL kamu)
        NamaNasabah.Text = GetColumnSafe(row, "NamaNasabah");
        NoKtp.Text = GetColumnSafe(row, "IdKTP");
        TxtNoTelponNasabah.Text = GetColumnSafe(row, "NotelponNasabah");
        txtNopen.Text = GetColumnSafe(row, "nipnopen");
        txtNominalPengajuan.Text = GetColumnSafe(row, "nominal_pengajuan");
        txtCatatan.Text = GetColumnSafe(row, "catatan_memo");
        FeeSena.Text = GetColumnSafe(row, "PsnFeeSena");
        FeeAo.Text = GetColumnSafe(row, "PsnFeeSenaAO");
        FeeBonus.Text = GetColumnSafe(row, "PsnFeeSenapendapatan");
        NilaiFeeSena.Text = GetColumnSafe(row, "TotalFeeSena");
        NilaiFeeAo.Text = GetColumnSafe(row, "TotalFeeSenaAO");
        txtPerubahan.Text = GetColumnSafe(row, "TotalFeeSenaPendapatan");
        NamaSd.Text = GetColumnSafe(row, "NamaBank");
        txtNamaAo.Text = GetColumnSafe(row, "NamaKry");
        txtTelpAo.Text = GetColumnSafe(row, "NotelponAo");
        TampilkanPreviewKTP(GetColumnSafe(row, "path_file"));

        SetPengajuanFieldsEnabled(false); 
        fuKTP.Visible = false;         

        hdnMode.Value = "APPROVE";
        hdnIdApprove.Value = id;

        pnlHeader.Visible = false;
        PnlFront.Visible = false;
        Pnlsearch.Visible = true;
        Pnlfooter4.Visible = false;

        btnSimpanPengajuan.Visible = false;
        btnConfirmApprove.Visible = true;
        btnBatalApprove.Visible = true;
        btnBatalEdit.Visible = true;
    }

    private string GetColumnSafe(DataRow row, string colName)
    {
        return row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value
            ? row[colName].ToString()
            : "";
    }

    private void SetPengajuanFieldsEnabled(bool enabled)
    {
        ddlNomorMarketing.Enabled = enabled;
        DDLSD.Enabled = enabled;
        FeeSena.Enabled = enabled;
        FeeAo.Enabled = enabled;
        FeeBonus.Enabled = enabled;
        NamaNasabah.Enabled = enabled;
        NoKtp.Enabled = enabled;
        TxtNoTelponNasabah.Enabled = enabled;
        txtNopen.Enabled = enabled;
        txtNominalPengajuan.Enabled = enabled;
        txtCatatan.Enabled = enabled;
        // txtNamaAo, txtTelpAo, NamaSd, txtPerubahan, NilaiFeeSena, NilaiFeeAo
        // memang sudah readonly by design, biarin apa adanya
    }


    protected void btnTolakApprove_Click(object sender, EventArgs e)
    { 
        try {
            string idPengajuan = hdnIdApprove.Value;

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];

            param[0] = gb.CreateSPParameter(
                "@kdpersh",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessKdpersh,
                typeof(string)
            );

            param[1] = gb.CreateSPParameter(
                "@kodecabang",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                10,
                SessBranchID,
                typeof(string)
            );

            param[2] = gb.CreateSPParameter(
                "@nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[3] = gb.CreateSPParameter(
                "@nomor_wa_pengajuan",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                16,
                DBNull.Value,
                typeof(string)
            );

            param[4] = gb.CreateSPParameter(
                "@catatan_memo",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[5] = gb.CreateSPParameter(
                "@file_ktp",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[6] = gb.CreateSPParameter(
                "@path_file",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[7] = gb.CreateSPParameter(
                "@full_URL",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                100,
                DBNull.Value,
                typeof(string)
            );

            param[8] = gb.CreateSPParameter(
                "@STATE",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                "TOLAK",
                typeof(string)
            );

            param[9] = gb.CreateSPParameter(
                "@KodeSumberDana",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[10] = gb.CreateSPParameter(
                "@KodeKonter",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[11] = gb.CreateSPParameter(
                "@realisasi_nominal_pengajuan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[12] = gb.CreateSPParameter(
                "@TotalFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[13] = gb.CreateSPParameter(
                "@TotalFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[14] = gb.CreateSPParameter(
                "@TotalFeeSenaPendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[15] = gb.CreateSPParameter(
                "@PsnFeeSena",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[16] = gb.CreateSPParameter(
                "@PsnFeeSenaAO",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[17] = gb.CreateSPParameter(
                "@PsnFeeSenapendapatan",
                ParameterDirection.Input,
                SqlDbType.Decimal,
                18,
                DBNull.Value,
                typeof(decimal)
            );

            param[18] = gb.CreateSPParameter(
                "@NamaNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                80,
                DBNull.Value,
                typeof(string)
            );

            param[19] = gb.CreateSPParameter(
                "@NotelponNasabah",
                ParameterDirection.Input,
                SqlDbType.NVarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[20] = gb.CreateSPParameter(
                "@nipnopen",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                50,
                DBNull.Value,
                typeof(string)
            );

            param[21] = gb.CreateSPParameter(
                "@KodenikAO",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string)
            );

            param[22] = gb.CreateSPParameter(
                "@ErrMsg",
                ParameterDirection.Output,
                SqlDbType.VarChar,
                8000,
                ParameterDirection.Output,
                typeof(string)
            );
            param[23] = gb.CreateSPParameter(
                "@IdKTP",
                ParameterDirection.Input,
                SqlDbType.VarChar,
                30,
                DBNull.Value,
                typeof(string));

            param[24] = gb.CreateSPParameter(
   "@id",
   ParameterDirection.Input,
   SqlDbType.VarChar,
   30,
   idPengajuan,
   typeof(string));
            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:Alert('Pengajuan Ditolak!','','top-right','success');", true);
                BindGridEntity();
                ResetToGridView();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString().Replace("'", "") + "');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    protected void btnConfirmApprove_Click(object sender, EventArgs e)
    {
        try
        {
            string idPengajuan = hdnIdApprove.Value;

            DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[26];
            // isi param[0..23] sama persis kayak blok APPROVE yang lama (semua DBNull.Value,
            // kecuali kdpersh, kodecabang, STATE="APROVE")
            param[0] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            param[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            param[2] = gb.CreateSPParameter("@nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[3] = gb.CreateSPParameter("@nomor_wa_pengajuan", ParameterDirection.Input, SqlDbType.VarChar, 16, DBNull.Value, typeof(string));
            param[4] = gb.CreateSPParameter("@catatan_memo", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[5] = gb.CreateSPParameter("@file_ktp", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[6] = gb.CreateSPParameter("@path_file", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[7] = gb.CreateSPParameter("@full_URL", ParameterDirection.Input, SqlDbType.VarChar, 100, DBNull.Value, typeof(string));
            param[8] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "APROVE", typeof(string));
            param[9] = gb.CreateSPParameter("@KodeSumberDana", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[10] = gb.CreateSPParameter("@KodeKonter", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[11] = gb.CreateSPParameter("@realisasi_nominal_pengajuan", ParameterDirection.Input, SqlDbType.Decimal, 18, ParseDecimal(TxtRealisasi.Text), typeof(decimal));
            param[12] = gb.CreateSPParameter("@TotalFeeSena", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[13] = gb.CreateSPParameter("@TotalFeeSenaAO", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[14] = gb.CreateSPParameter("@TotalFeeSenaPendapatan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[15] = gb.CreateSPParameter("@PsnFeeSena", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[16] = gb.CreateSPParameter("@PsnFeeSenaAO", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[17] = gb.CreateSPParameter("@PsnFeeSenapendapatan", ParameterDirection.Input, SqlDbType.Decimal, 18, DBNull.Value, typeof(decimal));
            param[18] = gb.CreateSPParameter("@NamaNasabah", ParameterDirection.Input, SqlDbType.NVarChar, 80, DBNull.Value, typeof(string));
            param[19] = gb.CreateSPParameter("@NotelponNasabah", ParameterDirection.Input, SqlDbType.NVarChar, 30, DBNull.Value, typeof(string));
            param[20] = gb.CreateSPParameter("@nipnopen", ParameterDirection.Input, SqlDbType.VarChar, 50, DBNull.Value, typeof(string));
            param[21] = gb.CreateSPParameter("@KodenikAO", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[22] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            param[23] = gb.CreateSPParameter("@IdKTP", ParameterDirection.Input, SqlDbType.VarChar, 30, DBNull.Value, typeof(string));
            param[24] = gb.CreateSPParameter("@id", ParameterDirection.Input, SqlDbType.VarChar, 30, idPengajuan, typeof(string));
            param[25] = gb.CreateSPParameter(
             "@NotelponAo",
             ParameterDirection.Input,
             SqlDbType.Decimal,
             18,
             DBNull.Value,
             typeof(decimal)
         );

            ge.ListDataset = gb.GetDataJustOutPut("KP_Fronting", param, "constrmf");

            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:Alert('Approve Berhasil!','','top-right','success');", true);
                ResetToGridView();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                    "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString().Replace("'", "") + "');", true);
            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript",
                "javascript:SweetAlert('" + X.Message.Replace("'", "") + "');", true);
            gb.SaveErroLog(X.Message, Path.GetFileName(Request.Path), SessLoginID,
                Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }

    protected void btnBatalApprove_Click(object sender, EventArgs e)
    {
        ResetToGridView();
    }

    private void ResetToGridView()
    {
        hdnMode.Value = "ADD";
        hdnIdApprove.Value = "";
        fuKTP.Visible = true;
        btnSimpanPengajuan.Visible = true;
        btnConfirmApprove.Visible = false;
        btnBatalApprove.Visible = false;
        btnConfirmEdit.Visible = false; 
        btnBatalEdit.Visible = false;
        SetPengajuanFieldsEnabled(true);

        Pnlsearch.Visible = false;
        Pnlfooter4.Visible = false;
        pnlHeader.Visible = true;
        PnlFront.Visible = true;
        BindGridEntity();
    }

    private void TampilkanPreviewKTP(string pathFileRelatif)
    {
        // Tidak ada file -> sembunyikan keduanya
        if (string.IsNullOrWhiteSpace(pathFileRelatif))
        {
            imgktp.Visible = false;
            imgktp.Style["display"] = "none";

            ScriptManager.RegisterStartupScript(this, this.GetType(), "HidePdfKtp_" + Guid.NewGuid(),
                "var pdf=document.getElementById('pdfKtp'); if(pdf){pdf.style.display='none'; pdf.src='';}",
                true);
            return;
        }

        string ekstensi = Path.GetExtension(pathFileRelatif).ToLower();

        if (ekstensi == ".pdf")
        {
            // Mode PDF -> sembunyikan image, tampilkan iframe via JS
            imgktp.Visible = false;
            imgktp.Style["display"] = "none";

            string urlAman = pathFileRelatif.Replace("'", "\\'");

            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowPdfKtp_" + Guid.NewGuid(),
                "var pdf=document.getElementById('pdfKtp'); if(pdf){pdf.src='" + urlAman + "'; pdf.style.display='block';}",
                true);
        }
        else
        {
            // Mode Image (jpg/jpeg/png) -> tampilkan asp:Image, sembunyikan iframe
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HidePdfKtp2_" + Guid.NewGuid(),
                "var pdf=document.getElementById('pdfKtp'); if(pdf){pdf.style.display='none'; pdf.src='';}",
                true);

            imgktp.ImageUrl = pathFileRelatif;
            imgktp.Visible = true;
            imgktp.Style["display"] = "block";
        }
    }

    protected void btndelete_click(object sender, EventArgs e)
    {
        // TODO: belum dipakai di alur baru ini (dulu untuk hapus data hasil klik SET di grid).
        // Silakan isi nanti jika tombol Delete akan diaktifkan kembali di tempat lain.
    }
    protected void btnBack_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsoluteUri);
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(
        this,
        this.GetType(),
        "redirect",
        "window.location.href='FrontingPengajuan.aspx';",
        true
    );

    }
    protected string btnreload()
    {
        return Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty, true);
    }

}