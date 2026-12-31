 <%@ Page Language="C#" AutoEventWireup="true" CodeFile="AutoDebetNasabah.aspx.cs" Inherits="CK_Process_AutoDebetNasabah" %> 
<%--<%@ Register assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Transaksi Autodebet Nasabah</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

     <!-- Plugins css-->
    <link href="../../plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <!-- App css -->
    <link href="../../assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../assets/css/icons.css" rel="stylesheet" type="text/css" />
    <link href="../../assets/css/style.css" rel="stylesheet" type="text/css" />

    <script src="../../assets/js/modernizr.min.js"></script>

    <link href="../../assets/css/jquery-ui.css" rel="stylesheet" />

    <link href="../../plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="../../plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />


    <!-- jQuery  -->
    <script src="../../Javascript/jquery-1.12.0.min.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/js/waves.js"></script>
    <script src="../../assets/js/jquery.slimscroll.js"></script>

    <script src="../../Javascript/jquery-ui.js"></script>

        <!-- Toastr css -->
    <link href="../../plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />
    
        <!-- Modal -->
    <link href="../../plugins/custombox/css/custombox.min.css" rel="stylesheet" />
    
    <!-- Tooltipster css -->
    <link rel="stylesheet" href="../../plugins/tooltipster/tooltipster.bundle.min.css" />
        <!-- DataTables -->
    <link href="../../plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="../../plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <!-- Responsive datatable examples -->
    <link href="../../plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />

     
   
       <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>


         <style type="text/css">
.overlay
{
position: fixed;
z-index: 999;
height: 100%;
width: 100%;
top: 0;
background-color: Black;
filter: alpha(opacity=60);
opacity: 0.6;
-moz-opacity: 0.8;




}
</style>
<script type="text/javascript">

    function showProgress1() {
        var updateProgress = $get("<%= UpdateProgress1.ClientID %>");
        updateProgress.style.display = "block";
    }
