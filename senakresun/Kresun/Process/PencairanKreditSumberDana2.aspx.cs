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
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Spreadsheet;



public partial class AR_Process_PencairanKreditSumberDana2: System.Web.UI.Page
{
    String nosebelumnya = "", updateno = "", CRno_rekening = "", STATE = "", kdpersh = "", format_no_pk = "",
             formatnumber = "", formatpknumber = "", formatnumberbukti = "", nopksebelumnya = "", CRno_pk = "", updatepkno = "", pokok = "", bunga = "",
             typetrn = "", keterangantrn = "", no_bukti_sebelumnya = "", NoBuktiNew = "", DebitGL = "", KreditGL1 = "", KreditGL2 = "",
             KodeJurnal = "", KreditGL3 = "", KreditGL4 = "", kodebank = "";
    double ttlbunga = 0, sisapk = 0, ttlpokok = 0, pokokbunga = 0, ttlkeluarcl = 0;
    int counter_no_rekening = 0, i = 0, x = 0;

    long no_pk_sekarang = 0, no_pk = 0, nosekarang = 0, no_rekening = 0, no_bukti_sekarang = 0, no_bukti = 0;

    Global gb = new DefaultClass.Global();
    GlobalEntities ge = new GlobalEntities();

    Global gbx = new DefaultClass.Global();
    GlobalEntities gex = new GlobalEntities();
    DataTable dtBayar = new DataTable("TransactionBayar");
    DateTime tgl_libur, tgl_realisasi, tgldrop;
    int blnadd = 0;
    string statusclosing, statusposting;
    string form = "R5";
    string kodesumber = "CL";
    string KodeKonter = "CL01";
    public string nobuktidb;
    double angsuranperbulan = 0;
    string nonasabah = "", agama = "", usia = "", namafileJaminan = "", fotopathJaminan = "";
    public string fotopathktp = "", tanggal = "", fotopathnpwp = "", fotopathKK = "";

    string fotopathKTP1 = "",
       fotopathKTP2 = "", fotopathKTP3 = "", fotopathKTP4 = "", fotopathKTP5 = "";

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



    protected void txtdate_TextChanged(object sender, System.EventArgs e)
    {
        DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[4];
        varT[0] = gb.CreateSPParameter("@Anydate", ParameterDirection.Input, SqlDbType.SmallDateTime, 40, txttgltrn.Text, typeof(DateTime));
        varT[1] = gb.CreateSPParameter("@module", ParameterDirection.Input, SqlDbType.VarChar, 40, "GL", typeof(string));
        varT[2] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
        varT[3] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(String));
        ge.ListDataset = gb.GetDataJustOutPut("MccCheckTglTrn", varT, "constrmf");

