using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DefaultClass;
using EntitiesClass;

public partial class Kresun_View_CetakSK : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindGridEntity();
        }

        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.btnSimpan);

        Page.Form.Attributes.Add("enctype", "multipart/form-data");
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("CetakSK.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("CetakSK.aspx");
    }

    public void BindGridEntity()
    {

        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[2];
        var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTVIEWAPPROVALNEW", typeof(string));
        var[1] = gb.CreateSPParameter("@Kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));


        ge.ListDataset = gb.GetDataJustOutPut("KP_VIEWCETAKAN", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "no_rekening desc";


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

    }
    protected void GRData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        HDRekening.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnorekening")).Text;
        HDPlafon.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblplafon")).Text.Replace(".", "");
        HDNasabah.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnonasabah")).Text.Replace(".", "");
        HDNamaKantorBayar.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnamakantorbayar")).Text;
        HDInstansi.Value = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblinstansi")).Text;

        pnladd.Visible = true;
        PnlFront.Visible = false;

    }

    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        ReportDocument rprt = new ReportDocument();
        try
        {


            if (HDNasabah.Value.Substring(0, 3) == SessBranchID)
            {
                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];
                var1[0] = gb.CreateSPParameter("@no_rekening", ParameterDirection.Input, SqlDbType.VarChar, 20, HDRekening.Value, typeof(string));
                //var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CETAKSKPEMBIAYAANSENDIRI", typeof(string));
                var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "CETAKSKPEMBIAYAANSENDIRINEW", typeof(string));

                ge.ListDataTable = gb.GetDataJustOutPut("KP_VIEWCETAKAN", var1, "constrmf").Tables[0];


                if (HDNamaKantorBayar.Value == "Capital")
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiri.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "Bukopin" && HDInstansi.Value == "A") // Bukopin TASPEN
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriBukopinTaspen.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "Bukopin" && HDInstansi.Value == "B") // Bukopin ASABRI
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriBukopinAsabri.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "MNC")
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriMNC.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "Mantap" && HDInstansi.Value == "A") //MANTAP TASPEN
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriBankMantapTaspen.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "Mantap" && HDInstansi.Value == "B") //MANTAP ASABRI
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriBankMantapAsabri.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "Pos")
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriPOS.rpt"));
                }
                else if (HDNamaKantorBayar.Value == "BRI")
                {
                    rprt.Load(Server.MapPath("~/Kresun/Report/SuratKuasaPembiayaanSendiriBRI.rpt"));
                }


                rprt.SetDataSource(ge.ListDataTable);


                rprt.SetParameterValue("terbilangplafon", gb.Terbilang(decimal.Parse(HDPlafon.Value)));
                rprt.SetParameterValue("terbilangangsuran", gb.Terbilang(decimal.Parse(ge.ListDataTable.Rows[0][12].ToString())));
                //rprt.SetParameterValue("nipbendahara", txtnipbendahara.Text);
                //rprt.SetParameterValue("namabendahara", txtbendahara.Text);
                //rprt.SetParameterValue("nipkabis", txtnipkabis.Text);
                //rprt.SetParameterValue("namakabis", txtkabis.Text);
                rprt.SetParameterValue("nipbendahara", "");
                rprt.SetParameterValue("namabendahara", "");
                rprt.SetParameterValue("nipkabis", "");
                rprt.SetParameterValue("namakabis", "");

                Response.ClearContent();
                Response.ClearHeaders();

                Response.ContentType = "application/pdf";
                rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");


                Response.End();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('No. Rekening tidak terdapat di cabang anda!');", true);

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
                rprt.Dispose();
                rprt.Close();
            }
        }
    }
}