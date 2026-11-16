<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="PengajuanExecuting.aspx.cs"
    Inherits="AR_Executing_PengajuanExecuting" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <title>Pengajuan Pembiayaan Executing</title>

    <meta name="viewport"
        content="width=device-width, initial-scale=1.0,
        maximum-scale=1.0, user-scalable=no" />

    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- Bootstrap Select -->
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css"
        rel="stylesheet" />

    <!-- Bootstrap -->
    <link href="/assets/css/bootstrap.min.css"
        rel="stylesheet"
        type="text/css" />

    <!-- Icons -->
    <link href="/assets/css/icons.css"
        rel="stylesheet"
        type="text/css" />

    <!-- Main Style -->
    <link href="/assets/css/style.css"
        rel="stylesheet"
        type="text/css" />

    <!-- JQuery UI -->
    <link href="/assets/css/jquery-ui.css"
        rel="stylesheet" />

    <!-- Sweet Alert -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css"
        rel="stylesheet"
        type="text/css" />

    <!-- Toastr -->
    <link href="/plugins/jquery-toastr/jquery.toast.min.css"
        rel="stylesheet" />

    <!-- DataTables -->
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css"
        rel="stylesheet"
        type="text/css" />

    <link href="/plugins/datatables/buttons.bootstrap4.min.css"
        rel="stylesheet"
        type="text/css" />

    <link href="/plugins/datatables/responsive.bootstrap4.min.css"
        rel="stylesheet"
        type="text/css" />


    <style type="text/css">
        /*
         * DataTables horizontal scrolling.
         */

        .dataTables_wrapper {
            width: 100%;
            overflow: visible;
        }

        .dataTables_scroll {
            width: 100%;
        }

        .dataTables_scrollBody {
            overflow-x: auto !important;
        }

        .dataTables_scrollHeadInner,
        .dataTables_scrollHeadInner table {
            width: 100% !important;
        }

        .dataTables_filter {
            margin-bottom: 10px;
        }

        .dataTables_length {
            margin-bottom: 10px;
        }
    </style>

    <!-- ========================================================= -->
    <!-- JAVASCRIPT -->
    <!-- ========================================================= -->

    <script src="/Javascript/jquery-1.12.0.min.js"></script>

    <script src="/assets/js/popper.min.js"></script>

    <script src="/assets/js/bootstrap.min.js"></script>

    <script src="/assets/js/waves.js"></script>

    <script src="/assets/js/jquery.slimscroll.js"></script>

    <script src="/Javascript/jquery-ui.js"></script>

    <script src="/plugins/bootstrap-select/js/bootstrap-select.min.js"></script>

    <script src="/plugins/sweet-alert/sweetalert2.min.js"></script>

    <script src="/plugins/jquery-toastr/jquery.toast.min.js"></script>

    <script src="/plugins/datatables/jquery.dataTables.min.js"></script>

    <script src="/plugins/datatables/dataTables.bootstrap4.min.js"></script>


    <script type="text/javascript">

        /*
         * =========================================================
         * PAGE INIT
         * =========================================================
         *
         * pageLoad() adalah lifecycle ASP.NET AJAX.
         * Dipanggil saat initial load dan setelah async postback.
         */

        function pageLoad() {

            initSelectPicker();

            initExecutingDataTables();

            initExecutingSelection();

        }


        /*
         * =========================================================
         * SELECT PICKER
         * =========================================================
         */

        function initSelectPicker() {

            $('.selectpicker').each(function () {

                var $select = $(this);

                if (!$select.data('selectpicker')) {

                    $select.selectpicker();

                }

            });

        }


        /*
         * =========================================================
         * TABLE HEADER
         * =========================================================
         *
         * GridView WebForms dapat menghasilkan header sebagai
         * <tr><th>...</th></tr> di dalam <tbody>.
         *
         * DataTables membutuhkan header di <thead>.
         *
         * Jika <thead> belum ada, pindahkan row pertama dari
         * <tbody> menjadi <thead> sebelum DataTables diinisialisasi.
         */

        function ensureDataTableHeader(tableId) {

            var $table = $(tableId);

            if (!$table.length) {

                return;

            }

            if ($table.children('thead').length) {

                return;

            }

            var $tbody = $table.children('tbody');

            if (!$tbody.length) {

                return;

            }

            var $headerRow = $tbody.children('tr').first();

            if (!$headerRow.length) {

                return;

            }

            if (!$headerRow.children('th').length) {

                return;

            }

            var $thead = $('<thead></thead>');

            $thead.append($headerRow);

            $table.prepend($thead);

        }


        /*
         * =========================================================
         * DATATABLES
         * =========================================================
         */

        function initExecutingDataTables() {

            initDataTable(
                '#<%= GRListPengajuan.ClientID %>',
                'Cari pengajuan...'
            );

            initDataTable(
                '#<%= GRData.ClientID %>',
                'Cari data nasabah...'
            );

        }


        function initDataTable(tableId, searchPlaceholder) {

            var $table = $(tableId);

            if (!$table.length) {

                return;

            }

            ensureDataTableHeader(tableId);

            /*
             * Jangan initialize dua kali.
             */

            if ($.fn.DataTable.isDataTable(tableId)) {

                return;

            }

            $table.css('width', '100%');

            $table.DataTable({

                searching: true,

                paging: true,

                ordering: false,

                info: true,

                lengthChange: true,

                pageLength: 10,

                lengthMenu: [
                    [10, 25, 50, 100],
                    [10, 25, 50, 100]
                ],

                scrollX: true,

                autoWidth: false,

                language: {

                    search: "Cari:",

                    searchPlaceholder: searchPlaceholder,

                    lengthMenu:
                        "Tampilkan _MENU_ data",

                    info:
                        "Menampilkan _START_ - _END_ dari _TOTAL_ data",

                    infoEmpty:
                        "Tidak ada data",

                    infoFiltered:
                        "(difilter dari _MAX_ total data)",

                    zeroRecords:
                        "Data tidak ditemukan",

                    emptyTable:
                        "Tidak ada data",

                    paginate: {

                        first: "Awal",

                        last: "Akhir",

                        next: "Next",

                        previous: "Prev"

                    }

                }

            });

        }


        /*
         * =========================================================
         * EXECUTING SELECTION STATE
         * =========================================================
         *
         * Selection disimpan berdasarkan NOA, bukan berdasarkan
         * posisi row atau halaman DataTables.
         *
         * Dengan demikian selection tetap ada ketika:
         *
         * - search
         * - pagination
         * - sorting
         * - horizontal scrolling
         */

        var executingSelectedNOA = {};


        /*
         * =========================================================
         * INIT SELECTION
         * =========================================================
         */

        function initExecutingSelection() {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {
                return;
            }

            /*
             * Detail mode:
             * tombol Ajukan tidak tampil, sehingga selection
             * tidak perlu diaktifkan.
             */
            var submitButton =
                '#<%= btnAjukan.ClientID %>';

            if (!$(submitButton).length ||
                !$(submitButton).is(':visible')) {

                return;
            }

            /*
             * =====================================================
             * CHECKBOX INDIVIDUAL
             * =====================================================
             *
             * ID WebForms:
             *
             * GRData_chkSelect_0
             * GRData_chkSelect_1
             * ...
             *
             * Jadi selector harus menggunakan "chkSelect_",
             * bukan "$=chkSelect".
             */

            $(document)
                .off(
                    'change.executingSelection',
                    tableId + ' input[id*="chkSelect_"]'
                )
                .on(
                    'change.executingSelection',
                    tableId + ' input[id*="chkSelect_"]',
                    function () {

                        var $checkbox =
                            $(this);

                        var $row =
                            $checkbox.closest('tr');

                        var noa =
                            getNOAFromRow($row);

                        if (!noa) {
                            return;
                        }

                        if ($checkbox.prop('checked')) {

                            executingSelectedNOA[noa] = true;

                        }
                        else {

                            delete executingSelectedNOA[noa];

                        }

                        updateExecutingSummary();

                        syncExecutingSelectAll();

                    }
                );


            /*
             * =====================================================
             * HEADER SELECT ALL
             * =====================================================
             *
             * Dengan scrollX DataTables membuat header clone.
             * Karena itu handler dipasang ke document, bukan hanya
             * ke table asli.
             */

            $(document)
                .off(
                    'change.executingSelectAll',
                    '.dataTables_wrapper input[id*="chkSelectAll"]'
                )
                .on(
                    'change.executingSelectAll',
                    '.dataTables_wrapper input[id*="chkSelectAll"]',
                    function () {

                        var checked =
                            $(this).prop('checked');

                        selectAllExecutingRows(checked);

                    }
                );


            /*
             * =====================================================
             * DATATABLE DRAW
             * =====================================================
             *
             * Search / pagination / sorting memanggil draw.
             * Setelah draw, checkbox harus dikembalikan dari state.
             */

            $table
                .off(
                    'draw.dt.executingSelection'
                )
                .on(
                    'draw.dt.executingSelection',
                    function () {

                        restoreExecutingSelection();

                    }
                );


            restoreExecutingSelection();

            updateExecutingSummary();

        }


        /*
         * =========================================================
         * SELECT / DESELECT ALL
         * =========================================================
         */

        function selectAllExecutingRows(checked) {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {
                return;
            }

            var dt =
                $table.DataTable();


            /*
             * Ambil semua row DataTables.
             *
             * Tidak hanya page aktif.
             */

            dt.rows().every(function () {

                var node =
                    this.node();

                if (!node) {
                    return;
                }

                var $row =
                    $(node);

                var noa =
                    getNOAFromRow($row);

                if (!noa) {
                    return;
                }

                var $checkbox =
                    $row.find(
                        'input[id*="chkSelect_"]'
                    );

                if (!$checkbox.length) {
                    return;
                }

                $checkbox.prop(
                    'checked',
                    checked
                );

                if (checked) {

                    executingSelectedNOA[noa] =
                        true;

                }
                else {

                    delete executingSelectedNOA[noa];

                }

            });


            updateExecutingSummary();

            syncExecutingSelectAll();

        }


        /*
         * =========================================================
         * GET NOA FROM ROW
         * =========================================================
         *
         * Struktur GRData:
         *
         * 0 = checkbox
         * 1 = No
         * 2 = NOA
         */

        function getNOAFromRow($row) {

            if (!$row || !$row.length) {

                return '';

            }

            return $.trim(
                $row.find('td').eq(2).text()
            );

        }


        /*
         * =========================================================
         * RESTORE SELECTION
         * =========================================================
         */

        function restoreExecutingSelection() {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {
                return;
            }

            var dt =
                $table.DataTable();


            dt.rows().every(function () {

                var node =
                    this.node();

                if (!node) {
                    return;
                }

                var $row =
                    $(node);

                var $checkbox =
                    $row.find(
                        'input[id*="chkSelect_"]'
                    );

                if (!$checkbox.length) {
                    return;
                }

                var noa =
                    getNOAFromRow($row);

                if (!noa) {
                    return;
                }

                $checkbox.prop(
                    'checked',
                    executingSelectedNOA[noa] === true
                );

            });


            syncExecutingSelectAll();

        }


        /*
         * =========================================================
         * SYNC SELECT ALL
         * =========================================================
         */

        function syncExecutingSelectAll() {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {
                return;
            }

            var dt =
                $table.DataTable();

            var total = 0;

            var selected = 0;


            dt.rows().every(function () {

                var node =
                    this.node();

                if (!node) {
                    return;
                }

                var $row =
                    $(node);

                var noa =
                    getNOAFromRow($row);

                if (!noa) {
                    return;
                }

                total++;

                if (
                    executingSelectedNOA[noa] === true
                ) {

                    selected++;

                }

            });


            /*
             * Ada dua kemungkinan header:
             *
             * 1. header asli
             * 2. header clone dari DataTables scrollX
             *
             * Sinkronkan semuanya.
             */

            var checked =
                total > 0 &&
                selected === total;


            $table
                .find(
                    'input[id*="chkSelectAll"]'
                )
                .prop(
                    'checked',
                    checked
                );


            $table
                .closest('.dataTables_wrapper')
                .find(
                    'input[id*="chkSelectAll"]'
                )
                .prop(
                    'checked',
                    checked
                );

        }


        /*
         * =========================================================
         * SUMMARY
         * =========================================================
         */

        function updateExecutingSummary() {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {

                return;

            }

            var dt =
                $table.DataTable();

            var totalNOA = 0;

            var totalPlafon = 0;

            var totalOutstanding = 0;


            dt.rows().every(function () {

                var node =
                    this.node();

                if (!node) {
                    return;
                }

                var $row =
                    $(node);

                var noa =
                    getNOAFromRow($row);

                if (!noa) {

                    return;

                }

                if (
                    executingSelectedNOA[noa] !== true
                ) {

                    return;

                }

                totalNOA++;

                /*
                 * 0 = checkbox
                 * 1 = No
                 * 2 = NOA
                 * 3 = Cabang
                 * 4 = Nama
                 * 5 = No SK
                 * 6 = Tgl Lahir
                 * 7 = Nominal Gaji
                 * 8 = Plafond
                 * 9 = Sisa OS
                 */

                totalPlafon +=
                    parseExecutingNumber(
                        $row.find('td').eq(8).text()
                    );

                totalOutstanding +=
                    parseExecutingNumber(
                        $row.find('td').eq(9).text()
                    );

            });


            $('#<%= lblTotalNOA.ClientID %>')
                .text(
                    totalNOA.toLocaleString('id-ID')
                );

            $('#<%= lblTotalPlafon.ClientID %>')
                .text(
                    'Rp' +
                    totalPlafon.toLocaleString('id-ID')
                );

            $('#<%= lblTotalOutstanding.ClientID %>')
                .text(
                    'Rp' +
                    totalOutstanding.toLocaleString('id-ID')
                );

        }


        /*
         * =========================================================
         * PREPARE SUBMIT
         * =========================================================
         *
         * DataTables pagination/search dapat mengeluarkan row
         * yang tidak sedang ditampilkan dari DOM.
         *
         * Sebelum ASP.NET melakukan postback:
         *
         * 1. Clear search
         * 2. Tampilkan semua row
         * 3. Restore semua checkbox yang terpilih
         *
         * Dengan demikian GetSelectedDetails() di code-behind
         * tetap dapat membaca checkbox dari semua halaman.
         */

        function prepareExecutingSubmit() {

            var tableId =
                '#<%= GRData.ClientID %>';

            var $table =
                $(tableId);

            if (!$table.length) {

                return true;

            }

            if (!$.fn.DataTable.isDataTable(tableId)) {

                return true;

            }

            var dt =
                $table.DataTable();

            /*
             * Tampilkan seluruh row sebelum postback.
             */

            dt
                .search('')
                .columns()
                .search('');

            dt
                .page
                .len(-1)
                .draw(false);

            /*
             * Pastikan semua checkbox yang dipilih kembali
             * ke DOM sebelum ASP.NET melakukan postback.
             */

            restoreExecutingSelection();

            updateExecutingSummary();

            return true;

        }


        /*
         * =========================================================
         * NUMBER PARSER
         * =========================================================
         */

        function parseExecutingNumber(value) {

            value =
                $.trim(value || '');

            if (!value) {

                return 0;

            }

            value =
                value
                    .replace(/\./g, '')
                    .replace(/,/g, '.');

            var result =
                parseFloat(value);

            return isNaN(result)
                ? 0
                : result;

        }


        /*
         * =========================================================
         * SWEET ALERT
         * =========================================================
         */

        function SweetAlert(errMsg) {

            setTimeout(function () {

                swal({

                    title: errMsg,

                    showConfirmButton: false,

                    timer: 3000

                }).catch(swal.noop);

            }, 100);

        }


        /*
         * =========================================================
         * WARNING ALERT
         * =========================================================
         */

        function WarningAlert(errMsg) {

            setTimeout(function () {

                swal({

                    title: errMsg,

                    type: 'warning',

                    showConfirmButton: false,

                    timer: 3000

                }).catch(swal.noop);

            }, 100);

        }

    </script>

