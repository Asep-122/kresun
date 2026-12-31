<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListTagihanKantorBayar.aspx.cs" Inherits="CL_Process_ListTagihanKantorBayar" %> 
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Transaksi Transfer Pencairan Ke Nasabah</title>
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

        <!-- Buttons JS -->
    <script src="https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js"></script>

    <!-- Export dependencies -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.2.7/pdfmake.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.2.7/vfs_fonts.js"></script>
   
   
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

        function AlertSuccess(h, t, p, i, fr) {
            setTimeout(function () {


                Swal.fire({
                    title: h,
                    text: t,
                    icon: "success"
                }).then((result) => {
                    if (fr === 'true') {
                        window.location.href = "ListTagihanKantorBayar.aspx"
                    }
                });;
            }, 100);

        }

           function stringToArray(items) {
            return items.replace(/'/g, '"');
        }

          //numeric 1
        function Comma(Num) {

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
           function sweetAlertConfirm(btndelete,errMsg) {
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

            var angsuran = $row.find('span[id*="lblangsuran"]').text().trim();

            if (checked) {
                $row.find('input[id*="ajukanbayar"]').val(angsuran);
                $row.find('input[id*="ajukanbayar"]').prop("readonly", false);

            }
            else {
                $row.find('input[id*="ajukanbayar"]').val(0);
                $row.find('input[id*="ajukanbayar"]').prop("readonly", true);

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
                var $txt = $row.find('input[id*="ajukanbayar"]');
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

            var nilai = total.toLocaleString('id-ID', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            $('#<%= txtbayar.ClientID %>').val(nilai);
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
                    btnSimpan.click();
                }).catch(function (reason) {
                    return false;
                });
                return false;             // <-- tambahkan ini
            }
        }
        
        $(document).ready(InIEvent);
        $(document).on('change', '#GRTP tbody input[type=checkbox]', function () {
            setAjukan($(this).closest('tr'), this.checked);
            syncHeader();
            hitungTotalAjukan();
        });

        $(document).on('change', '#GRTP tbody input[id*="ajukanbayar"]', function () {
            hitungTotalAjukan();
        });


        function InIEvent() {

            $("div").remove(".tooltip");
            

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

                var tables = $('#<%= GRTP.ClientID %>').DataTable({
                    dom: 'Bfrtip',
                  buttons: [
                      'copy',
                      {
                          extend: 'pdfHtml5',
                          orientation: 'landscape',
                          pageSize: 'A4',
                          exportOptions: {
                              columns: ':visible'
                          },
                          customize: function (doc) {
                              doc.pageMargins = [10, 10, 10, 10];
                              doc.defaultStyle.fontSize = 8;
                              doc.styles.tableHeader.fontSize = 9;

                              var tableNode = doc.content.find(function (item) {
                                  return item.table;
                              });

                              if (tableNode && tableNode.table && tableNode.table.body) {
                                  tableNode.table.widths =
                                      Array(tableNode.table.body[0].length).fill('*');
                              }
                          }
                      },
                      'excel'
                  ],
                  scrollX: true,
                  order: [],
                    columnDefs: [
                        { targets: 'no-sort', orderable: false }
                    ],
                  retrieve: true
              });            

                            tables.buttons().container().appendTo('#<%= GRTP.ClientID %>_wrapper .col-md-6:eq(0)');
              });

            $(function () {
                window.savePageDT = function () {

                    var table = $('#GRTP').DataTable();

                    sessionStorage.setItem("grtp_page", table.page());

                };
                function initDT() {
                    if ($.fn.DataTable.isDataTable('#GRTP')) {
                        tableX = $('#GRTP').DataTable(); // ambil instance yang sudah ada
                    }
                    else {
                        var totalRows = $('#GRTP tbody tr').length;
                        tableX = $('#GRTP').DataTable({
                            scrollX: true,
                            retrieve: true,
                            paging: false,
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
                            ],
                            columnDefs: [
                                { targets: 'no-sort', orderable: false }
                            ],

                        });
                    }
                }

                Sys.Application.add_load(function () {
                    restorePageDT();
                    initDT();

                });

                function restorePageDT() {
                    sessionStorage.removeItem("grtp_page");
                }
                var table = $('#GRData').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true

                });
                var tableX = $('#GRRP').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true

                });
                var tableX = $('#GRTP').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true

                });
                        var tableX = $('#Grduangmuka').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true

                });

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
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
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
                                    <li class="breadcrumb-item"><a href="#">Kredit Mikro</a></li>
                                    <li class="breadcrumb-item"><a href="#">Master</a></li>
                                    <li class="breadcrumb-item"><a href="PembayaranHutang.aspx">List Tagihan Nasabah Untuk Kantor Bayar</a></li>
                                </ol>
                            </div>
                            <h4 class="page-title">List Tagihan Nasabah Untuk Kantor Bayar</h4>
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

                            <h4 class="m-t-0 header-title">Tagihan Nasabah Untuk Kantor Bayar</h4>                           
                                     <div class="form-row">
                                  <div class="form-group" style="width: 100%;">

                                 <asp:GridView ID="GRData" runat="server" CssClass="table table-bordered table-striped table-hover js-basic-example dataTable" ShowHeaderWhenEmpty="True"  OnRowCommand="GRData_RowCommand"  AutoGenerateColumns="False" Width="625px">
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
                                       <asp:TemplateField HeaderText="Kode Kantor Bayar">
                                        <ItemTemplate>
                                            <asp:Label ID="lblkdbank" CssClass="" runat="server" Text='<%#Eval("KodeKantorBayar")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>  
                                     <asp:TemplateField HeaderText="Nama Kantor Bayar">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNamaKantor" CssClass="" runat="server" Text='<%#Eval("NamaKantorBayar")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>  
                                       <asp:TemplateField HeaderText="Kode Sumber Dana" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblkodesumberdana" CssClass="" runat="server" Text='<%#Eval("KodeSumberDana")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>                      
                                    <asp:TemplateField HeaderText="Nama Sumber Dana" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblnamasumberdana" CssClass="" runat="server" Text='<%#Eval("NamaSumberDana")%>'></asp:Label>                           
                                        </ItemTemplate>                            
                                    </asp:TemplateField>                                          
                                    <asp:TemplateField HeaderText="Jumlah">
                                        <ItemTemplate>
                                            <asp:Label ID="lblddlpembayaran" CssClass="" runat="server" Text='<%#Eval("JumlahTrn","{0:N2}")%>'></asp:Label>                           
                                        </ItemTemplate>     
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
                                    

                                        <asp:TemplateField HeaderText="Keterangan" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblKeterangan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "keterangan")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                      <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnamamitra" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "namamitra")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField> 
                                       <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblnorek" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "norek")%>'></asp:Label>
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
                                                                     
                                    
                                  
                                    
                                   
                                 
                                    <asp:TemplateField HeaderText="Action">
                                                                        <HeaderStyle CssClass="align-center" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            
                                                                            <asp:LinkButton ID="btndelete" runat="server" CausesValidation="True" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="Delete" CommandName="SETDEL" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-close-circle"></i></asp:LinkButton>
                                                                            <%--<asp:LinkButton ID="btnedit" runat="server" data-toggle="tooltip" data-placement="left" OnClientClick="return sweetAlertConfirm(this,'Apakah anda yakin ingin merubah data ini ?');" title="Edit" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-edit"></i></asp:LinkButton>--%>
                                                                            <asp:LinkButton ID="BtnExcel" runat="server" CausesValidation="True" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="EXCEL" CommandName="SLIP" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-printer-3d"></i></asp:LinkButton>
                                                                            <asp:LinkButton ID="BtnPDF" runat="server" CausesValidation="True" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="PDF" CommandName="PDF" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-printer-3d"></i></asp:LinkButton>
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
                                     <%--<div class="form-group">
                                    <label for="inputpid" class="col-9 col-form-label">Tanggal Jth tempo</label>
                                     <asp:TextBox ID="txttgljthtmp" CssClass="form-control" runat="server" MaxLength="50" ReadOnly = "true"></asp:TextBox>        
                                    </div>--%>
                                    <div class="form-group">
                                        <label for="inputCity" class="col-form-label">Jumlah </label>
                                        &nbsp;Transaksi
                                        <asp:TextBox ID="txtbayar" onkeyup="javascript:this.value=Comma(this.value);" Text="0" onblur="checkTextField1(this);" onkeypress="return isnumerickey(event);" type="text" required="required" placeholder="" class="form-control autonumber" runat="server" ></asp:TextBox>      
                                    </div>

                                    <div class="form-group">
                                    <label for="inputpid" class="col-3 col-form-label">Keterangan</label>
                                    <asp:TextBox CssClass="form-control" ID="txtKeterangan" MaxLength="150"  required="required"  runat="server" TextMode="MultiLine"></asp:TextBox>
                                     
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
                                    <asp:DropDownList ID="ddlKdBank" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" width ="400" OnSelectedIndexChanged ="ddlKdBank_SelectedIndexChanged"></asp:DropDownList> 
                                 </div>
                                 <div class="form-group">
                                    <label for="inputpid" class="col-3 col-form-label">Nama Kantor Bayar</label>
                                    <asp:TextBox ID="txtNmBank" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                                 <div class="form-group">
                                    <label for="inputpid" class="col-3 col-form-label">Nama Mitra</label>
                                    <asp:TextBox ID="txtnamamitra" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>

                               <div class="form-group">
                                   <label for="inputCity" class="col-form-label">Kode SumberDana</label>
                                   <asp:DropDownList ID="ddlsumberdana" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" width ="400" OnSelectedIndexChanged="ddlsumberdana_SelectedIndexChanged" ></asp:DropDownList> 
                                </div>
 
                                <div class="form-group">
                                    <label for="inputpid" class="col-3 col-form-label">No Rekening</label>
                                    <asp:TextBox ID="txtnorek" Enabled="false" CssClass="form-control" required="required" runat="server" MaxLength="50"></asp:TextBox>
                                                                                              
                                </div>
                                 


                                                              
                                </div>                                                    
                            </div>
                           </div>

                                               

                    
                   
                           


                           
                        </div>      
                                   
                </div>
              </div>
              </asp:Panel>



    <asp:Panel ID="pnltrn" Visible ="false" runat ="server">
                     <div class="row clearfix">
                            <div class="col-md-12"> 
                                <div class="card-box ribbon-box">  
                                    <div class="ribbon ribbon-custom">Transaksi Tagihan Nasabah</div>
                                    <p class="text-muted font-14 m-b-30"></p>   
                                  <div class="form-group row" style="display:none">
                                         <div class="form-inline col-sm-5">
                                             <label for="inputState" class="col-2 col-form-label">Filter</label> 
                                            <div class="col-8">
                                                <asp:DropDownList ID="ddlfilter" CssClass="selectpicker show-tick col-12" runat="server" data-style="btn-custom" OnSelectedIndexChanged="ddlfilter_SelectedIndexChanged" AutoPostBack="true">
                                                    <%--<asp:ListItem Text="Periode" Value="Periode"></asp:ListItem>--%>
													<asp:ListItem Text="ALL" Value="ALL"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                     </div>                              
                                    <div class="form-group row" id="DivPeriode" runat="server" style="display:none"> 
                                         <div class="form-inline col-sm-5">
                                             <label for="inputState" class="col-2 col-form-label">Periode</label> 
                                            <div class="col-4">
                                                <asp:TextBox ID="StartDate" CssClass="col-11 col-form-label" runat="server" TextMode="Date"></asp:TextBox>
                                            </div>
                                            <div class="col-4">
                                                <asp:TextBox ID="EndDate" CssClass="col-11 col-form-label" runat="server" TextMode="Date"></asp:TextBox>
                                            </div>
                                        </div>
                                     </div>
                                  <div class="form-group row" style="display:none">
                                         <div class="form-inline col-sm-5">
                                             <label for="inputState" class="col-2 col-form-label"></label>
                                            <div class="col-4">
                                                <asp:Button ID="btnSearch" class="btn btn-success waves-light text-white" runat="server" Text="Search" OnClick="btnSearch_Click" CausesValidation="false" />
                                            </div>
                                        </div>
                                     </div>
                                    <div class="form-row">
                                        <div class="form-group" style="width: 100%;">
                                            <%--<div class="card-box table-responsive">--%>
                                            <asp:GridView ID="GRTP" runat="server"  AutoGenerateColumns="false" CssClass="table table-bordered table-striped table-hover js-basic-example dataTable" OnRowCommand="GRTP_RowCommand" OnDataBound="GRTP_DataBound" OnRowDataBound="GRTP_RowDataBound" ShowHeaderWhenEmpty ="True" AllowSorting="True" PageSize="50"  OnPageIndexChanging="GRTP_PageIndexChanging">
                                                
                                                <Columns>
                                                    
                                                    <asp:TemplateField HeaderText="Nomor Rekening">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnofaktur" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_rekening")%>'></asp:Label>
                                                        </ItemTemplate>
                                                         <FooterTemplate>
                                                                <asp:Label ID="lbltxttotal" runat="server" Text="TOTAL"/>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="No Nasabah">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblno_nasabah" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_nasabah")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>    
                                                    <asp:TemplateField HeaderText="Nama Nasabah">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnama_nasabah" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nama_nasabah")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>            
                                                     <asp:TemplateField HeaderText="Nama Cabang">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnama_cabang" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaCabang")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>   
                                                    <asp:TemplateField HeaderText="Kode Cabang" Visible="true">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblkode_cabang" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kodecabang")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                       <asp:TemplateField HeaderText="Tgl JthTmp">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltgl_jwl" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tgl_jwl","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>  

                                                   <asp:TemplateField HeaderText="Angs_ke">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblangs_ke" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "angs_ke")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>  
                                            
                                                    <asp:TemplateField HeaderText="Angsuran">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblangsuran" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Angsuran","{0:N2}")%>'></asp:Label>
                                                        </ItemTemplate>
                                                         <FooterTemplate>
                                                                    <asp:Label ID="lbltotalangsuran" runat="server"  />
                                                         </FooterTemplate>
                                                    </asp:TemplateField>
                                                    
                                                                                                        
                                                    <asp:TemplateField HeaderText="Ajukan Bayar">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <span style="display:none"><%# Eval("jlhdibayar", "{0:N2}") %></span>
                                                            <asp:TextBox ID="ajukanbayar" runat="server" CssClass="form-control" Width="120"
                                                                Text='<%# Eval("jlhdibayar") == DBNull.Value ? "0,00" : Convert.ToDecimal(Eval("jlhdibayar")).ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("id-ID")) %>' 
                                                                onkeypress="return isnumerickey(event);"
                                                                onkeyup="this.value=Comma(this.value); hitungTotalAjukan();" />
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
                                                       <asp:TemplateField  Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltipebyr" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Tipebayar")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblbayar" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "JlhDibayar","{0:N2}")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblpokok" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "pokok","{0:N2}")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>

                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblbunga" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "bunga","{0:N2}")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblplafon" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "plafon","{0:N2}")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                       <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNorekeningKB" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NorekeningKB")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNamaRekeningKB" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaRekeningKB")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNamaBankRekening" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NamaBankRekening")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVirtualAccount" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "VirtualAccount")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnip" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nip")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblno_spk" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_spk")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbltelepon" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "telepon")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblketnip" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ketnip")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblkodesumberdana" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kodesumberdana")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                     
                                                          <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnopin" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nopin")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                          <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbljenistagihan" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "jensigroup")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <asp:TemplateField Visible="false">
                                                        <HeaderStyle CssClass="align-center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnamamitra" Enabled="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "namamitra")%>' ></asp:Label>
                                                        </ItemTemplate>
                                                      </asp:TemplateField>
                                                  
                                                     
                                                </Columns>
                                                <FooterStyle Font-Bold="True" HorizontalAlign="Right" />
                                            </asp:GridView>
                                            <%--</div>--%>
                                        </div>

                                    </div>
                                </div>
                         </div>
                     </div>
                 </asp:Panel>

                 
           
                         
                 

                 
                 
                  
                 
                 
                 
                  
                 <asp:Panel ID="Pnlfooter4" Visible="false" runat="server">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="card-box">
                                <div class="card-box table-responsive">
                                    <asp:Button ID="btnSimpan" class="btn btn-success waves-light text-white" runat="server" Text="Save" OnClientClick="return sweetAlertsave(this,'Apakah anda yakin ingin Menyimpan data ini ?');" OnClick="btnSimpan_Click" />
                                    <asp:Button ID="btndelete" Visible="false" CausesValidation="TRUE" OnClientClick="return sweetAlertsave(this,'Apakah anda yakin ingin menghapus data ini ?');" CssClass="btn btn-success waves-light text-white" runat="server" Text="Delete" OnClick="btndelete_click" Enabled="true"/>
                                    <asp:Button ID="btnCancel" CssClass="btn btn-success waves-light text-white" runat="server" Text="Back" OnClick="btnCancel_Click"  Width="65px" />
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
                <asp:PostBackTrigger ControlID="btnCancel" />
                 <%--<asp:PostBackTrigger ControlID="btnNext2" />--%>
                <asp:PostBackTrigger ControlID="btnAdd" />   
                <asp:PostBackTrigger ControlID="GRData" />  
                 <%--<asp:PostBackTrigger ControlID="GRRP" />--%>
                 <asp:PostBackTrigger ControlID="GRTP" />

                 <%--<asp:PostBackTrigger ControlID="btnback3" />--%>
                <%--<asp:PostBackTrigger ControlID="btnback2" />--%>
                 <%--<asp:PostBackTrigger ControlID="btnNext1" />--%>
               <%--  <asp:PostBackTrigger ControlID="btnNext3" />--%>
             <%--   <asp:PostBackTrigger ControlID="btnback4" />--%>
                 
            </Triggers>
        </asp:UpdatePanel>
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



<!-- Toastr js -->
<script src="../../plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>

        <!-- Buttons examples -->
<script src="../../plugins/datatables/dataTables.buttons.min.js"></script>
<script src="../../plugins/datatables/buttons.bootstrap4.min.js"></script>
<script src="../../plugins/datatables/jszip.min.js"></script>
<script src="../../plugins/datatables/pdfmake.min.js"></script>
<script src="../../plugins/datatables/vfs_fonts.js"></script>
<script src="../../plugins/datatables/buttons.html5.min.js"></script>
<script src="../../plugins/datatables/buttons.print.min.js"></script>

</html>