        string xstatus = ge.ListDataset.Tables[0].Rows[0]["status"].ToString();
        DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());
        if (xstatus == "1")
        {

            txttgltrn.Text = xtanggal.ToString("dd-MM-yyyy");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Date diluar fiskal Bulan ini!,Cek tanggal');", true);
            //txttgljthtmp.Text = txttgltrn.Text;
        }
       else
        {

            txttgltrn.Text = DateTime.Parse(txttgltrn.Text).ToString("dd-MM-yyyy"); 
        }
        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

        //txttgljthtmp.Text = txttgltrn.Text;
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        blnadd = 0;
        pnlHeader.Visible = false;
        PnlFront1.Visible = false;



        txtnobukti.Text = "";
        PnlFront.Visible = true;


        Pnlfooter4.Visible = true;
        btnCancel.Visible = true;
        btnSimpan.Visible = true;
        btndelete.Visible = false;
        txtnobukti.Text = "";
        ddlkantorbayar2.SelectedValue = "";
        ddlstatus_SelectedIndexChanged(sender, e);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            InsertCombo();
           
         
            //BindGridEntity();
          
            CultureName = CultureInfo.CurrentCulture.TextInfo.CultureName;
            CultureName = "id-ID";

            //txttglrealisasi.Attributes["min"] = DateTime.Now.ToString("yyyy-MM-dd");
            //get tanggal server

         


            DefaultClass.Global.SqlHelper[] varT = new DefaultClass.Global.SqlHelper[1];
            varT[0] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
            ge.ListDataset = gb.GetDataJustOutPut("gettglsekarangX", varT, "constrmf");
            DateTime xtanggal = DateTime.Parse(ge.ListDataset.Tables[0].Rows[0]["tanggal"].ToString());
            txttgltrn.Text = xtanggal.ToString("dd-MM-yyyy");
            
            txttgltransfer.Text = xtanggal.ToString("dd-MM-yyyy");

            BindGridEntityx();

        }
        Page.Form.Attributes.Add("enctype", "multipart/form-data");

      

    }

    //protected void ddlbycad_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    if (ddlbycad.SelectedValue == "1")
    //    {
    //        txtkalicadangan.Text = "1";
    //        txtkalicadangan.Enabled = true;
    //        txtkalicadangan_TextChanged(sender, e);

    //    }
    //    else if (ddlbycad.SelectedValue == "0")
    //    {
    //        txtkalicadangan.Enabled = false;
    //        TextBox3.Text = "0";
    //        txtkalicadangan.Text = "0";
    //        txtkalicadangan_TextChanged(sender, e);
    //    }
    //    else if (ddlbycad.SelectedValue == "2")
    //    {
    //        txtkalicadangan.Text = "1";
    //        txtkalicadangan.Enabled = true;
    //        txtkalicadangan_TextChanged(sender, e);

    //    }

    //}
        public void BindGridEntity()
    {


        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[7];
        x[0] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        x[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        x[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "VIEWVERIFIKASISD2", typeof(string));
        x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        x[4] = gb.CreateSPParameter("@inisial", ParameterDirection.Input, SqlDbType.VarChar, 4, '6', typeof(string));
        x[5] = gb.CreateSPParameter("@tolak", ParameterDirection.Input, SqlDbType.Int, 0, 0, typeof(int));
        x[6] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumberdana2.SelectedValue, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_SD_Multi_Drop", x, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "idpermohonan desc";



        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

    }


    
    protected void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
    {


        //Session.Contents.Add("Statusses", ddlstatus.SelectedValue);

        BindGridEntity();
       
       


    }



    //protected void ddlbiayaanggota_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    //var keteranganJaminan = txtketeranganJaminan.Text;
    //    //var kondisiJaminan = txtkondisiJaminan.Text;
    //    //decimal taksasi = 0;
    //    //taksasi =  decimal.Parse(txttaksasi.Text);

    //    if (ddlbiayaanggota.SelectedValue == "0")
    //    {
    //        if (decimal.Parse(txtsimpok.Text) == 0 )
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Anggota tidak boleh Simpanan Pokok 0');", true);
    //            ddlbiayaanggota.SelectedValue = "1";
    //            LblAnggota.Text = string.Format("{0:N2}", decimal.Parse("20000"));
    //        }
    //        else
    //        {
    //            LblAnggota.Text = string.Format("{0:N2}", decimal.Parse(""));
    //        }                  

    //    }
    //    else if (ddlbiayaanggota.SelectedValue == "1")
    //    {
    //        LblAnggota.Text = string.Format("{0:N2}", decimal.Parse("20000"));
    //    }
    //    else if (ddlbiayaanggota.SelectedValue == "2")
    //    {

    //            LblAnggota.Text = string.Format("{0:N2}", decimal.Parse("0"));


    //    }




    //}


    //protected void ddluangmuka_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    //var keteranganJaminan = txtketeranganJaminan.Text;
    //    //var kondisiJaminan = txtkondisiJaminan.Text;
    //    //decimal taksasi = 0;
    //    //taksasi =  decimal.Parse(txttaksasi.Text);

    //    if (ddluangmuka.SelectedIndex == 0)
    //    {
    //        txtkaliuangmuka.Text = "0";
    //        txtuangmuka.Text = "0";
    //        txtkaliuangmuka.Enabled = false;
    //        //txtpokokuangmuka.Text = string.Format("{0:N2}", decimal.Parse(txtangsuranperbulan.Text));

    //    }
    //    else if (ddluangmuka.SelectedIndex == 1)
    //    {
    //        txtkaliuangmuka.Enabled = true;
    //        txtkaliuangmuka.Text = "1";
    //        //txtpokokuangmuka.Text = string.Format("{0:N2}", decimal.Parse(txtangsuranperbulan.Text));
    //        //txtuangmuka.Text = string.Format("{0:N2}", decimal.Parse(txtkaliuangmuka.Text) * decimal.Parse(txtangsuranperbulan.Text)); 



    //    }

    //    //txtketeranganJaminan.Text = keteranganJaminan;
    //    //txtkondisiJaminan.Text = kondisiJaminan;
    //    //txttaksasi.Text = string.Format("{0:N2}", taksasi);


    //}

    //protected void txtkaliuangmuka_TextChanged(object sender, EventArgs e)
    //{
    //    Decimal biayauangmuka = 0, totuangmuka = 0;
    //    //txtpokokuangmuka.Text= string.Format("{0:N2}", decimal.Parse(txtangsuranperbulan.Text));
    //    //biayauangmuka = decimal.Parse(txtkaliuangmuka.Text) * decimal.Parse(txtangsuranperbulan.Text);
    //    txtuangmuka.Text = string.Format("{0:N2}", biayauangmuka);

    //}

    protected string btnreload()
    {
        return Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty, true);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {

        
        pnlHeader.Visible = true;
        PnlFront1.Visible = true;

        btndelete.Visible = false;

        txtnobukti.Text = "";
        PnlFront.Visible = false;

       
        Pnlfooter4.Visible = false;
        BindGridEntityx();
        btnCancel.Visible = false;
        btnSimpan.Visible = false;
        btndelete.Visible = false;
        txtnobukti.Text = "";
        



    }

    protected string btnafterDelete()
    {
        
        return Page.ClientScript.GetPostBackEventReference(LinkButton1, string.Empty, true);
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("PencairanKreditSumberDana2.aspx");
        //ddlcabang.Focus();
    }


 





    public void InsertCombo()
    {
        

        //KODEBANK
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];
        var[0] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTCLMST", typeof(string));
        var[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_CHANNELLING_SD", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "KodeBank asc";


        ddlkantorbayar2.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        ddlkantorbayar2.DataTextField = "namabank";
        ddlkantorbayar2.DataValueField = "KodeBank";
        ddlkantorbayar2.DataBind();
        ddlkantorbayar2.Items.Insert(0, new ListItem("Pilih Data", ""));

        ddlkodebankfilter.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        ddlkodebankfilter.DataTextField = "namabank";
        ddlkodebankfilter.DataValueField = "KodeBank";
        ddlkodebankfilter.DataBind();
        ddlkodebankfilter.Items.Insert(0, new ListItem("Pilih Data", "ALL"));


        //// --- Combo Jenis Deviasi
        //ge.ListDataset = gb.GetDataFunction("dbo.GetJenisDeviasi()", "constrmf");

        //ge.ListDataset.Tables[0].DefaultView.Sort = "KodeJenis asc";

        //ddljenisdeviasi.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        //ddljenisdeviasi.DataTextField = "NamaJenis";
        //ddljenisdeviasi.DataValueField = "KodeJenis";
        //ddljenisdeviasi.DataBind();
        //ddljenisdeviasi.Items.Insert(0, new ListItem("Pilih Type", ""));

        // --- Combo Sumberdana
        ge.ListDataset = gb.GetDataFunction("dbo.getsumberdana()", "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "NamaBank asc";
        
        ddlsumberdana2.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        ddlsumberdana2.DataTextField = "NamaBank2";
        ddlsumberdana2.DataValueField = "KodeBank";
        ddlsumberdana2.DataBind();


        //ddlsumberdana2.Items.Insert(0, new ListItem("ALL", "ALL"));




 

        DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[4];
        var1[0] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var1[1] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var1[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTSUMDAN", typeof(string));
        var1[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_AR_Saldo_Transfer", var1, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "KodeBank asc";


        ddlsumdanfilter.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        ddlsumdanfilter.DataTextField = "namabank";
        ddlsumdanfilter.DataValueField = "KodeBank";
        ddlsumdanfilter.DataBind();
        ddlsumdanfilter.Items.Insert(0, new ListItem("Pilih Data", "ALL"));




     

    }
 
    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {

            if (string.IsNullOrEmpty(ddlkantorbayar2.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Mohon pilih kode bank terlebih dahulu');", true);
                return;
            }


            dtBayar.Columns.Clear();

            dtBayar.Columns.Add(new DataColumn("No", typeof(int)));
            dtBayar.Columns.Add(new DataColumn("no_rekening", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("no_register", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("tanggal", typeof(DateTime)));
            dtBayar.Columns.Add(new DataColumn("no_nasabah", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("nama_nasabah", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("kodecabang", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("jangka", typeof(int)));
            dtBayar.Columns.Add(new DataColumn("sisa", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("jumlahterima", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("plafon", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("sumberdana", typeof(string)));


            dtBayar.Rows.Clear();
            int xi = 0;

            for (int i = 0; i < GRData.Rows.Count; i++)
            {
                decimal xterima = decimal.Parse(((TextBox)GRData.Rows[i].FindControl("jmlterima")).Text);
                if (xterima > 0)
                {



                    DataRow dr1 = dtBayar.NewRow();
                    xi = xi + 1;


                    decimal xsisa = decimal.Parse(((Label)GRData.Rows[i].FindControl("lblsisa")).Text);
                    decimal xplafon = decimal.Parse(((Label)GRData.Rows[i].FindControl("lblterimabersihsumberdana")).Text);
                    int xjangka = int.Parse(((Label)GRData.Rows[i].FindControl("lbljangka")).Text);
                    DateTime Tanggal = DateTime.Parse(((Label)GRData.Rows[i].FindControl("lbltanggal")).Text);

                    dr1["No"] = xi;
                    dr1["kodecabang"] = ((Label)GRData.Rows[i].FindControl("lblkodecabang")).Text;
                    dr1["no_rekening"] = ((Label)GRData.Rows[i].FindControl("lblnorekening")).Text;
                    dr1["no_register"] = ((Label)GRData.Rows[i].FindControl("lblRegister")).Text;
                    dr1["sumberdana"] = "-";
                    dr1["tanggal"] = Tanggal;
                    dr1["no_nasabah"] = ((Label)GRData.Rows[i].FindControl("lblnonasabah")).Text;
                    dr1["nama_nasabah"] = ((Label)GRData.Rows[i].FindControl("lblnamanasabah")).Text;
                    dr1["jangka"] = xjangka;
                    dr1["plafon"] = xplafon;
                    dr1["jumlahterima"] = xterima;
                    dr1["sisa"] = xsisa;
                    dtBayar.Rows.Add(dr1);
                }
            }


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[13];


            Params[0] = gb.CreateSPParameter("@kantor_bayar", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumberdana2.SelectedValue, typeof(string));
            Params[1] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[3] = gb.CreateSPParameter("@KP_LIST_SUMBERDANA_PENCAIRAN", ParameterDirection.Input, SqlDbType.Structured, 0, dtBayar, typeof(DataTable));
            Params[4] = gb.CreateSPParameter("@Userlogin", ParameterDirection.Input, SqlDbType.VarChar, 10, SessLoginID, typeof(string));
            Params[5] = gb.CreateSPParameter("@bank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkantorbayar2.SelectedValue, typeof(string));
            Params[6] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            Params[7] = gb.CreateSPParameter("@JmlTerima", ParameterDirection.Input, SqlDbType.Decimal, 50, jmlterima.Text, typeof(decimal));
            Params[8] = gb.CreateSPParameter("@JmlTransaksi", ParameterDirection.Input, SqlDbType.Decimal, 50, txtJmlTransfer.Text, typeof(decimal));
            Params[9] = gb.CreateSPParameter("@JmlSelisih", ParameterDirection.Input, SqlDbType.Decimal, 50, txtSelisih.Text, typeof(decimal));
            Params[10] = gb.CreateSPParameter("@tgltransfer", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txttgltrn.Text, typeof(DateTime));
            Params[11] = gb.CreateSPParameter("@namabank", ParameterDirection.Input, SqlDbType.VarChar, 80, ddlkantorbayar2.SelectedItem.Text, typeof(string));
            Params[12] = gb.CreateSPParameter("@nobukti", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnobukti.Text, typeof(string));



            ge.ListDataset = gb.GetDataJustOutPut("KP_Trn_Kantor_Pencairan_delete_001", Params, "constrmf");
            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                btnSimpan.Visible = false;


                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AlertSuccess('Delete Done!','Data Has Been Delete','bottom-center','success','true');", true);

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }

    }

    protected void btnSimpan_Click(object sender, EventArgs e)
    {
        try
        {

            if(string.IsNullOrEmpty(ddlkantorbayar2.SelectedValue))
            {
                btnSimpan.Enabled = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Mohon pilih kode bank terlebih dahulu');", true);
               
                return;
            }


            dtBayar.Columns.Clear();

            dtBayar.Columns.Add(new DataColumn("No", typeof(int)));
            dtBayar.Columns.Add(new DataColumn("no_rekening", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("no_register", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("tanggal", typeof(DateTime)));
            dtBayar.Columns.Add(new DataColumn("no_nasabah", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("nama_nasabah", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("kodecabang", typeof(string)));
            dtBayar.Columns.Add(new DataColumn("jangka", typeof(int)));
            dtBayar.Columns.Add(new DataColumn("sisa", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("jumlahterima", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("plafon", typeof(decimal)));
            dtBayar.Columns.Add(new DataColumn("sumberdana", typeof(string)));


            dtBayar.Rows.Clear();
            int xi = 0;

            for (int i = 0; i < GRData.Rows.Count; i++)
            {
                decimal xterima = decimal.Parse(((TextBox)GRData.Rows[i].FindControl("jmlterima")).Text);
                if (xterima > 0)
                {



                    DataRow dr1 = dtBayar.NewRow();
                    xi = xi + 1;


                    decimal xsisa = decimal.Parse(((Label)GRData.Rows[i].FindControl("lblsisa")).Text);
                    decimal xplafon = decimal.Parse(((Label)GRData.Rows[i].FindControl("lblterimabersihsumberdana")).Text);
                    int xjangka = int.Parse(((Label)GRData.Rows[i].FindControl("lbljangka")).Text);
                    DateTime Tanggal = DateTime.Parse(((Label)GRData.Rows[i].FindControl("lbltanggal")).Text);

                    dr1["No"] = xi;
                    dr1["kodecabang"] = ((Label)GRData.Rows[i].FindControl("lblkodecabang")).Text;
                    dr1["no_rekening"] = ((Label)GRData.Rows[i].FindControl("lblnorekening")).Text;
                    dr1["no_register"] = ((Label)GRData.Rows[i].FindControl("lblRegister")).Text;
                    dr1["sumberdana"] = "-";
                    dr1["tanggal"] = Tanggal;
                    dr1["no_nasabah"] = ((Label)GRData.Rows[i].FindControl("lblnonasabah")).Text;
                    dr1["nama_nasabah"] = ((Label)GRData.Rows[i].FindControl("lblnamanasabah")).Text;
                    dr1["jangka"] = xjangka;
                    dr1["plafon"] = xplafon;
                    dr1["jumlahterima"] = xterima;
                    dr1["sisa"] = xsisa;
                    dtBayar.Rows.Add(dr1);
                }
            }


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[12];


            Params[0] = gb.CreateSPParameter("@kantor_bayar", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumberdana2.SelectedValue, typeof(string));
            Params[1] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[3] = gb.CreateSPParameter("@KP_LIST_SUMBERDANA_PENCAIRAN", ParameterDirection.Input, SqlDbType.Structured, 0, dtBayar, typeof(DataTable));
            Params[4] = gb.CreateSPParameter("@Userlogin", ParameterDirection.Input, SqlDbType.VarChar, 10, SessLoginID, typeof(string));
            Params[5] = gb.CreateSPParameter("@bank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkantorbayar2.SelectedValue, typeof(string));
            Params[6] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
            Params[7] = gb.CreateSPParameter("@JmlTerima", ParameterDirection.Input, SqlDbType.Decimal, 50, jmlterima.Text, typeof(decimal));
            Params[8] = gb.CreateSPParameter("@JmlTransaksi", ParameterDirection.Input, SqlDbType.Decimal, 50, txtJmlTransfer.Text, typeof(decimal));
            Params[9] = gb.CreateSPParameter("@JmlSelisih", ParameterDirection.Input, SqlDbType.Decimal, 50, txtSelisih.Text, typeof(decimal));
            Params[10] = gb.CreateSPParameter("@tgltransfer", ParameterDirection.Input, SqlDbType.SmallDateTime, 0, txttgltrn.Text, typeof(DateTime));
            Params[11] = gb.CreateSPParameter("@namabank", ParameterDirection.Input, SqlDbType.VarChar, 80, ddlkantorbayar2.SelectedItem.Text, typeof(string));
            


            ge.ListDataset = gb.GetDataJustOutPut("KP_Trn_Kantor_Pencairan_Save_001", Params, "constrmf");
            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {


                
                ddlkantorbayar2.SelectedValue = "";
                txtJmlTransfer.Text = "0";
                txtSelisih.Text = "0";
                jmlterima.Text = "0";
                blnadd = 0;
                BindGridEntityx();
                ddlstatus_SelectedIndexChanged(sender, e);
                Pnlfooter4.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:Alertback('Save Done!','Data Has Been Save','bottom-center','success','true');", true);


            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }               

    }

    public void BindGridEntityx()
    {
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[7];
        var[0] = gb.CreateSPParameter("@form", ParameterDirection.Input, SqlDbType.VarChar, 8, form, typeof(string));
        var[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
        var[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[5] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodebankfilter.SelectedValue, typeof(string));
        var[6] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumdanfilter.SelectedValue, typeof(string));

        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_SD_Multi_Drop", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "TglTrn desc";


        GRDatax.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRDatax.DataBind();

        GRDatax.UseAccessibleHeader = true;

        GRDatax.HeaderRow.TableSection = TableRowSection.TableHeader;


        

    }

    protected void GRDatax_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ReportDocument rprt = new ReportDocument();
        switch (e.CommandName)
        {

            case "SET":

                try

                {

                    PnlFront.Visible = false;
                    //pnladd.Visible = true;

                    pnlHeader.Visible = false;
                    blnadd = 1;
                    GRData.Enabled = false;



                    txtnobukti.Text = ((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    txttgltrn.Text = ((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltglTrn")).Text;
                    txttgltrn.Enabled = false;

                    ddlsumberdana2.SelectedValue = ((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkdsplr")).Text;
                    ddlsumberdana2.Enabled = false;

                    ddlkantorbayar2.SelectedValue = ((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkdbank")).Text;
                    ddlkantorbayar2.Enabled = false;


                    txtJmlTransfer.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbljumlahtransfer")).Text));
                    txtSelisih.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblselisih")).Text));
                    jmlterima.Text = string.Format("{0:N2}", decimal.Parse(((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblddlpembayaran")).Text));
                    txtJmlTransfer.Enabled = false;
                    txtSelisih.Enabled = false;
                    jmlterima.Enabled = false;

                    
                    btnSimpan.Visible = false;
                  
                    btnSimpan.Visible = false;

                    Pnlfooter4.Visible = true;
                    //HDNKodeCabang.Value = Txtkodecabang.Text;
                    //hdncustomer.Value = txtkodelgn.Text;
                    btnCancel.Visible = false;


                
                    pnlHeader.Visible = false;
                    PnlFront1.Visible = false;


                    PnlFront.Visible = true;


                    Pnlfooter4.Visible = true;
                  
                    btnCancel.Visible = true;
                   
                    btndelete.Visible = true;
                    btnSimpan.Visible = false;

                    PnlFront.Visible = true;

                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[4];
                    var1[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnobukti.Text, typeof(string));
                     var1[1] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 10,SessKdpersh, typeof(String));

                    var1[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECTTRANSAKSITRANFER", typeof(string));
                    var1[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_SD_Multi_Drop", var1, "constrmf");

                    ge.ListDataset.Tables[0].DefaultView.Sort = "NoBukti asc";


                    GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    GRData.DataBind();

                    GRData.UseAccessibleHeader = true;

                    GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

                  


                    DefaultClass.Global.SqlHelper[] ParamPosting = new DefaultClass.Global.SqlHelper[4];
                    ParamPosting[0] = gb.CreateSPParameter("@nobukti", ParameterDirection.Input, SqlDbType.VarChar, 30, txtnobukti.Text, typeof(string));
                    ParamPosting[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(String));
                    ParamPosting[2] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(String));
                    ParamPosting[3] = gb.CreateSPParameter("@State", ParameterDirection.Input, SqlDbType.VarChar, 50, "CHECKPOSTING", typeof(String));
                    ge.ListDataset = gb.GetDataJustOutPut("MccCheckCabang", ParamPosting, "constrmf");
                    string pubposting = ge.ListDataset.Tables[0].Rows[0]["status"].ToString();
                    if (pubposting == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Transaksi Tersebut Sudah Diposting!');", true);
                        btndelete.Visible = false;
                    }
                    else
                    {
                        btndelete.Visible = true;
                    }


                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                }

                catch (Exception X)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
                    gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

                }

                break;
            case "SETDEL":


                break;
            case "PDF":

                try
                {

                    string nobukti;
                    nobukti = ((Label)GRDatax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[6];
                    Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
                    Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "ReportJournal", typeof(string));
                    Paramsc[2] = gb.CreateSPParameter("@kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 50, "CL", typeof(string));
                    Paramsc[3] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    Paramsc[4] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    Paramsc[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_SD_Multi_Drop", Paramsc, "constrmf").Tables[0];

                    if (ge.ListDataTable.Rows.Count > 0)
                    {


                        rprt.Load(Server.MapPath("~/GL/Process/Report/GL.STD.RPT.010.rpt"));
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
            //case "PDF1":

            //    try
            //    {

            //        string nobukti,kodecabang;
            //        nobukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
            //        kodecabang = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblkodecabang")).Text;
            //        //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

            //        DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[6];
            //        Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
            //        Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "ReportJournal", typeof(string));
            //        Paramsc[2] = gb.CreateSPParameter("@kodesumber", ParameterDirection.Input, SqlDbType.VarChar, 50, kodesumber, typeof(string));
            //        Paramsc[3] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
            //        Paramsc[4] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, kodecabang, typeof(string));
            //        Paramsc[5] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            //        ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_AR_Saldo_Titipan", Paramsc, "constrmf").Tables[0];

            //        if (ge.ListDataTable.Rows.Count > 0)
            //        {


            //            rprt.Load(Server.MapPath("~/GL/Process/Report/GL.STD.RPT.010.rpt"));
            //            rprt.SetDataSource(ge.ListDataTable);
            //            Response.Buffer = false;
            //            // Clear the response content and headers
            //            Response.ClearContent();
            //            Response.ClearHeaders();
            //            Response.ContentType = "application/pdf";
            //            rprt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "ExportedFile");


            //        }


            //    }

            //    catch (Exception X)
            //    {

            //        if (X.Message != "Thread was being aborted.")
            //        {

            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            //        }
            //        else
            //        {
            //            rprt.Close();
            //            rprt.Dispose();
            //        }


            //    }

            //    break;
            case "SLIP":

                try
                {

                    string nobukti;
                    string typetrn;
                    nobukti = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;
                    typetrn = "B";

                    //hdnnourut.Text = ((Label)GRData.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnobukti")).Text;

                    DefaultClass.Global.SqlHelper[] Paramsc = new DefaultClass.Global.SqlHelper[5];
                    Paramsc[0] = gb.CreateSPParameter("@noBukti", ParameterDirection.Input, SqlDbType.VarChar, 50, nobukti, typeof(string));
                    Paramsc[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SLIPAR", typeof(string));
                    Paramsc[2] = gb.CreateSPParameter("@Kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 10, SessKdpersh, typeof(string));
                    Paramsc[3] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 10, SessBranchID, typeof(string));
                    //Paramsc[4] = gb.CreateSPParameter("@typetrn", ParameterDirection.Input, SqlDbType.VarChar, 10, typetrn, typeof(string));
                    Paramsc[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    ge.ListDataTable = gb.GetDataJustOutPut("dbo.CL_Trn_AR_Saldo_Titipan", Paramsc, "constrmf").Tables[0];

                    if (ge.ListDataTable.Rows.Count > 0)
                    {


                        rprt.Load(Server.MapPath("~/CL/Report/Report/CL/CashAR.rpt"));
                        rprt.SetDataSource(ge.ListDataTable);
                        if (typetrn == "B")
                        {
                            rprt.SetParameterValue("Reportname", "Terima Cash Bank");
                        }
                        else
                        {
                            rprt.SetParameterValue("Reportname", "Keluar Cash Bank");
                        }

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
        }
    }
    protected void ddlKdBank_filter_SelectedIndexChanged(object sender, EventArgs e)
    {
        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[7];
        var[0] = gb.CreateSPParameter("@form", ParameterDirection.Input, SqlDbType.VarChar, 8, form, typeof(string));
        var[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
        var[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        var[3] = gb.CreateSPParameter("@kodecabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        var[4] = gb.CreateSPParameter("@kdPersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        var[5] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlkodebankfilter.SelectedValue, typeof(string));
        var[6] = gb.CreateSPParameter("@kodelgn", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumdanfilter.SelectedValue, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_SD_Multi_Drop", var, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "TglTrn desc";


        GRDatax.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRDatax.DataBind();

        GRDatax.UseAccessibleHeader = true;

        GRDatax.HeaderRow.TableSection = TableRowSection.TableHeader;


    }


    decimal xtotalplafon = 0;
    protected void GRDatax_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                xtotalplafon += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "jumlahterima"));


            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {

                Label lblsumcair = (Label)e.Row.FindControl("lblsumcair");
                lblsumcair.Text = string.Format("{0:N0}", xtotalplafon);


            }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
        }
    }


    protected void ddlsumberdana2_SelectedIndexChanged(object sender, EventArgs e)
    {



        DefaultClass.Global.SqlHelper[] x = new DefaultClass.Global.SqlHelper[7];
        x[0] = gb.CreateSPParameter("@KodeCabang", ParameterDirection.Input, SqlDbType.VarChar, 50, SessBranchID, typeof(string));
        x[1] = gb.CreateSPParameter("@kdpersh", ParameterDirection.Input, SqlDbType.VarChar, 50, SessKdpersh, typeof(string));
        x[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "VIEWVERIFIKASISD2", typeof(string));
        x[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
        x[4] = gb.CreateSPParameter("@inisial", ParameterDirection.Input, SqlDbType.VarChar, 4, '6', typeof(string));
        x[5] = gb.CreateSPParameter("@tolak", ParameterDirection.Input, SqlDbType.Int, 0, 0, typeof(int));
        x[6] = gb.CreateSPParameter("@kdbank", ParameterDirection.Input, SqlDbType.VarChar, 50, ddlsumberdana2.SelectedValue, typeof(string));
        ge.ListDataset = gb.GetDataJustOutPut("CL_Trn_SD_Multi_Drop", x, "constrmf");

        ge.ListDataset.Tables[0].DefaultView.Sort = "idpermohonan desc";

      


        GRData.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
        GRData.DataBind();

        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;

        if (ge.ListDataset.Tables[0].Rows.Count > 0)
        {
            Pnlfooter4.Visible = true;
        }
        else
        {
            Pnlfooter4.Visible = false;

        }
    }

    protected void txtjlhbayar_TextChanged(object sender, EventArgs e)
    {
        int dgcount = GRData.Rows.Count;
        GridViewRow grow = (GridViewRow)((System.Web.UI.Control)sender).NamingContainer;

        decimal terima, jumlahtrn, sumterima = 0, sumtrans = 0;

        for(int i = 0; i < dgcount; i++)
        {
            terima = decimal.Parse(((TextBox)GRData.Rows[i].FindControl("jmlterima")).Text);
            jumlahtrn = decimal.Parse(((TextBox)GRData.Rows[i].FindControl("jmlterima")).Text);

            if (terima > 0)
            {

                sumterima = sumterima + terima;
                sumtrans = sumtrans + jumlahtrn;

            }

        }

        string formatted = string.Format("{0:N2}", sumterima);
        string formattedTransaksi = string.Format("{0:N2}", sumtrans);

        jmlterima.Text = formatted;
        txtJmlTransfer.Text = formattedTransaksi;
        txtSelisih.Text = string.Format("{0:N2}", sumterima - sumtrans);

        GRData.UseAccessibleHeader = true;
        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
    }

    private void subgridAP_Click()
    {

        int dgcount = GRData.Rows.Count;
        decimal sumjlhgl = 0;
        decimal sumtrans = 0;
        decimal jlhgl = 0;
        decimal jltrans = 0;
        if (dgcount > 0)
        {


            for (int i = 0; i < dgcount; i++)
            {
                //DataRow dr = dtRP.NewRow();

                jlhgl = decimal.Parse(((TextBox)GRData.Rows[i].FindControl("jmlterima")).Text);
                jltrans = decimal.Parse(((Label)GRData.Rows[i].FindControl("lblsisa")).Text);
                sumjlhgl = sumjlhgl + jlhgl;
                sumtrans = sumtrans + jltrans;
            }



        }


        else
        {
            sumjlhgl = 0;
        }
        string formatted = string.Format("{0:N2}", sumjlhgl);
        string formattedTransaksi = string.Format("{0:N2}", sumtrans);

        jmlterima.Text = formatted;
        txtJmlTransfer.Text = formattedTransaksi;
        txtSelisih.Text = string.Format("{0:N2}", sumjlhgl - sumtrans);
        //txtjmlhCL.Text = formatted;

        GRData.UseAccessibleHeader = true;
        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;


    }

    decimal terima = 0;
    decimal jmltransaksi= 0;
    protected void GRData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var sisaValue = DataBinder.Eval(e.Row.DataItem, "sisa");
            if (sisaValue != null && sisaValue != DBNull.Value)
                terima += Convert.ToDecimal(sisaValue);

            Label lbl = (Label)e.Row.FindControl("lblsisa");
            if (lbl != null)
            {
                decimal value = 0;
                decimal.TryParse(lbl.Text, out value);
                jmltransaksi += value;     // INI YANG BIKIN SUM
            }

            jmlterima.Text = terima.ToString("N2");
            txtJmlTransfer.Text = jmltransaksi.ToString("N2");
            txtSelisih.Text = string.Format("{0:N2}", terima - jmltransaksi);

        }

    }



    protected void txtJmlTransfer_TextChanged(object sender, EventArgs e)
    {
        decimal jumlahterima = 0, jmltransfer = 0, selisih = 0;
        jmltransfer = decimal.Parse(txtJmlTransfer.Text);
        jumlahterima = decimal.Parse(jmlterima.Text);
        selisih = jmltransfer - jumlahterima;

        txtSelisih.Text = string.Format("{0:N2}", selisih);
        GRData.UseAccessibleHeader = true;

        GRData.HeaderRow.TableSection = TableRowSection.TableHeader;
    }
}