</head>


<body>

    <form id="form1" runat="server">

        <asp:ScriptManager
            ID="ScriptManager1"
            runat="server">
        </asp:ScriptManager>


        <!-- ================================================= -->
        <!-- CONTAINER -->
        <!-- ================================================= -->
        <div class="container-fluid">


            <!-- ================================================= -->
            <!-- PAGE TITLE -->
            <!-- ================================================= -->

            <div class="row">

                <div class="col-sm-12">

                    <div class="page-title-box">

                        <div class="btn-group pull-right">

                            <ol class="breadcrumb hide-phone p-0 m-0">

                                <li class="breadcrumb-item">

                                    <a href="#">Smart
                                    </a>

                                </li>

                                <li class="breadcrumb-item">

                                    <a href="#">Pembiayaan
                                    </a>

                                </li>

                                <li class="breadcrumb-item active">Pengajuan Executing

                                </li>

                            </ol>

                        </div>

                    </div>

                </div>

            </div>

            <!-- ========================================================= -->
            <!-- LIST PENGAJUAN -->
            <!-- ========================================================= -->

            <asp:Panel
                ID="pnlListPengajuan"
                runat="server"
                Visible="true">

                <div class="row m-b-20">

                    <div class="col-md-12 text-left">

                        <asp:Button
                            ID="btnCreatePengajuan"
                            runat="server"
                            Text="Buat Pengajuan"
                            CssClass="btn btn-primary"
                            OnClick="btnCreatePengajuan_Click" />

                    </div>

                </div>

                <div class="row">

                    <div class="col-lg-12">

                        <div class="card-box ribbon-box">

                            <div class="ribbon ribbon-custom">
                                Daftar Pengajuan Executing
                           
                            </div>

                            <div class="table-responsive">

                                <asp:GridView
                                    ID="GRListPengajuan"
                                    runat="server"
                                    CssClass="table table-bordered table-striped table-hover dataTable"
                                    AutoGenerateColumns="False"
                                    ShowHeaderWhenEmpty="True"
                                    UseAccessibleHeader="true"
                                    DataKeyNames="id"
                                    OnRowCommand="GRListPengajuan_RowCommand">

                                    <Columns>

                                        <asp:TemplateField HeaderText="No">

                                            <HeaderStyle
                                                Width="50px"
                                                CssClass="text-center" />

                                            <ItemStyle
                                                HorizontalAlign="Center" />

                                            <ItemTemplate>

                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>

                                        </asp:TemplateField>


                                        <asp:BoundField
                                            DataField="nomor_pengajuan"
                                            HeaderText="Nomor Pengajuan" />

                                        <asp:BoundField
                                            DataField="bank_facility"
                                            HeaderText="Bank Facility" />

                                        <asp:BoundField
                                            DataField="jumlah_noa"
                                            HeaderText="Jumlah NOA"
                                            ItemStyle-HorizontalAlign="Center" />

                                        <asp:BoundField
                                            DataField="total_plafond"
                                            HeaderText="Total Plafond"
                                            DataFormatString="{0:N0}"
                                            ItemStyle-HorizontalAlign="Right" />

                                        <asp:BoundField
                                            DataField="tenor_bulan"
                                            HeaderText="Tenor"
                                            ItemStyle-HorizontalAlign="Center" />

                                        <asp:BoundField
                                            DataField="bunga"
                                            HeaderText="Bunga"
                                            DataFormatString="{0:N2}"
                                            ItemStyle-HorizontalAlign="Right" />

                                        <asp:BoundField
                                            DataField="status_pengajuan_nama"
                                            HeaderText="Status" />

                                        <asp:BoundField
                                            DataField="created_date"
                                            HeaderText="Tanggal"
                                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                        <asp:TemplateField HeaderText="Action">

                                            <HeaderStyle CssClass="text-center" />

                                            <ItemStyle
                                                HorizontalAlign="Center"
                                                Wrap="false" />

                                            <ItemTemplate>

                                                <asp:LinkButton
                                                    ID="btnDetail"
                                                    runat="server"
                                                    CommandName="DETAIL"
                                                    CommandArgument='<%# Eval("id") %>'
                                                    CssClass="btn btn-sm btn-info"
                                                    CausesValidation="false"
                                                    ToolTip="Detail">

                                                    <i class="fa fa-search"></i>

                                                </asp:LinkButton>

                                                &nbsp;

                                                <asp:LinkButton
                                                    ID="btnGenerateKartu"
                                                    runat="server"
                                                    CssClass="btn btn-sm btn-primary"
                                                    CommandName="GENERATE_KARTU"
                                                    CommandArgument='<%# Eval("id") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Kartu Angsuran">

                                                    <i class="fa fa-file-text-o"></i>

                                                </asp:LinkButton>

                                                &nbsp;

                                                <asp:LinkButton
                                                    ID="btnPembayaran"
                                                    runat="server"
                                                    CssClass="btn btn-sm btn-success"
                                                    CommandName="PEMBAYARAN"
                                                    CommandArgument='<%# Eval("id") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Pembayaran">

                                                    <i class="fa fa-money"></i>

                                                </asp:LinkButton>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>

                            </div>

                        </div>

                    </div>

                </div>

            </asp:Panel>


            <asp:Panel
                ID="pnlPengajuan"
                runat="server"
                Visible="false">


                <!-- ================================================= -->
                <!-- HEADER FORM -->
                <!-- ================================================= -->

                <div class="row">


                    <!-- ================================================= -->
                    <!-- LEFT -->
                    <!-- ================================================= -->

                    <div class="col-lg-6 col-md-6">

                        <div class="card-box ribbon-box">

                            <div class="ribbon ribbon-custom">
                                Pengajuan Executing

                           
                            </div>

                            <p class="text-muted font-14 m-b-30"></p>


                            <!-- KEPADA -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Kepada

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtKepada"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Kepada">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- JABATAN -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Jabatan

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtJabatan1"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Jabatan">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- BANK -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Bank Facility

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:DropDownList
                                                ID="ddlBank"
                                                runat="server"
                                                CssClass="form-control selectpicker">
                                            </asp:DropDownList>

                                        </div>

                                    </div>

                                </div>

                            </div>



                            <!-- KEPADA -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Pejabat Koperasi

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtPejabatKoperasi"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Pejabat Koperasi">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- JABATAN -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Jabatan

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtJabatanPejabatKoperasi"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Jabatan Pejabat Koperasi">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- PERIHAL -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Perihal

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtPerihal"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Perihal">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- NO FASILITAS -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            No. Pengajuan Fasilitas 
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtNoFasilitas"
                                                runat="server"
                                                CssClass="form-control"
                                                ReadOnly="true"
                                                placeholder="No. Pengajuan Fasilitas">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                        </div>

                    </div>


                    <!-- ================================================= -->
                    <!-- RIGHT -->
                    <!-- ================================================= -->

                    <div class="col-lg-6 col-md-6">

                        <div class="card-box ribbon-box">

                            <div class="ribbon ribbon-custom">
                                Kondisi

                           
                            </div>

                            <p class="text-muted font-14 m-b-30"></p>


                            <!-- TUJUAN PEMBIAYAAN -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Tujuan Pembiayaan

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtTujuanPembiayaan"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Tujuan Pembiayaan">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- TENOR -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Tenor 
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtTenor"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Tenor (dalam jumlah bulan)">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- BUNGA -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Bunga

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtBunga"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Bunga 0% p.a">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- SKEMA -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Skema

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtSkema"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Executing">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                            <!-- JAMINAN -->

                            <div class="form-row">

                                <div class="form-group col-md-12">

                                    <div class="row">

                                        <label class="col-md-5 col-form-label">
                                            Jaminan

                                       
                                        </label>

                                        <div class="col-md-7">

                                            <asp:TextBox
                                                ID="txtJaminan"
                                                runat="server"
                                                CssClass="form-control"
                                                placeholder="Cessie Piutang">
                                            </asp:TextBox>

                                        </div>

                                    </div>

                                </div>

                            </div>


                        </div>

                    </div>


                </div>

                <asp:UpdatePanel
                    ID="UpdatePanel1"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>

                        <!-- ================================================= -->
                        <!-- DATA PEMBIAYAAN -->
                        <!-- ================================================= -->

                        <div class="row">

                            <div class="col-lg-12">

                                <div class="card-box ribbon-box">


                                    <div class="ribbon ribbon-custom">
                                        Daftar Piutang 
                                   
                                    </div>


                                    <p class="text-muted font-14 m-b-30">
                                        Pilih data pembiayaan sendiri yang akan diajukan dalam fasilitas executing. 
                                   
                                    </p>

                                    <div class="table-responsive">

                                        <asp:GridView
                                            ID="GRData"
                                            runat="server"
                                            CssClass="table table-bordered table-striped table-hover dataTable"
                                            AutoGenerateColumns="False"
                                            ShowHeaderWhenEmpty="True"
                                            UseAccessibleHeader="true"
                                            DataKeyNames="NOA,Plafond,SisaOS"
                                            OnRowDataBound="GRData_RowDataBound">

                                            <Columns>

                                                <asp:TemplateField HeaderText="">

                                                    <HeaderStyle Width="40px" CssClass="text-center" />
                                                    <ItemStyle HorizontalAlign="Center" />

                                                    <HeaderTemplate>

                                                        <asp:CheckBox
                                                            ID="chkSelectAll"
                                                            runat="server" />

                                                    </HeaderTemplate>


                                                    <ItemTemplate>

                                                        <asp:CheckBox
                                                            ID="chkSelect"
                                                            runat="server" />

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="No">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Center" />

                                                    <ItemTemplate>

                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>

                                                </asp:TemplateField>


                                                <asp:TemplateField
                                                    HeaderText="NOA">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Left" />

                                                    <ItemTemplate>
                                                        <%--NOA = no_rekening--%>
                                                        <asp:Label
                                                            ID="lblnoa"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "NOA") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Cabang">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Left" />

                                                    <ItemTemplate>
                                                        <%--NOA = no_rekening--%>
                                                        <asp:Label
                                                            ID="lblcabang"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "Cabang") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Nama Nasabah">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Left" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblNamaNasabah"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "NamaNasabah") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="No SK">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Left" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblNoSK"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "NoSK") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Tgl Lahir">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Center" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblTglLahir"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "TglLahir", "{0:dd/MM/yyyy}") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Nominal Gaji">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Right" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblNominalGaji"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "NominalGaji", "{0:N0}") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Plafond">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Right" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblPlafond"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "Plafond", "{0:N0}") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Sisa OS">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Right" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblSisaOS"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "SisaOS", "{0:N0}") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Sisa JK">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Center" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblSisaJK"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "SisaJK") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField
                                                    HeaderText="Keterangan">

                                                    <HeaderStyle
                                                        Height="30px"
                                                        CssClass="text-center" />

                                                    <ItemStyle
                                                        HorizontalAlign="Left" />

                                                    <ItemTemplate>

                                                        <asp:Label
                                                            ID="lblKeterangan"
                                                            runat="server"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "Keterangan") %>'>
                                                        </asp:Label>

                                                    </ItemTemplate>

                                                </asp:TemplateField>


                                            </Columns>

                                        </asp:GridView>

                                    </div>

                                    <div class="row">

                                        <div class="col-md-5 offset-md-7">

                                            <div class="card-box bg-light">


                                                <!-- TOTAL NOA -->

                                                <div class="row">

                                                    <div class="col-7">

                                                        <strong>Total NOA
                                                        </strong>

                                                    </div>

                                                    <div class="col-5 text-right">

                                                        <asp:Label
                                                            ID="lblTotalNOA"
                                                            runat="server"
                                                            Text="0">
                                                        </asp:Label>

                                                    </div>

                                                </div>

                                                <div class="row">

                                                    <div class="col-7">

                                                        <strong>Total Plafond
                                                        </strong>

                                                    </div>

                                                    <div class="col-5 text-right">

                                                        <asp:Label
                                                            ID="lblTotalPlafon"
                                                            runat="server"
                                                            Text="Rp0">
                                                        </asp:Label>

                                                    </div>

                                                </div>

                                                <div class="row">

                                                    <div class="col-7">

                                                        <strong>Total Sisa OS
                                                        </strong>

                                                    </div>

                                                    <div class="col-5 text-right">

                                                        <asp:Label
                                                            ID="lblTotalOutstanding"
                                                            runat="server"
                                                            Text="Rp0">
                                                        </asp:Label>

                                                    </div>

                                                </div>


                                            </div>

                                        </div>

                                    </div>


                                    <div class="row">
                                        <div class="col-md-12 text-right">

                                            <asp:Button
                                                ID="btnKembaliList"
                                                runat="server"
                                                Text="Kembali"
                                                CssClass="btn btn-secondary"
                                                OnClick="btnKembaliList_Click" />

                                            <asp:Button
                                                ID="btnAjukan"
                                                runat="server"
                                                Text="Ajukan Executing"
                                                CssClass="btn btn-primary"
                                                Style="margin-left: 5px;"
                                                OnClientClick="return prepareExecutingSubmit();"
                                                OnClick="btnAjukan_Click" />

                                        </div>
                                    </div>


                                </div>

                            </div>

                        </div>

                    </ContentTemplate>

                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnKembaliList" />
                        <asp:PostBackTrigger ControlID="btnAjukan" />
                    </Triggers>

                </asp:UpdatePanel>


            </asp:Panel>

        </div>

    </form>

</body>

</html>