</script>



    <script type="text/javascript">
             function jv_openModal_root() {
            setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
        }
         function Alert(h, t, p, i, fr) {
            setTimeout(function () {
                $.toast({
                    heading: h,
                    text: '<%=nobuktidb%>',
                    position: p,
                    loaderBg: '#5ba035',
                    icon: i,
                    hideAfter: 2000,
                    stack: 1,
                    afterHidden: function () {
                        if (fr == '1') {
                            setTimeout(function () { <%=btnreload()%>; }, 50);    //Save dan Edit
                        }

                         if (fr == '2') {
                            setTimeout(function () { <%=btnafterDelete()%>; }, 50); //Delete
                        }
                    }
                });
            }, 0);

        }

        function Alertfailed(h, t, p, i) {
            setTimeout(function () {
                Swal.fire({
                    title: h,
                    text: t,
                    icon: "error"
                });
            }, 100);

        }

        function AlertSuccess(h, t, p, i, fr) {
            console.log(fr)
            setTimeout(function () {


                Swal.fire({
                    title: h,
                    text: t,
                    icon: "success"
                }).then((result) => {
                    if (fr === 'true') {
                        window.location.href = "AutoDebetNasabah.aspx"
                    }
                });;
            }, 100);

        }


        function SweetAlert(errMsg) {

            setTimeout(function () {
                swal(
                    {
                        title: errMsg,
                        confirmButtonClass: 'btn btn-confirm mt-2'
                    }
                ).catch(swal.noop)
            }, 100);

        }

           function stringToArray(items) {
            return items.replace(/'/g, '"');
        }

          //numeric 1
        function Comma(Num) {

            console.log('<%=CultureName%>');
            var splitnya;
            var koma;

            var region = '<%=CultureName%>';

            if (region == 'id-ID') {
                splitnya = '.';
                koma = ',';
            }
            else {
                splitnya = ',';
                koma = '.';
            }

            Num += '';
            Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, '');
            Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, '');
            x = Num.split(koma);
            x1 = x[0];
            x2 = x.length > 1 ? koma + x[1] : '';
            var rgx = /(\d+)(\d{3})/;


            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + splitnya + '$2');


            return x1 + x2;

        }

        //numeric 2
        function isnumerickey(e) {

            var region = '<%=CultureName%>';


            if (window.event)
                var txt = window.event.keyCode; // IE
            else
                var txt = e.which;

            if (txt > 31 && (txt < 48 || txt > 57)) {


                if (txt == 44 && region == 'id-ID') {
                    return true;
                }
                if (txt == 46 && region != 'id-ID') {
                    return true;
                }
                else {
                    //alert("Input is Number only")
                    return false;
                }

            }
            return true;
        }


          //numeric 3
        function checkTextField1(field) {

            var region = '<%=CultureName%>';
            var splitnya;
            var dolarnya;
            var koma;

            if (region == 'id-ID') {
                splitnya = '.';
                koma = ',';
                dolarnya = '$1.';
            }
            else {
                splitnya = ',';
                koma = '.';
                dolarnya = '$1,';
            }

            if (field.value == '' || field.value == 0 || field.value == koma) {
                field.value = 0;
            }


            var nilai = field.value.split(splitnya).join('');
            var output = nilai;
            if (parseFloat(nilai)) {
                input = new String(nilai); // so you can perform string operations
                var parts = input.split(koma); // remove the decimal part
                parts[0] = parts[0].split("").reverse().join("").replace(/(\d{3})(?!$)/g, dolarnya).split("").reverse().join("");
                output = parts.join(koma);
            }
            field.value = output;
        }
        var s = 0
        var v = 0
        var x = 0;
        var y = 0;
        var z = 0;
        function calc(obj) {
                var e = obj.id.toString();
            if (e == 'txttransAP') {
                x = Number(obj.value);
                y = Number(document.getElementById('txtkursstd').value);  
                v = Number(document.getElementById('txtkursstdbank').value); 
            }
            else if(e == '')
            {
                x = Number(document.getElementById('txttransAP').value);
                y = Number(obj.value); 
            } 
            z = x * y; 
            s = z / v;
            document.getElementById('txtjmlhGL').value = z; 
            document.getElementById('hfjmlrp').value = z;
            document.getElementById('txtjmlhCL').value = s;
        }
        function sweetAlertConfirm(btndelete, errMsg) {
            if (btndelete.dataset.confirmed) {
                // The action was already confirmed by the user, proceed with server event
                btndelete.dataset.confirmed = false;
                return true;
            } else {
                // Ask the user to confirm/cancel the action

                event.preventDefault();
                swal({
                    title: errMsg,
                    confirmButtonClass: 'btn btn-confirm mt-2',
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "No",
                })
                    .then(function () {
                        // Set data-confirmed attribute to indicate that the action was confirmed
                        btndelete.dataset.confirmed = true;


                    }).catch(function (reason) {
                        // The action was canceled by the user
                        return false
                    });
            }
        }


        function sweetAlertDelete(btndelete, errMsg) {
            if (btndelete.dataset.confirmed) {
                // The action was already confirmed by the user, proceed with server event
                btndelete.dataset.confirmed = false;
                return true;
            } else {
                // Ask the user to confirm/cancel the action

                event.preventDefault();
                swal({
                    title: errMsg,
                    confirmButtonClass: 'btn btn-confirm mt-2',
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "No",
                })
                    .then(function () {
                        // Set data-confirmed attribute to indicate that the action was confirmed
                        btndelete.dataset.confirmed = true;
                        showProgress1();
                        btndelete.click();

                    }).catch(function (reason) {
                        // The action was canceled by the user
                        return false
                    });
            }
        }



       
        function cancelalert(errMsg) {

            swal({
                title: errMsg,
                // text: 'Your message has been succesfully sent',
                confirmButtonClass: 'btn btn-confirm mt-2',
                type: 'warning'

            })
                .then(function () {
                    // Set data-confirmed attribute to indicate that the action was confirmed
                    alert("CEKDATA");
                    setTimeout(function () { <%=btnafterDelete()%>; }, 50); //Delete
                });
        }

        function setAjukan(row, checked) {
            var $row = $(row);

            var angsuran = 0;
            angsuran = parseID($row.find('span[id*="spanjlhdibayar"]').text().trim()).toLocaleString('id-ID', { minimumFractionDigits: 2 });

            if (checked) {
                $row.find('input[id*="jlhdibayar"]').val(angsuran);
                $row.find('input[id*="jlhdibayar"]').removeAttr('readonly').prop('readOnly', false);

            }
            else {
                $row.find('input[id*="jlhdibayar"]').val(0);
                $row.find('input[id*="jlhdibayar"]').attr('readonly', 'readonly').prop('readOnly', true);


            }



        }

        function parseID(s) {
            // "2.904.787,00" -> 2904787.00
            return parseFloat((s || '0').replace(/\./g, '').replace(',', '.')) || 0;
        }

        function formatID(n) {
            return n.toLocaleString('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }

        function hitungTotalAjukan() {
            var total = 0;
            var melebihi = false;

            $('#GRTP').DataTable().rows().every(function () {
                var $row = $(this.node());
                var $txt = $row.find('input[id*="jlhdibayar"]');
                var ajukan = parseID($txt.val());
                var angsuran = parseID($row.find('span[id*="lblangsuran"]').text());

                if (ajukan > angsuran) {
                    $txt.val('0');      // reset textbox
                    ajukan = 0;         // reset angka untuk total
                    melebihi = true;
                }
                total += ajukan;
            });

            if (melebihi) {
                SweetAlert('Jumlah Bayar Melebihi Angsuran!');   // sekali saja, setelah loop
            }

            $('#<%= txttransAP.ClientID %>').val(total.toLocaleString('id-ID', { minimumFractionDigits: 2 }));
        }

        function syncHeader() {
            var dt = $('#GRTP').DataTable();
            var total = 0, checked = 0;
            dt.rows().every(function () {
                total++;
                if ($(this.node()).find('input[type=checkbox]').prop('checked')) checked++;
            });
            $(dt.table().header()).find('input[type=checkbox]')
                .prop('checked', total > 0 && total === checked);
        }

        function checkAll(headerChk) {
            var checked = headerChk.checked;
            $('#GRTP').DataTable().rows().every(function () {
                $(this.node()).find('input[type=checkbox]:not(:disabled)').prop('checked', checked);
                setAjukan(this.node(), checked);
            });
            hitungTotalAjukan();
        }


        function prepareSubmit() {
            var table = $('#GRTP').DataTable();
            var $form = $('form');

            // hapus hidden lama (jika tombol ditekan berulang)
            $form.find('input.dt-hidden-copy').remove();

            // table.$() mengambil elemen dari SEMUA baris, termasuk yang difilter/beda halaman
            table.$('input[type=text], input[type=checkbox]').each(function () {
                if ($.contains(document, this)) return;   // sudah di DOM, terkirim normal
                if (!this.name) return;

                if (this.type === 'checkbox' && !this.checked) return;  // checkbox tidak dicentang tidak dikirim

                $('<input>', {
                    type: 'hidden',
                    name: this.name,
                    value: this.type === 'checkbox' ? (this.value || 'on') : $(this).val(),
                    'class': 'dt-hidden-copy'
                }).appendTo($form);
            });

            return true;
        }


        function sweetAlertsave(btnSimpan, errMsg) {
            if (btnSimpan.dataset.confirmed === "true") {
                // Sudah dikonfirmasi user, lanjutkan ke server
                btnSimpan.dataset.confirmed = "false";
                prepareSubmit();          // <-- tambahkan di sini
                return true;
            } else {

                event.preventDefault();
                swal({
                    title: errMsg,
                    confirmButtonClass: 'btn btn-confirm mt-2',
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "No"
                }).then(function () {
                    btnSimpan.dataset.confirmed = "true";
                    showProgress1();
                    btnSimpan.click();
                }).catch(function (reason) {
                    return false;
                });
                return false;             // <-- tambahkan ini
            }
        }


        function sweetAlertDeleteFooter(btndelete, errMsg) {
            if (btndelete.dataset.confirmed) {
                // The action was already confirmed by the user, proceed with server event
                btndelete.dataset.confirmed = false;
                return true;
            } else {
                // Ask the user to confirm/cancel the action

                event.preventDefault();
                swal({
                    title: errMsg,
                    confirmButtonClass: 'btn btn-confirm mt-2',
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "No",
                })
                    .then(function () {
                        // Set data-confirmed attribute to indicate that the action was confirmed
                        btndelete.dataset.confirmed = true;
                        showProgress1();
                        btndelete.click();
                    }).catch(function (reason) {
                        // The action was canceled by the user
                        return false
                    });
            }
        }





        $(document).ready(InIEvent);
        $(document).on('change', '#GRTP tbody input[type=checkbox]', function () {
            setAjukan($(this).closest('tr'), this.checked);
            syncHeader();
            hitungTotalAjukan();
        });

        $(document).on('change', '#GRTP tbody input[id*="jlhdibayar"]', function () {
            hitungTotalAjukan();
        });

        function InIEvent() {



            window.savePageDT = function () {

                var table = $('#GRTP').DataTable();

                sessionStorage.setItem("grtp_page", table.page());

                console.log(table.page());
            };

            $("div").remove(".tooltip");
            $.getScript("../assets/js/jquery.core.js");

            $('#LnkAdd').tooltipster({
                animation: 'grow'
            });

            {
                $('#<%=txtKeterangan.ClientID%>').prop('maxlength', 150);
                
            }
            
            $('#txttgljthtmp').datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });
             $('#txttgltrn').datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });  
            $('.selectpicker').selectpicker();


            $(function () {

                var tableX = $('#GRTP').DataTable({
                    paging: false,
                    scrollX: true,
                    dom: 'Bfrtip',
                    buttons: [
                        'csv',
                        'excel',
                        {
                            extend: 'pdfHtml5',
                            orientation: 'landscape',
                            pageSize: 'A4'
                        },
                        'print'
                    ]
                });
                var tableX = $('#GRData').DataTable({
                    scrollX: true,
                    dom: 'Bfrtip',
                    buttons: [
                        'csv',
                        'excel',
                        {
                            extend: 'pdfHtml5',
                            orientation: 'landscape',
                            pageSize: 'A4'
                        },
                        'print'
                    ]
                });
      


/*                function initDT() {
                    console.log("initDT dipanggil");
                    if ($.fn.DataTable.isDataTable('#GRTP')) {
                        tableX = $('#GRTP').DataTable(); // ambil instance yang sudah ada
                    }
                    else {
                        tableX = $('#GRTP').DataTable({
                            scrollX: true,
                            retrieve: true,
                            dom: 'Bfrtip',
                            buttons: [
                                'copy',
                                'csv',
                                'excel',
                                {
                                    extend: 'pdfHtml5',
                                    orientation: 'landscape',
                                    pageSize: 'A4'
                                },
                                'print'
                            ]
                        });
                    }


                }*/



                Sys.Application.add_load(function () {
                    console.log("add_load dipanggil");
                    restorePageDT();
     
                });

                function restorePageDT() {
                    sessionStorage.removeItem("grtp_page");
                }


            });

            $(".dataTables_scrollHeadInner").css({ "width": "100%" });

            $(".table ").css({ "width": "100%" });

            $('form').parsley();
        }
 
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager> 
         
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>   <!-- delete  -->
             <div class="container-fluid">
                 <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="btn-group pull-right">
                                <ol class="breadcrumb hide-phone p-0 m-0">
                                    <li class="breadcrumb-item"><a href="#">Smart</a></li>
                                    <li class="breadcrumb-item"><a href="#">Cash Ledger</a></li>
                                    <li class="breadcrumb-item"><a href="#">Master</a></li>
                                    <li class="breadcrumb-item"><a href="PembayaranHutang.aspx">Transaksi Pembayaran Hutang</a></li>
                                </ol>
                            </div>
                            <h4 class="page-title">Transaksi Pembayaran Nasabah Auto-Debet</h4>
                        </div>
                    </div>
                </div>
                 <!-- Panel Filter -->
            <asp:Panel ID="pnlFilter" Visible="false" runat="server">
                 <div class="row">
                    <div class="col-12">
                        <div class="card-box table-responsive">
                            <h4 class="m-t-0 header-title">Filter</h4>
                            <p class="text-muted font-14 m-b-30">
                                KeyTable provides Excel like cell navigation on any table. Events (focus, blur, action etc) can be assigned to individual cells, columns, rows or all cells.
                            </p> 
                        </div>
                    </div>
                </div>
                </asp:Panel>
                 <!-- Panel Header -->
               <asp:Panel ID="pnlHeader" runat="server">
                 <div class="row">
                    <div class="col-12">
                        <div class="card-box table-responsive">
                           <!--  <h4 class="m-t-0 header-title">Header</h4>-->
                            <asp:Button ID="btnAdd" class="btn btn-success waves-light text-white" runat="server" Text="Add Kode Transaksi" OnClick="btnAdd_Click" />
                        </div>
                    </div>
                   </div>
                </asp:Panel>
                 <!-- Panel Front -->
        <asp:Panel ID="PnlFront" runat="server">
            <div class="row">
                    <div class="col-md-12">
                        <div class="card-box">

                                            <div class="form-row">

                                            <div class="form-group col-md-4">
                                            <label for="inputCity" class="col-form-label">Filter Kode Bank</label>
                                            <asp:DropDownList ID="ddlkodebankfilter" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" Width="400" OnSelectedIndexChanged="ddlKdBank_filter_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            
                                                    
                                            </div>
                            <h4 class="m-t-0 header-title">Transaksi Pembayaran Nasabah Auto-Debet</h4>                           
                                     <div class="form-row">
                                  <div class="form-group" style="width: 100%;">

                                 <asp:GridView ID="GRData" runat="server" CssClass="table table-bordered table-striped table-hover js-basic-example dataTable" ShowHeaderWhenEmpty="True"  OnRowCommand="GRData_RowCommand" OnRowDataBound="GRData_RowDataBound"  AutoGenerateColumns="False" Width="625px">
                                <Columns>
                                    
                                    <asp:TemplateField HeaderText="No Bukti">
                                        <ItemTemplate>
                                            <asp:Label ID="lblnobukti" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nobukti")%>'></asp:Label>
                                         </ItemTemplate>
                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>
                                    
                                        <asp:TemplateField HeaderText="Tanggal Transaksi">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltglTrn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tgltrn","{0:dd-MM-yyyy}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nama Kantor Bayar">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNamaKantorBayar" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaKantorBayar")%>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                           
                                                              <span style="display:block; padding:0; text-align: left"><asp:Label ID="lblssumtarget" Text="Total :" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>         
                                        <asp:TemplateField HeaderText="Nama Bank">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNamaBank" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaBank")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>    

                                    <asp:TemplateField HeaderText="Jumlah">
                                        <ItemTemplate>
                                            <asp:Label ID="lblddlpembayaran" CssClass="" runat="server" Text='<%#Eval("JumlahTrn","{0:N0}")%>'></asp:Label>                           
                                        </ItemTemplate>    
                                          <FooterTemplate>
                                                               <span style="display:block; padding:0; text-align: left"><asp:Label ID="lblsumcair" runat="server" Font-Bold="true" /> </span>
                                                                  
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="User Entry ">
                                            <ItemTemplate>
                                                <asp:Label ID="lbluserentry" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Kodeuser")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Entry date">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltglentrydate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "TglEntry","{0:dd-MM-yyyy}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                       <asp:TemplateField visible="false">
                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                        <ItemStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblkodesumberdana" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kodesumberdana")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                                                   
                                    <asp:TemplateField visible="false">
                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                        <ItemStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblnamasumberdana" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaSumberDana")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Keterangan" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblKeterangan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "keterangan")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                    <asp:TemplateField HeaderText="HapusFlag" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHapusFlag" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "HapusFlag")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                     <asp:TemplateField HeaderText="TutupBukuFlag" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTutupBukuFlag" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "TutupBukuFlag")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 


                                    <asp:TemplateField HeaderText="NoRekening" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNoRekening" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NoRekening")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                       <asp:TemplateField HeaderText="namamitra" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnamamitra" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "namamitra")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                    
                                     <asp:TemplateField Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblKodeKantorBayar" CssClass="" runat="server" Text='<%#Eval("KodeKantorBayar")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>
                                  <asp:TemplateField Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblkdbank" CssClass="" runat="server" Text='<%#Eval("kodebank")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>         
                                       <asp:TemplateField Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblkodecrcbank" CssClass="" runat="server" Text='<%#Eval("kodecrcbank")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField> 
                                                                        
                                   
                                 
                                    <asp:TemplateField HeaderText="Action">
                                                                        <HeaderStyle CssClass="align-center" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="center"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnedit" runat="server" data-toggle="tooltip" data-placement="left" title="Delete" OnClientClick="showProgress1()" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-edit" style="font-size:18px;" ></i></asp:LinkButton>
                                                                            <asp:LinkButton ID="BtnSlip" Visible="false" runat="server" CausesValidation="True" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="Slip" CommandName="SLIP" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-printer-3d" style="font-size:18px;" ></i></asp:LinkButton>
                                                                            <asp:LinkButton ID="BtnPDF" Visible="true" runat="server" CausesValidation="True" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="PDF" CommandName="PDF" OnClientClick="showProgress1()" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-printer-3d" style="font-size:18px;" ></i></asp:LinkButton>
                                                                        </ItemTemplate>
                                  </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                                            
                                                        </div>
                                                    </div> 

                        </div>
                    </div>
                </div>

        </asp:Panel>
                 <!-- Panel Edit -->
            <asp:Panel ID="pnladd" Visible="false" runat="server">
              <div class="row clearfix">
                 <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                       <div class="row">


                           
                                   
                                               <div class="col-lg-6">
                             <div class="col-lg-12">
                                <div class="card-box ribbon-box">
                                    <div class="ribbon ribbon-custom">Entry Data</div>
                                    <p class="text-muted font-14 m-b-30"></p>                                                                       
                               
                                    <div class="form-group">
                                    <label for="inputpid" class="col-3 col-form-label">No. Bukti*</label>
                                     <asp:TextBox ID="txtnobukti" CssClass="form-control" runat="server" MaxLength="50" ReadOnly = "true"></asp:TextBox>        
                                    <asp:HiddenField ID="HDNoNasabah" runat="server" />
                                                <asp:HiddenField ID="HDNoSebelumnya" runat="server" />
                                                <asp:HiddenField ID="HDNlasttransaksiap" runat="server" />
                                                <asp:HiddenField ID="HDNlasttransaksicl" runat="server" />
                                    </div>
                       
                             
                                      <div class="form-group">
                                    <label for="inputpid" class="col-9 col-form-label">Tanggal Transaksi</label>
                                     <asp:TextBox ID="txttgltrn" CssClass="form-control" required="required" runat="server" MaxLength="10"  AutoPostBack="true" OnTextChanged="txtdate_TextChanged"></asp:TextBox>      
                                    </div>
                                

                                    <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label">Keterangan</label>
                                    <asp:TextBox CssClass="form-control" ID="txtKeterangan" MaxLength="150"  required="required"  runat="server" TextMode="MultiLine"></asp:TextBox>
                                        
                                    </div>
                                    
                                   

                                
                             
                                   
                                <div class="form-group">
                                    <label for="inputCity" class="col-form-label">Kode Bank</label>
                                    <asp:DropDownList ID="ddlKdBank" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" width ="400" ></asp:DropDownList> 
                                 </div>
                                 <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label" runat="server" visible="false">Nama Bank</label>
                                    <asp:TextBox ID="txtNmBank" Enabled="false" CssClass="form-control"  runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                                 <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label" runat="server" visible="false">Currency</label>
                                    <asp:DropDownList ID="ddlkursbank" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom"  AutoPostBack="true" OnSelectedIndexChanged ="ddlkursBank_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:TextBox ID="txtkursbank" CssClass="form-control" runat="server" MaxLength="50" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                                              
                                </div>




                                


                                                              
                                </div>                                                    
                            </div>
                           </div>

                                               <div class="col-lg-6">
                             <div class="col-lg-12">
                                <div class="card-box ribbon-box">
                                    <div class="ribbon ribbon-custom">Kantor Bayar</div>
                                    <p class="text-muted font-14 m-b-30"></p>                                                                           
                                                                 
                                <div class="form-group">
                                    <label for="inputCity" class="col-form-label">Kode Kantor Bayar</label>
                                    <asp:DropDownList ID="ddlkdsup" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" width ="400" OnSelectedIndexChanged ="ddlKdSup_SelectedIndexChanged" onchange="showProgress1()"></asp:DropDownList>
                                 </div>
                                <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label" runat="server" visible="false">Nama Kantor Bayar</label>
                                    <asp:TextBox ID="txtnamakantorbayar" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                                 <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label" runat="server" visible="false">Nama Mitra</label>
                                    <asp:TextBox ID="txtnamamitra" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                                <div class="form-group" runat="server" visible="false">
                                    <label for="inputpid" class="col-3 col-form-label" runat="server" visible="false">No Rekening</label>
                                    <asp:TextBox ID="txtnorek" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                               <div class="form-group">
                                   <label for="inputCity" class="col-form-label">Kode SumberDana</label>
                                   <asp:DropDownList ID="ddlsumberdana" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" width ="400" OnSelectedIndexChanged="ddlsumberdana_SelectedIndexChanged" onchange="showProgress1()" ></asp:DropDownList> 
                                </div>
                                    <div class="form-group">
                                        <label for="inputCity" class="col-form-label">Jumlah Transaksi</label>
                                        <asp:TextBox ID="txttransAP" onkeyup="javascript:this.value=Comma(this.value);" Text="0" onblur="checkTextField1(this);" onkeypress="return isnumerickey(event);" type="text" required="required" placeholder="" class="form-control" runat="server"></asp:TextBox>      
                                    </div>
                                                              
                                </div>                                                    
                            </div>
                           </div>

                    
                   
                           
                           

                           
                        </div>      
                                   
                </div>
              </div>
              </asp:Panel>
     
                 
                 <asp:panel ID="pnltrn" Visible ="false" runat ="server">
                     <div class="row clearfix">
                            <div class="col-md-12"> 
                                <div class="card-box">  
                                    <h4 class="Page-title">Transaksi Pembayaran Nasabah Auto-Debet</h4>
                                    <div class="form-row">
                                        <div class="form-group" style="width: 100%;">
                                            <%--<div class="card-box table-responsive">--%>
                                            <asp:GridView ID="GRTP" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped table-hover js-basic-example dataTable" OnRowCommand="GRTP_RowCommand" OnRowDataBound="GRTP_RowDataBound"  ShowHeaderWhenEmpty ="true">
                                                
                                                <Columns>
                                                    <asp:TemplateField HeaderText="No">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumber1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rownumber")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle CssClass="align-center no-sort" ForeColor="Black" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                            <HeaderTemplate>
                                                                <asp:CheckBox ID="chkAll" runat="server" onclick="checkAll(this);" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chktipebyr" runat="server"/>
                                                            </ItemTemplate>
                                                        </asp:TemplateField> 

                                                     <asp:TemplateField HeaderText="Bayar" Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                             <asp:DropDownList ID="ddlbayar" CssClass="selectpicker show-tick" Text='<%#DataBinder.Eval(Container.DataItem, "Tipebayar")%>' runat="server" data-style="btn-custom" required="required" AutoPostBack="true" width ="400" onchange="savePageDT();" OnSelectedIndexChanged ="ddlbayar_SelectedIndexChanged">                                                                
                                                                <asp:ListItem Value="0">NO</asp:ListItem>                                                                                                                                                                                      
                                                                <asp:ListItem Value="1">YES</asp:ListItem>                                                                                                                                                                                      
                                                            </asp:DropDownList>
                                                     
                                                            <%--<asp:CheckBox ID="CheckBox1"  AutoPostBack="true" runat="server" OnCheckedChanged="Check_Clicked"  />--%>   
                                                        </ItemTemplate>
                                                    </asp:TemplateField> 
                                                        <asp:TemplateField HeaderText="AutoDebet">
                                                            <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                            <ItemTemplate>
                                                                <span id="spanjlhdibayar" style="display:none"><%# Eval("jlhdibayar", "{0:F2}") %></span>
                                                                <div class="form-group">
                                                                    <div class="form-line">
                                                                    
                                                                        <asp:TextBox ID="jlhdibayar" runat="server" CssClass="form-control" Width="120"
                                                                            Text='<%# Eval("jlhdibayar") == DBNull.Value ? "0,00" : Convert.ToDecimal(Eval("jlhdibayar")).ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID")) %>'  
                                                                            onkeypress="return isnumerickey(event);"
                                                                            onkeyup="this.value=Comma(this.value); hitungTotalAjukan();"  />

                                                                        <%--<asp:TextBox CssClass="form-control" ID="jlhdibayar"  MaxLength="30" runat="server"  onkeypress="return isnumerickey(event);" required="required" onblur="checkTextField1(this);"  AutoPostBack="true" onkeyup="javascript:this.value=Comma(this.value);"></asp:TextBox>--%>
                                                                    </div>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField> 
                                                    <asp:TemplateField  Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltglPengajuan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Tgltrn","{0:dd-MM-yyyy}")%>'></asp:Label> 
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNoBukti" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NoBukti")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>                                                    
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltgljthtmp" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tgl_jwl","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Capem">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapem" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaCabang")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblkodecabang" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kodecabang")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nip">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNopen" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nip")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No.Nasabah">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnonasabah" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_nasabah")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nama">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNama" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nama_nasabah")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No.RekTab" Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnorek" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NorekeningKB")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No.Rekening">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnorekening" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_rekening")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblkodesumberdana" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kodesumberdana")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText ="SumberDana">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnamasumberdana" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaSumberDana")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No.PK">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblpk" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_spk")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Instansi" Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblinstansi" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "namainstansi")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                      <asp:TemplateField HeaderText="Angs">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblangske" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "angs_ke")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Plafon">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblplafon" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "plafon","{0:N0}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Angsuran">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblangsuran" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "angsuran","{0:N0}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                         <FooterTemplate>
                                                                    <asp:Label ID="lbltotalangsuran" runat="server"  />
                                                         </FooterTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="SaldoTabungan">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblsaldotabungan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "saldotabungan","{0:N0}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblpokok" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "pokok","{0:N0}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblbunga" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "bunga","{0:N0}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                   
                                                  <%--  <asp:TemplateField HeaderText="Kurs Transaksi">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                           <asp:Label ID="lblkurstrngrtp" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "KursStd","{0:N2}")%>'></asp:Label> 
                                                        </ItemTemplate>
                                                    </asp:TemplateField> --%>
                                                </Columns>
                                            </asp:GridView>
                                            <%--</div>--%>
                                        </div>

                                    </div>
                                </div>
                         </div>
                     </div>
                 </asp:panel>                  
                 <asp:Panel ID="Pnlfooter4" Visible="false" runat="server">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="card-box">
                                <div class="card-box table-responsive">
                                    <asp:Button ID="btnSimpan" class="btn btn-success waves-light text-white" runat="server" Text="Save" OnClientClick="return sweetAlertsave(this,'Apakah anda yakin ingin Menyimpan data ini ?');" OnClick="btnSimpan_Click" />
                                    <asp:Button ID="btndelete" CausesValidation="TRUE" OnClientClick="return sweetAlertDeleteFooter(this,'Apakah anda yakin ingin menghapus data ini ?');" CssClass="btn btn-success waves-light text-white" runat="server" Text="Delete" OnClick="btndelete_click" Enabled="true"/>
                                    <asp:Button ID="btnCancel" CssClass="btn btn-success waves-light text-white" runat="server" Text="Back" UseSubmitBehavior="false" OnClick="btnCancel_Click"  Width="65px" CausesValidation="false"/>
                               </div>
                            </div>
                        </div>
                    </div> 
                     </asp:Panel>
            </div> 

        <!-- end wrapper -->
        </ContentTemplate>
             <Triggers>
                <asp:PostBackTrigger ControlID="btnSimpan" />
                    <asp:PostBackTrigger ControlID="btndelete" />
                <asp:PostBackTrigger ControlID="btnCancel" />
                           <asp:PostBackTrigger ControlID="btnAdd" />   
                <asp:PostBackTrigger ControlID="GRData" />  
                <asp:PostBackTrigger ControlID="GRTP" />  
                <asp:PostBackTrigger ControlID="ddlkdsup" />  
                <asp:PostBackTrigger ControlID="txttgltrn" />  
                <asp:PostBackTrigger ControlID="ddlsumberdana" />  
                 <asp:PostBackTrigger ControlID="ddlkodebankfilter" /> 
                 
                 <%--<asp:PostBackTrigger ControlID="GRRP" />--%>
                 <%--<asp:PostBackTrigger ControlID="GRTP" />--%>
             
                 
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
<div class="overlay">
<div style=" z-index: 1000; margin-left: 650px;position:center; margin-top:200px; opacity: 1;-moz-opacity: 1;">
<img alt=""  width="120" height="120" src="../../assets/images/loadx.gif"  />
    
