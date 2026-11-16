using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Kresun_View_CetakPK : System.Web.UI.Page
{
    Global gb = new DefaultClass.Global();
    GlobalEntities ge = new GlobalEntities();
    string noRekening = "", plafon = "", tgljt = "", namahari = "", today = "", tglDrop = "", tglJatuhTempo = "", noNasabah = "";
    DateTime tgl_realisasi, tgl_jt;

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

    private class CetakAction
    {
        public Action<object, GridViewCommandEventArgs, string, string> Handler { get; set; }
        public string ReportPath { get; set; }
        public string CategoryPk { get; set; }
    }

    private Dictionary<string, CetakAction> _cetakActions;

	protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		try
		{
			_cetakActions = new Dictionary<string, CetakAction>();

			if (e.CommandName != "printPreview")
				return;

			// ============================================================
			// 1. VALIDASI INDEX GRIDVIEW
			// ============================================================

			int rowIndex;

			if (!int.TryParse(Convert.ToString(e.CommandArgument), out rowIndex))
			{
				ShowSweetAlert("Index data tidak valid.");
				return;
			}

			if (rowIndex < 0 || rowIndex >= GRData.Rows.Count)
			{
				ShowSweetAlert("Data yang dipilih tidak ditemukan.");
				return;
			}

			GridViewRow selectedRow = GRData.Rows[rowIndex];

			// ============================================================
			// 2. AMBIL DATA DARI GRID
			// ============================================================

			Label lblProduk = selectedRow.FindControl("lblProduk") as Label;
			Label lblSumberDana = selectedRow.FindControl("lblSumberDana") as Label;
			Label lblNoRekening = selectedRow.FindControl("lblnorekening") as Label;
			Label lblNoNasabah = selectedRow.FindControl("lblnonasabah") as Label;

			if (lblProduk == null ||
				lblSumberDana == null ||
				lblNoRekening == null ||
				lblNoNasabah == null)
			{
				ShowSweetAlert("Data pada baris yang dipilih tidak lengkap.");
				return;
			}

			string produk = lblProduk.Text.Trim();
			string sumberdana = lblSumberDana.Text.Trim();
			string norekening = lblNoRekening.Text.Trim();
			string noNasabah = lblNoNasabah.Text.Trim();

			// ============================================================
			// 3. VALIDASI NO NASABAH
			// ============================================================

			if (string.IsNullOrEmpty(noNasabah))
			{
				ShowSweetAlert("Nomor nasabah tidak ditemukan.");
				return;
			}

			if (noNasabah.Length < 3)
			{
				ShowSweetAlert("Format nomor nasabah tidak valid.");
				return;
			}

			if (string.IsNullOrEmpty(SessBranchID))
			{
				ShowSweetAlert("Session kantor cabang tidak ditemukan.");
				return;
			}

			if (noNasabah.Substring(0, 3) != SessBranchID)
			{
				ShowSweetAlert("Kantor bayar tidak sesuai!");
				return;
			}

			// ============================================================
			// 4. TENTUKAN FORM
			// ============================================================

			int form = produk != "5" ? 1 : 2;

			// ============================================================
			// 5. GET MAPPING REPORT
			// ============================================================

			DefaultClass.Global.SqlHelper[] prm =
				new DefaultClass.Global.SqlHelper[2];

			prm[0] = gb.CreateSPParameter(
				"@form",
				ParameterDirection.Input,
				SqlDbType.Int,
				2,
				form,
				typeof(int)
			);

			prm[1] = gb.CreateSPParameter(
				"@KodeBank",
				ParameterDirection.Input,
				SqlDbType.VarChar,
				4,
				sumberdana,
				typeof(string)
			);

			ge.ListDataset = gb.GetDataJustOutPut(
				"KP_GET_MAPPING_CETAKAN_PK",
				prm,
				"constrmf"
			);

			if (ge.ListDataset == null ||
				ge.ListDataset.Tables.Count == 0)
			{
				ShowSweetAlert("Mapping cetakan tidak ditemukan.");
				return;
			}

			if (ge.ListDataset.Tables[0].Rows.Count == 0)
			{
				ShowSweetAlert("Mapping cetakan tidak ditemukan.");
				return;
			}

			DataRow mappingRow = ge.ListDataset.Tables[0].Rows[0];

			if (!ge.ListDataset.Tables[0].Columns.Contains("ReportPath") ||
				!ge.ListDataset.Tables[0].Columns.Contains("CategoryPK"))
			{
				ShowSweetAlert("Mapping cetakan tidak memiliki ReportPath atau CategoryPK.");
				return;
			}

			string reportPath = Convert.ToString(mappingRow["ReportPath"]);
			string kategoriPk = Convert.ToString(mappingRow["CategoryPK"]);

			if (string.IsNullOrWhiteSpace(reportPath))
			{
				ShowSweetAlert("Report path tidak ditemukan.");
				return;
			}

			// ============================================================
			// 6. PANGGIL SP DATA CETAK
			// ============================================================

			var paramList = new List<DefaultClass.Global.SqlHelper>
			{
				gb.CreateSPParameter(
					"@action",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					50,
					"action",
					typeof(string)
				),

				gb.CreateSPParameter(
					"@no_nasabah",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					50,
					noNasabah,
					typeof(string)
				),

				gb.CreateSPParameter(
					"@kode_cabang",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					20,
					SessBranchID,
					typeof(string)
				),

				gb.CreateSPParameter(
					"@kode_bank",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					5,
					sumberdana,
					typeof(string)
				),

				gb.CreateSPParameter(
					"@kategori_pk",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					50,
					kategoriPk,
					typeof(string)
				),

				gb.CreateSPParameter(
					"@no_rekening",
					ParameterDirection.Input,
					SqlDbType.VarChar,
					50,
					norekening,
					typeof(string)
				)
			};

			DataSet dsCetak = gb.GetDataJustOutPut(
				"KP_CETAK_PERJANJIAN_KREDIT",
				paramList.ToArray(),
				"constrmf"
			);

			// ============================================================
			// 7. VALIDASI DATASET HASIL SP
			// ============================================================

			if (dsCetak == null)
			{
				ShowSweetAlert("Data cetakan tidak ditemukan.");
				return;
			}

			if (dsCetak.Tables.Count == 0)
			{
				ShowSweetAlert("Data cetakan tidak memiliki result table.");
				return;
			}

			DataTable dt = dsCetak.Tables[0];

			if (dt == null || dt.Rows.Count == 0)
			{
				ShowSweetAlert("Data cetakan tidak ditemukan.");
				return;
			}

			DataRow row = dt.Rows[0];

			// ============================================================
			// 8. LOAD CRYSTAL REPORT
			// ============================================================

			using (ReportDocument rprt = new ReportDocument())
			{
				string fullReportPath = Server.MapPath(reportPath);

				if (string.IsNullOrWhiteSpace(fullReportPath))
				{
					ShowSweetAlert("Report path tidak valid.");
					return;
				}

				if (!System.IO.File.Exists(fullReportPath))
				{
					ShowSweetAlert(
						"File report tidak ditemukan: " +
						reportPath
					);

					return;
				}

				rprt.Load(fullReportPath);

				rprt.SetDataSource(dt);

				// ========================================================
				// 9. SET PARAMETER CRYSTAL
				//    HANYA JIKA PARAMETER MEMANG ADA
				// ========================================================

				SetCrystalParameter(
					rprt,
					"@no_nasabah",
					noNasabah
				);

				SetCrystalParameter(
					rprt,
					"@no_rekening",
					norekening
				);

				SetCrystalParameter(
					rprt,
					"@Kodecabang",
					SessBranchID
				);

				// ========================================================
				// DATA DARI SP
				// ========================================================

				if (dt.Columns.Contains("nama_nasabah"))
				{
					SetCrystalParameter(
						rprt,
						"@nama_nasabah",
						row["nama_nasabah"]
					);
				}

				if (dt.Columns.Contains("no_spk"))
				{
					SetCrystalParameter(
						rprt,
						"@no_pk",
						row["no_spk"]
					);
				}

				if (dt.Columns.Contains("tgl_drop"))
				{
					SetCrystalParameter(
						rprt,
						"@tgl_drop",
						row["tgl_drop"]
					);

					SetCrystalParameter(
						rprt,
						"tglDrop",
						row["tgl_drop"]
					);
				}

				if (dt.Columns.Contains("tgl_due"))
				{
					SetCrystalParameter(
						rprt,
						"@tgl_due",
						row["tgl_due"]
					);
				}

				if (dt.Columns.Contains("jangka"))
				{
					SetCrystalParameter(
						rprt,
						"@jangka",
						row["jangka"]
					);

					SetCrystalParameter(
						rprt,
						"hari",
						row["jangka"]
					);

					SetCrystalParameter(
						rprt,
						"terbilangjangka",
						Terbilang(row["jangka"])
					);
				}

				if (dt.Columns.Contains("plafon"))
				{
					SetCrystalParameter(
						rprt,
						"@plafon",
						row["plafon"]
					);

					SetCrystalParameter(
						rprt,
						"terbilangplafon",
						Terbilang(row["plafon"])
					);
				}

				if (dt.Columns.Contains("denda"))
				{
					SetCrystalParameter(
						rprt,
						"@denda",
						row["denda"]
					);

					SetCrystalParameter(
						rprt,
						"terbilangdenda",
						Terbilang(row["denda"])
					);
				}

				// ========================================================
				// PARAMETER YANG BELUM ADA DI SP
				// ========================================================

				SetCrystalParameter(
					rprt,
					"@meterai",
					0
				);

				SetCrystalParameter(
					rprt,
					"@nm_pnjmn",
					""
				);

				SetCrystalParameter(
					rprt,
					"@kol",
					""
				);

				SetCrystalParameter(
					rprt,
					"@usrupd",
					""
				);

				SetCrystalParameter(
					rprt,
					"@noHp_penjamin",
					""
				);

				SetCrystalParameter(
					rprt,
					"@AlasanTolak",
					""
				);

				SetCrystalParameter(
					rprt,
					"@STATE",
					""
				);

				// ========================================================
				// TERBILANG LAINNYA
				// ========================================================

				if (dt.Columns.Contains("bunga"))
				{
					SetCrystalParameter(
						rprt,
						"terbilangbunga",
						Terbilang(row["bunga"])
					);
				}

				if (dt.Columns.Contains("biaya_provisi"))
				{
					SetCrystalParameter(
						rprt,
						"terbilangprovisi",
						Terbilang(row["biaya_provisi"])
					);
				}

				if (dt.Columns.Contains("asuransi"))
				{
					SetCrystalParameter(
						rprt,
						"terbilangasuransi",
						Terbilang(row["asuransi"])
					);
				}

				if (dt.Columns.Contains("angsuran_bulanan"))
				{
					SetCrystalParameter(
						rprt,
						"terbilangangsuran",
						Terbilang(row["angsuran_bulanan"])
					);
				}

				// ========================================================
				// 10. EXPORT
				// ========================================================

				ReportHelper.ExportPdfInline(
					rprt,
					"pdf",
					Response
				);
			}
		}
		catch (Exception ex)
		{
			string message = ex.Message;

			if (ex.InnerException != null)
			{
				message += " | " + ex.InnerException.Message;
			}

			ShowSweetAlert(message);
		}
	}
	
	private string Terbilang(object value)
	{
		if (value == null || value == DBNull.Value)
			return "";

		decimal angka;

		if (!decimal.TryParse(
			value.ToString(),
			System.Globalization.NumberStyles.Any,
			System.Globalization.CultureInfo.InvariantCulture,
			out angka))
		{
			return value.ToString();
		}

		angka = Math.Abs(angka);

		string hasil = TerbilangDecimal(angka);

		if (value.ToString().StartsWith("-"))
			hasil = "Minus " + hasil;

		return hasil.Trim();
	}

	private string TerbilangDecimal(decimal angka)
	{
		string[] bilangan =
		{
			"",
			"Satu",
			"Dua",
			"Tiga",
			"Empat",
			"Lima",
			"Enam",
			"Tujuh",
			"Delapan",
			"Sembilan",
			"Sepuluh",
			"Sebelas"
		};

		if (angka < 12)
			return bilangan[(int)angka];

		if (angka < 20)
			return TerbilangDecimal(angka - 10) + " Belas";

		if (angka < 100)
			return TerbilangDecimal(Math.Floor(angka / 10))
				+ " Puluh "
				+ TerbilangDecimal(angka % 10);

		if (angka < 200)
			return "Seratus " + TerbilangDecimal(angka - 100);

		if (angka < 1000)
			return TerbilangDecimal(Math.Floor(angka / 100))
				+ " Ratus "
				+ TerbilangDecimal(angka % 100);

		if (angka < 2000)
			return "Seribu " + TerbilangDecimal(angka - 1000);

		if (angka < 1000000)
			return TerbilangDecimal(Math.Floor(angka / 1000))
				+ " Ribu "
				+ TerbilangDecimal(angka % 1000);

		if (angka < 1000000000)
			return TerbilangDecimal(Math.Floor(angka / 1000000))
				+ " Juta "
				+ TerbilangDecimal(angka % 1000000);

		if (angka < 1000000000000)
			return TerbilangDecimal(Math.Floor(angka / 1000000000))
				+ " Miliar "
				+ TerbilangDecimal(angka % 1000000000);

		return TerbilangDecimal(Math.Floor(angka / 1000000000000))
			+ " Triliun "
			+ TerbilangDecimal(angka % 1000000000000);
	}

	private void SetCrystalParameter(
		ReportDocument report,
		string parameterName,
		object value)
	{
		try
		{
			if (report == null)
				return;

			if (string.IsNullOrWhiteSpace(parameterName))
				return;

			foreach (
				CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinition parameter
				in report.DataDefinition.ParameterFields)
			{
				if (string.Equals(
					parameter.Name,
					parameterName,
					StringComparison.OrdinalIgnoreCase))
				{
					report.SetParameterValue(
						parameterName,
						value ?? ""
					);

					return;
				}
			}

			// Parameter tidak ada -> jangan panggil SetParameterValue
			// agar tidak terkena DISP_E_BADINDEX.
		}
		catch (Exception ex)
		{
			throw new Exception(
				"Gagal mengisi parameter Crystal '" +
				parameterName +
				"': " +
				ex.Message,
				ex
			);
		}
	}
	
	private void ShowSweetAlert(string message)
	{
		string safeMessage = (message ?? "")
			.Replace("\\", "\\\\")
			.Replace("'", "\\'")
			.Replace("\r", "")
			.Replace("\n", "\\n");

		ScriptManager.RegisterStartupScript(
			this,
			this.GetType(),
			Guid.NewGuid().ToString(),
			"SweetAlert('" + safeMessage + "');",
			true
		);
	}

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindGridEntity();
        }

        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.GRData);

        Page.Form.Attributes.Add("enctype", "multipart/form-data");
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("CetakPK.aspx");
    }

    public void BindGridEntity()
    {
        try
        {
            DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[2];
            var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTVIEWAPPROVAL", typeof(string));
            var[1] = gb.CreateSPParameter("@Kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("KP_VIEWCETAKAN", var, "constrmf");
            ge.ListDataset.Tables[0].DefaultView.Sort = "tgl_drop desc";

            GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
            GRData.DataBind();
            GRData_Draw_DataTable();
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }

    }

    private void GRData_Draw_DataTable()
    {
        GRData.UseAccessibleHeader = true;
        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
    }

 /*   protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string kodeBank = e.CommandName.Trim();
            if (_cetakActions.ContainsKey(kodeBank))
            {
                var action = _cetakActions[kodeBank];
                string reportPath = Server.MapPath(action.ReportPath);

                if (!System.IO.File.Exists(reportPath))
                    throw new FileNotFoundException("Report file not found", reportPath);

                action.Handler(sender, e, reportPath, action.CategoryPk);
            }
            else
            {
                throw new NotImplementedException("Belum ada handler untuk kode: " + kodeBank);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message + "');", true);
            GRData_Draw_DataTable();
        }
    }
*/
    private void CetakPerjanjianKredit_Generic(object sender, GridViewCommandEventArgs e, string reportPath, string kategoriPk)
    {
        CetakPerjanjianKredit(
            e,
            reportPath,
            action: kategoriPk + "_PREVIEW",
            kategoriPk: kategoriPk,
            exportFileName: kategoriPk + "_" + e.CommandName,
            includeNoRekening: true
        );
    }

    private void CetakPerjanjianKredit(
        GridViewCommandEventArgs e,
        string reportPath,
        string action,
        string kategoriPk,
        string exportFileName,
        bool includeNoRekening = false
    )
    {
        string kodeBank = e.CommandName;
        string noRekening = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnorekening")).Text;
        string noNasabah = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;

        using (ReportDocument rprt = new ReportDocument())
        {
            if (noNasabah.Substring(0, 3) == SessBranchID)
            {
                var paramList = new List<DefaultClass.Global.SqlHelper>
                {
                    gb.CreateSPParameter("@action", ParameterDirection.Input, SqlDbType.VarChar, 50, action, typeof(string)),
                    gb.CreateSPParameter("@no_nasabah", ParameterDirection.Input, SqlDbType.VarChar, 50, noNasabah, typeof(string)),
                    gb.CreateSPParameter("@kode_cabang", ParameterDirection.Input, SqlDbType.VarChar, 20, SessBranchID, typeof(string)),
                    gb.CreateSPParameter("@kode_bank", ParameterDirection.Input, SqlDbType.VarChar, 5, kodeBank, typeof(string)),
                    gb.CreateSPParameter("@kategori_pk", ParameterDirection.Input, SqlDbType.VarChar, 50, kategoriPk, typeof(string))
                };

                if (includeNoRekening)
                {
                    paramList.Add(gb.CreateSPParameter("@no_rekening", ParameterDirection.Input, SqlDbType.VarChar, 50, noRekening, typeof(string)));
                }

                ge.ListDataTable = gb.GetDataJustOutPut("KP_CETAK_PERJANJIAN_KREDIT", paramList.ToArray(), "constrmf").Tables[0];

                rprt.Load(reportPath);
                rprt.SetDataSource(ge.ListDataTable);

                // Export ke stream
                ReportHelper.ExportPdfInline(rprt, exportFileName, Response);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Kantor bayar tidak sesuai!');", true);
            }

            rprt.Close();
            //rprt.Dispose();
        }
    }

    private void CetakPerjanjianKredit_Umum(object sender, GridViewCommandEventArgs e, string reportPath, string kategoriPk)
    {

        ReportDocument rprt = new ReportDocument();

        noRekening = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnorekening")).Text;
        plafon = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblplafon")).Text.Replace(".", "");
        tgljt = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltgljatuhtempo")).Text;
        noNasabah = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text;

        if (noNasabah.Substring(0, 3) == SessBranchID)
        {
            ge.ListDataset = gb.GetDataFunction("dbo.GetDayName()", "constrmf");

            namahari = ge.ListDataset.Tables[0].Rows[0]["hari"].ToString();
            today = ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString();

            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];
            var1[0] = gb.CreateSPParameter("@no_rekening", ParameterDirection.Input, SqlDbType.VarChar, 30, noRekening, typeof(string));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CETAKPKKRESUN", typeof(string));

            ge.ListDataTable = gb.GetDataJustOutPut("KP_VIEWCETAKAN", var1, "constrmf").Tables[0];

            rprt.Load(reportPath);

            rprt.SetDataSource(ge.ListDataTable);

            tgl_realisasi = DateTime.Parse(ge.ListDataTable.Rows[0]["tgl_drop"].ToString());
            tglDrop = tgl_realisasi.ToString("dd/MM/yyyy");

            tgl_jt = DateTime.Parse(ge.ListDataTable.Rows[0]["tgl_due"].ToString());
            tglJatuhTempo = tgl_realisasi.ToString("dd/MM/yyyy");

            rprt.SetParameterValue("hari", namahari);
            rprt.SetParameterValue("terbilangplafon", gb.Terbilang(decimal.Parse(plafon)));
            rprt.SetParameterValue("terbilangbunga", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][3].ToString())));
            rprt.SetParameterValue("terbilangprovisi", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][18].ToString())));
            rprt.SetParameterValue("terbilangasuransi", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][19].ToString())));
            rprt.SetParameterValue("terbilangjangka", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][4].ToString())));
            rprt.SetParameterValue("terbilangangsuran", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][7].ToString())));
            rprt.SetParameterValue("terbilangdenda", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][9].ToString())));

            Response.ClearContent();
            Response.ClearHeaders();

            Response.ContentType = "application/pdf";
            rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");

            Response.End();

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('No. Rekening tidak terdapat di cabang anda!');", true);
            GRData_Draw_DataTable();
        }
    }
}