</div>
</div>
</ProgressTemplate>
</asp:UpdateProgress>
    </form>
</body>
  
    
    <!-- Parsley js -->
    <script type="text/javascript" src="../../plugins/parsleyjs/parsley.min.js"></script>

    <script src="../../plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>

    <script src="../../plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>

    <!-- Sweet Alert Js  -->
    <script src="../../plugins/sweet-alert/sweetalert2.min.js"></script>
    <!-- Tooltipster js -->
<script src="../../plugins/tooltipster/tooltipster.bundle.min.js"></script>

<!-- Required datatable js -->
<script src="../../plugins/datatables/jquery.dataTables.min.js"></script>
<script src="../../plugins/datatables/dataTables.bootstrap4.min.js"></script>

<!-- Responsive examples -->
<script src="../../plugins/datatables/dataTables.responsive.min.js"></script>
<script src="../../plugins/datatables/responsive.bootstrap4.min.js"></script>

<!-- App js -->
<script src="../../assets/js/jquery.app.js"></script>

    <!-- Buttons examples -->
<script src="../../plugins/datatables/dataTables.buttons.min.js"></script>
<script src="../../plugins/datatables/buttons.bootstrap4.min.js"></script>
<script src="../../plugins/datatables/jszip.min.js"></script>
<script src="../../plugins/datatables/pdfmake.min.js"></script>
<script src="../../plugins/datatables/vfs_fonts.js"></script>
<script src="../../plugins/datatables/buttons.html5.min.js"></script>
<script src="../../plugins/datatables/buttons.print.min.js"></script>


<!-- Toastr js -->
<script src="../../plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>



</html>



