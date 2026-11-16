<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PembayaranAngsuran.aspx.cs" Inherits="AR_Executing_PembayaranAngsuran" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Pembayaran Angsuran</title>

    <link href="/assets/css/bootstrap.min.css" rel="stylesheet" />
    <link href="/assets/css/style.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.8/css/dataTables.bootstrap4.min.css" rel="stylesheet" />

    <script src="/assets/js/jquery.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.8/js/dataTables.bootstrap4.min.js"></script>
    <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>

    <style type="text/css">
        .summary-box {
            border: 1px solid #eee;
            padding: 15px;
            background: #fafafa;
        }

        .table-scroll {
            overflow-x: auto;
        }

        .amount {
            text-align: right;
            white-space: nowrap;
        }

        .selected-row {
            background-color: #eaf4ff !important;
        }

        .disabled-row {
            opacity: .65;
            cursor: not-allowed !important;
        }

        #tblPengajuan,
        #tblAngsuran {
            width: 100% !important;
        }
    </style>

    <style type="text/css">
        .approval-summary {
            margin-bottom: 24px;
        }

        .summary-card {
            height: 100%;
            border: 1px solid #e5e9ef;
            border-radius: 10px;
            background: #ffffff;
            box-shadow: 0 2px 8px rgba(25, 42, 70, .04);
            overflow: hidden;
        }

        .summary-card-header {
            padding: 12px 16px;
            background: linear-gradient(135deg, #f7f9fc, #eef3f8);
            border-bottom: 1px solid #e5e9ef;
            color: #344054;
            font-size: 13px;
            font-weight: 700;
            letter-spacing: .2px;
        }

        .summary-card-body {
            padding: 16px;
        }

        .summary-item {
            min-height: 58px;
            padding: 10px 12px;
            border: 1px solid #edf0f5;
            border-radius: 8px;
            background: #fbfcfe;
        }

        .summary-label {
            display: block;
            margin-bottom: 5px;
            color: #7b8794;
            font-size: 11px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: .45px;
        }

        .summary-value {
            display: block;
            color: #253858;
            font-size: 15px;
            font-weight: 700;
            line-height: 1.35;
            word-break: break-word;
        }

            .summary-value.money {
                color: #176b87;
            }

        .journal-card {
            border: 1px solid #e5e9ef;
            border-radius: 10px;
            background: #fff;
            box-shadow: 0 2px 10px rgba(25, 42, 70, .05);
            overflow: hidden;
        }

        .journal-card-title {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            padding: 15px 18px;
            background: linear-gradient(135deg, #f7f9fc, #edf2f7);
            border-bottom: 1px solid #e2e8f0;
            color: #253858;
            font-size: 16px;
            font-weight: 700;
        }

        .journal-card-subtitle {
            color: #8a94a6;
            font-size: 11px;
            font-weight: 500;
        }

        .journal-panel {
            height: 100%;
            border: 1px solid #e1e7ef;
            border-radius: 9px;
            overflow: hidden;
            background: #fff;
        }

        .journal-panel-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            padding: 13px 15px;
            font-size: 14px;
            font-weight: 700;
        }

        .journal-debit-header {
            color: #174a86;
            background: linear-gradient(135deg, #eaf3ff, #dcecff);
            border-bottom: 1px solid #c9def8;
        }

        .journal-credit-header {
            color: #17633f;
            background: linear-gradient(135deg, #eaf8f0, #dcf2e6);
            border-bottom: 1px solid #c7e7d4;
        }

        .journal-table {
            width: 100%;
            min-height: 78px;
            margin-bottom: 0 !important;
            font-size: 12px;
        }

            .journal-table th,
            .journal-table td {
                padding: 9px 10px !important;
                vertical-align: middle !important;
                border-color: #e9edf3 !important;
            }

            .journal-table th {
                color: #596579;
                background: #f8fafc;
                font-size: 11px;
                font-weight: 700;
                text-transform: uppercase;
                letter-spacing: .25px;
            }

            .journal-table td {
                color: #344054;
            }

                .journal-table td:last-child,
                .journal-table th:last-child {
                    text-align: right;
                    white-space: nowrap;
                }

        .journal-total {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 12px 15px;
            font-size: 13px;
            font-weight: 700;
        }

        .journal-debit-total {
            color: #174a86;
            background: #edf5ff;
            border-top: 1px solid #d7e7fb;
        }

        .journal-credit-total {
            color: #17633f;
            background: #edf9f2;
            border-top: 1px solid #d5ecdf;
        }

        .journal-status {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-top: 18px;
            padding: 14px 17px;
            border: 1px solid #cde7d5;
            border-radius: 9px;
            background: #f2fbf5;
        }

        .journal-status-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 36px;
            height: 36px;
            flex: 0 0 36px;
            border-radius: 50%;
            background: #d9f2e1;
            color: #21864b;
            font-size: 17px;
        }

        .journal-status-title {
            color: #216e40;
            font-size: 14px;
            font-weight: 700;
        }

        .journal-status-description {
            margin-top: 3px;
            color: #63816d;
            font-size: 12px;
        }

        .journal-actions {
            display: flex;
            justify-content: flex-end;
            gap: 8px;
            margin-top: 22px;
            padding-top: 16px;
            border-top: 1px solid #edf0f5;
        }

            .journal-actions .btn {
                min-width: 92px;
                border-radius: 6px;
                font-weight: 600;
            }

        @media (max-width: 767px) {
            .journal-card-title,
            .journal-panel-header {
                align-items: flex-start;
                flex-direction: column;
            }

            .journal-table {
                font-size: 11px;
            }

            .summary-value {
                font-size: 14px;
            }
        }
    </style>

    <script type="text/javascript">
        function WarningAlert(message) {
            if (typeof swal === 'function') {
                swal({
                    title: 'Peringatan',
                    text: message,
                    icon: 'warning',
                    button: 'OK'
                });
            } else {
                alert(message);
            }
        }

        function SweetAlert(message) {
            if (typeof swal === 'function') {
                swal({
                    title: 'Berhasil',
                    text: message,
                    icon: 'success',
                    button: 'OK'
                });
            } else {
                alert(message);
            }
        }

        function money(value) {
            var number = parseFloat(value || 0);

            if (isNaN(number)) {
                number = 0;
            }

            return 'Rp' + Math.round(number).toLocaleString('id-ID');
        }

        function parseMoneyValue(value) {
            if (value === null || value === undefined) {
                return 0;
            }

            value = String(value).trim();

            if (!value) {
                return 0;
            }

            /*
             * Data dari database dapat berupa:
             *   15.260.000
             *   15260000
             *   15260000.00
             *
             * Untuk attribute HTML dari Eval(), gunakan parser yang
             * dapat menangani format Indonesia maupun decimal SQL.
             */
            if (value.indexOf('.') >= 0 && value.indexOf(',') >= 0) {
                value = value.replace(/\./g, '').replace(',', '.');
            } else if (/^\d{1,3}(\.\d{3})+(,\d+)?$/.test(value)) {
                value = value.replace(/\./g, '').replace(',', '.');
            } else if (value.indexOf(',') >= 0) {
                value = value.replace(',', '.');
            }

            var result = Number(value);
            return isNaN(result) ? 0 : result;
        }

        function getAngsuranRowByNomor(nomorAngsuran) {
            if (!nomorAngsuran) {
                return $();
            }

            if ($.fn.DataTable && $.fn.DataTable.isDataTable('#tblAngsuran')) {
                var table = $('#tblAngsuran').DataTable();
                var nodes = $(table.rows().nodes());

                return nodes.filter(function () {
                    return String($(this).attr('data-nomor-angsuran')) === String(nomorAngsuran);
                }).first();
            }

            return $('#tblAngsuran tbody tr').filter(function () {
                return String($(this).attr('data-nomor-angsuran')) === String(nomorAngsuran);
            }).first();
        }

        function clearSelectedAngsuran() {
            $('#tblAngsuran tbody tr').removeClass('selected-row');

            $('#<%= hfIdKartuAngsuran.ClientID %>').val('');
            $('#<%= hfNomorAngsuran.ClientID %>').val('');
            $('#txtTanggalJatuhTempo').val('');
            $('#txtPokok').val('');
            $('#txtBunga').val('');
            $('#txtDenda').val('');
            $('#txtSudahBayar').val('');
            $('#txtSisa').val('');
            $('#txtNominalBayar').val('');

            $('#paymentPanel').hide();
            $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', true);
            $('#<%= btnSimpan.ClientID %>').prop('disabled', true);

            $('#<%= pnlJournalPreview.ClientID %>').hide();
        }

        function populatePaymentPanel(row) {
            var jatuhTempo = $(row).attr('data-jatuh-tempo') || '';
            var pokok = parseMoneyValue($(row).attr('data-pokok'));
            var bunga = parseMoneyValue($(row).attr('data-bunga'));
            var denda = parseMoneyValue($(row).attr('data-denda'));
            var sudahBayar = parseMoneyValue($(row).attr('data-sudah-bayar'));

            /*
             * Sisa kewajiban adalah nilai turunan:
             * total kewajiban - total yang sudah dibayar.
             * Jangan menjadikan textbox client sebagai sumber kebenaran.
             */
            var totalKewajiban = pokok + bunga + denda;
            var sisa = totalKewajiban - sudahBayar;

            if (sisa < 0) {
                sisa = 0;
            }

            $('#txtTanggalJatuhTempo').val(jatuhTempo);
            $('#txtPokok').val(money(pokok));
            $('#txtBunga').val(money(bunga));
            $('#txtDenda').val(money(denda));
            $('#txtSudahBayar').val(money(sudahBayar));
            $('#txtSisa').val(money(sisa));
            $('#txtNominalBayar').val(sisa > 0 ? money(sisa) : '');
            $('#txtNominalBayar').attr('data-max', String(sisa));

            if (sisa <= 0) {
                $('#paymentPanel').hide();
                $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', true);
                $('#<%= btnSimpan.ClientID %>').prop('disabled', true);
                return false;
            }

            $('#paymentPanel').show();
            $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', false);

            return true;
        }

        function selectAngsuran(row, idKartu, nomorAngsuran) {
            var $row = $(row);

            var pokok = parseMoneyValue($row.attr('data-pokok'));
            var bunga = parseMoneyValue($row.attr('data-bunga'));
            var denda = parseMoneyValue($row.attr('data-denda'));
            var sudahBayar = parseMoneyValue($row.attr('data-sudah-bayar'));
            var totalKewajiban = pokok + bunga + denda;
            var sisa = Math.max(0, totalKewajiban - sudahBayar);
            var status = String($row.attr('data-status') || '').toUpperCase();

            if (sisa <= 0 || status === 'LUNAS') {
                clearSelectedAngsuran();
                WarningAlert(
                    status === 'LUNAS'
                        ? 'Angsuran ini sudah lunas.'
                        : 'Angsuran ini tidak memiliki sisa kewajiban.'
                );
                return false;
            }

            $('#tblAngsuran tbody tr').removeClass('selected-row');
            $row.addClass('selected-row');

            $('#<%= hfIdKartuAngsuran.ClientID %>').val(idKartu || '');
            $('#<%= hfNomorAngsuran.ClientID %>').val(nomorAngsuran || '');

            $('#<%= pnlJournalPreview.ClientID %>').hide();
            $('#<%= btnSimpan.ClientID %>').prop('disabled', true);

            populatePaymentPanel($row);
            return false;
        }

        function markNonPayableRows() {
            var rows = $();

            if ($.fn.DataTable && $.fn.DataTable.isDataTable('#tblAngsuran')) {
                rows = $($('#tblAngsuran').DataTable().rows().nodes());
            } else {
                rows = $('#tblAngsuran tbody tr');
            }

            rows.each(function () {
                var $row = $(this);
                var pokok = parseMoneyValue($row.attr('data-pokok'));
                var bunga = parseMoneyValue($row.attr('data-bunga'));
                var denda = parseMoneyValue($row.attr('data-denda'));
                var sudahBayar = parseMoneyValue($row.attr('data-sudah-bayar'));
                var status = String($row.attr('data-status') || '').toUpperCase();
                var sisa = Math.max(0, pokok + bunga + denda - sudahBayar);

                if (sisa <= 0 || status === 'LUNAS') {
                    $row.addClass('disabled-row');
                } else {
                    $row.removeClass('disabled-row');
                }
            });
        }

        function restoreSelectedAngsuran() {
            var nomorAngsuran = $('#<%= hfNomorAngsuran.ClientID %>').val();

            if (!nomorAngsuran) {
                $('#paymentPanel').hide();
                $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', true);
                return;
            }

            var $row = getAngsuranRowByNomor(nomorAngsuran);

            if (!$row.length) {
                $('#paymentPanel').hide();
                $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', true);
                return;
            }

            $('#tblAngsuran tbody tr').removeClass('selected-row');
            $row.addClass('selected-row');
            populatePaymentPanel($row);
        }

        function validatePayment() {
            var idKartu = $('#<%= hfIdKartuAngsuran.ClientID %>').val();

            if (!idKartu) {
                WarningAlert('Pilih angsuran terlebih dahulu.');
                return false;
            }

            var nomorAngsuran = $('#<%= hfNomorAngsuran.ClientID %>').val();

            if (!nomorAngsuran) {
                WarningAlert('Nomor angsuran tidak valid.');
                return false;
            }

            var $row = getAngsuranRowByNomor(nomorAngsuran);

            if (!$row.length) {
                WarningAlert('Detail angsuran yang dipilih tidak ditemukan.');
                return false;
            }

            var pokok = parseMoneyValue($row.attr('data-pokok'));
            var bunga = parseMoneyValue($row.attr('data-bunga'));
            var denda = parseMoneyValue($row.attr('data-denda'));
            var sudahBayar = parseMoneyValue($row.attr('data-sudah-bayar'));
            var sisa = Math.max(0, pokok + bunga + denda - sudahBayar);

            if (sisa <= 0) {
                WarningAlert('Sisa kewajiban angsuran harus lebih besar dari 0.');
                return false;
            }

            var coaBank = $('#<%= ddlCoaBank.ClientID %>').val();

            if (!coaBank) {
                WarningAlert('COA Bank wajib dipilih.');
                return false;
            }

            var tanggalBayar = $('#<%= txtTanggalBayar.ClientID %>').val();

            if (!tanggalBayar) {
                WarningAlert('Tanggal pembayaran wajib diisi.');
                return false;
            }

            /* Nominal harus selalu sama dengan sisa kewajiban. */
            $('#txtNominalBayar').val(money(sisa));

            return true;
        }

        $(function () {
            var angsuranTable = null;

            if ($.fn.DataTable) {
                if (!$.fn.DataTable.isDataTable('#tblPengajuan')) {
                    $('#tblPengajuan').DataTable({
                        pageLength: 10,
                        ordering: true,
                        searching: true
                    });
                }

                if (!$.fn.DataTable.isDataTable('#tblAngsuran')) {
                    angsuranTable = $('#tblAngsuran').DataTable({
                        pageLength: 12,
                        ordering: true,
                        searching: false,
                        drawCallback: function () {
                            markNonPayableRows();
                            restoreSelectedAngsuran();
                        }
                    });
                } else {
                    angsuranTable = $('#tblAngsuran').DataTable();
                }
            }

            $('#txtNominalBayar').prop('readonly', true);

            /*
             * Preview hanya aktif setelah angsuran valid dipilih.
             * Simpan hanya aktif setelah server menghasilkan preview
             * journal yang balance.
             */
            $('#<%= btnPreviewJournal.ClientID %>').prop('disabled', true);

            markNonPayableRows();
            restoreSelectedAngsuran();
        });
    </script>
</head>

<body>
    <form id="form1" runat="server">

        <div class="container-fluid">
            <div class="card-box">

                <h4>Pembayaran Angsuran</h4>
                <hr />

                <asp:HiddenField ID="hfIdPengajuan" runat="server" />
                <asp:HiddenField ID="hfIdKartuAngsuran" runat="server" />
                <asp:HiddenField ID="hfNomorAngsuran" runat="server" />

                <div class="row">
                    <div class="col-md-3">
                        <label>Nomor Pengajuan</label>
                        <asp:TextBox ID="txtNomorPengajuan"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3">
                        <label>Koperasi</label>
                        <asp:TextBox ID="txtKoperasi"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3">
                        <label>Total NOA</label>
                        <asp:TextBox ID="txtTotalNOA"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3">
                        <label>Total Realisasi Bank</label>
                        <asp:TextBox ID="txtPlafon"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>
                </div>

                <br />

                <div class="table-scroll">
                    <table id="tblAngsuran"
                        class="table table-bordered table-striped">

                        <thead>
                            <tr>
                                <th>No</th>
                                <th>Angsuran</th>
                                <th>Jatuh Tempo</th>
                                <th>Pokok</th>
                                <th>Bunga</th>
                                <th>Denda</th>
                                <th>Total Kewajiban</th>
                                <th>Sudah Bayar</th>
                                <th>Sisa</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptAngsuran" runat="server" OnItemCommand="rptAngsuran_ItemCommand">
                                <ItemTemplate>
                                    <tr
                                        onclick="selectAngsuran(this, '<%# Eval("id_kartu_angsuran") %>', '<%# Eval("nomor_angsuran") %>');"
                                        style="cursor: pointer;"
                                        data-jatuh-tempo="<%# Eval("tanggal_jatuh_tempo") %>"
                                        data-pokok="<%# Eval("pokok") %>"
                                        data-bunga="<%# Eval("bunga") %>"
                                        data-denda="<%# Eval("denda") %>"
                                        data-sudah-bayar="<%# Eval("sudah_bayar") %>"
                                        data-sisa="<%# Eval("sisa") %>"
                                        data-nomor-angsuran="<%# Eval("nomor_angsuran") %>"
                                        data-status="<%# Eval("status") %>" 
                                        data-referensi="<%# Eval("no_referensi") %>" >

                                        <td>
                                            <%# Container.ItemIndex + 1 %>
                                        </td>

                                        <td>
                                            <%# Eval("nomor_angsuran") %>
                                        </td>

                                        <td>
                                            <%# Eval("tanggal_jatuh_tempo") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("pokok", "{0:N0}") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("bunga", "{0:N0}") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("denda", "{0:N0}") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("total_kewajiban", "{0:N0}") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("sudah_bayar", "{0:N0}") %>
                                        </td>

                                        <td class="amount">
                                            <%# Eval("sisa", "{0:N0}") %>
                                        </td>

                                        <td>
                                            <%# Eval("status") %>
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="btnCetakJournal"
                                                runat="server"
                                                CommandName="CETAK_JOURNAL"
                                                CommandArgument='<%# Eval("id_kartu_angsuran") + "|" + Eval("nomor_angsuran") + "|" + Eval("no_referensi") %>'
                                                CssClass="btn btn-sm btn-primary"
                                                Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("no_referensi"))) %>'
                                                CausesValidation="false"
                                                OnClientClick="event.stopPropagation();" >
                                                <i class="fa fa-book"></i> Cetak Journal
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                <hr />

                <hr />

                <asp:Panel ID="pnlJournalPreview" runat="server" Visible="false">

                    <div class="journal-card">

                        <div class="journal-card-title">
                            <span>Preview Journal Pembayaran</span>
                            <span class="journal-card-subtitle">Journal Executing
                                </span>
                        </div>

                        <div class="row">

                            <div class="col-md-6">
                                <div class="journal-panel">

                                    <div class="journal-panel-header journal-debit-header">
                                        <span>Debit</span>
                                    </div>

                                    <asp:GridView
                                        ID="GRJournalDebit"
                                        runat="server"
                                        AutoGenerateColumns="false"
                                        CssClass="table table-bordered journal-table"
                                        EmptyDataText="Tidak ada jurnal debit.">

                                        <Columns>
                                            <asp:BoundField
                                                DataField="KodeGL"
                                                HeaderText="COA" />

                                            <asp:BoundField
                                                DataField="NamaGL"
                                                HeaderText="Nama COA" />

                                            <asp:BoundField
                                                DataField="Keterangan"
                                                HeaderText="Keterangan" />

                                            <asp:BoundField
                                                DataField="Debit"
                                                HeaderText="Debit"
                                                DataFormatString="{0:N0}" />
                                        </Columns>

                                    </asp:GridView>

                                    <div class="journal-total journal-debit-total">
                                        <span>Total Debit</span>
                                        <asp:Label
                                            ID="lblJournalTotalDebit"
                                            runat="server"
                                            Text="0" />
                                    </div>

                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="journal-panel">

                                    <div class="journal-panel-header journal-credit-header">
                                        <span>Credit</span>
                                    </div>

                                    <asp:GridView
                                        ID="GRJournalCredit"
                                        runat="server"
                                        AutoGenerateColumns="false"
                                        CssClass="table table-bordered journal-table"
                                        EmptyDataText="Tidak ada jurnal kredit.">

                                        <Columns>
                                            <asp:BoundField
                                                DataField="KodeGL"
                                                HeaderText="COA" />

                                            <asp:BoundField
                                                DataField="NamaGL"
                                                HeaderText="Nama COA" />

                                            <asp:BoundField
                                                DataField="Keterangan"
                                                HeaderText="Keterangan" />

                                            <asp:BoundField
                                                DataField="Credit"
                                                HeaderText="Credit"
                                                DataFormatString="{0:N0}" />
                                        </Columns>

                                    </asp:GridView>

                                    <div class="journal-total journal-credit-total">
                                        <span>Total Credit</span>
                                        <asp:Label
                                            ID="lblJournalTotalCredit"
                                            runat="server"
                                            Text="0" />
                                    </div>

                                </div>
                            </div>

                        </div>

                        <div class="journal-status">
                            <div class="journal-status-icon">
                                ✓
                               
                            </div>

                            <div>
                                <div class="journal-status-title">
                                    <asp:Label
                                        ID="lblJournalBalanceStatus"
                                        runat="server"
                                        Text="Status: BELUM DIHITUNG" />
                                </div>

                                <div class="journal-status-description">
                                    <asp:Label
                                        ID="lblJournalBalanceDescription"
                                        runat="server"
                                        Text="Silakan lakukan preview journal." />
                                </div>
                            </div>
                        </div>

                    </div>

                </asp:Panel>

                <br />

                <div id="paymentPanel">

                    <h5>Input Pembayaran</h5>

                    <div class="summary-box">
                        <div class="row">
                            <div class="col-md-3">
                                <label>Jatuh Tempo</label>
                                <input type="text"
                                    id="txtTanggalJatuhTempo"
                                    class="form-control"
                                    readonly="readonly" />
                            </div>

                            <div class="col-md-3">
                                <label>Pokok</label>
                                <input type="text"
                                    id="txtPokok"
                                    class="form-control amount"
                                    readonly="readonly" />
                            </div>

                            <div class="col-md-3">
                                <label>Bunga</label>
                                <input type="text"
                                    id="txtBunga"
                                    class="form-control amount"
                                    readonly="readonly" />
                            </div>

                            <div class="col-md-3">
                                <label>Denda</label>
                                <input type="text"
                                    id="txtDenda"
                                    class="form-control amount"
                                    readonly="readonly" />
                            </div>
                        </div>

                        <br />

                        <div class="row">
                            <div class="col-md-4">
                                <label>Sudah Dibayar</label>
                                <input type="text"
                                    id="txtSudahBayar"
                                    class="form-control amount"
                                    readonly="readonly" />
                            </div>

                            <div class="col-md-4">
                                <label>Sisa Kewajiban</label>
                                <input type="text"
                                    id="txtSisa"
                                    class="form-control amount"
                                    readonly="readonly" />
                            </div>

                            <div class="col-md-4">
                                <label>Bank <span class="text-danger">*</span> </label>

                                <asp:DropDownList
                                    ID="ddlCoaBank"
                                    runat="server"
                                    CssClass="form-control"
                                    AppendDataBoundItems="true">

                                    <asp:ListItem Text="-- Pilih Bank --" Value="" />

                                </asp:DropDownList>
                            </div>

                            <div class="col-md-4">
                                <label>Tanggal Pembayaran</label>
                                <asp:TextBox ID="txtTanggalBayar"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="Date" />
                            </div>
                        </div>

                        <br />

                        <div class="row">
                            <div class="col-md-4">
                                <label>Nominal Pembayaran</label>
                                <asp:TextBox ID="txtNominalBayar"
                                    runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control"
                                    ReadOnly="true"
                                    placeholder="Pilih baris angsuran" />
                                <small class="form-text text-muted">Nominal otomatis mengikuti angsuran yang dipilih.
                                </small>
                            </div>

                            <div class="col-md-4">
                                <label>No. Bukti/Referensi</label>

                                <asp:TextBox
                                    ID="txtNoReferensi"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Nomor bukti/reference pembayaran" />
                            </div>

                            <div class="col-md-8">
                                <label>Keterangan</label>
                                <asp:TextBox ID="txtKeterangan"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine"
                                    Rows="2" />
                            </div>
                        </div>
                    </div>

                    <br />

                    <div class="text-right">
                        <asp:Button ID="btnKembali"
                            runat="server"
                            Text="Kembali"
                            CssClass="btn btn-secondary"
                            OnClientClick="history.back(); return false;" />

                        <%--<asp:Button
                            ID="btnPreviewJournal"
                            runat="server"
                            Text="Preview Journal"
                            CssClass="btn btn-info"
                            OnClick="btnPreviewJournal_Click" />--%>

                        <asp:Button
                            ID="btnPreviewJournal"
                            runat="server"
                            Text="Preview Journal"
                            CssClass="btn btn-info"
                            OnClick="btnPreviewJournal_Click"
                            CausesValidation="false"
                            UseSubmitBehavior="false" />

                        <%--<asp:Button ID="btnSimpan"
                            runat="server"
                            Text="Simpan Pembayaran"
                            CssClass="btn btn-success"
                            OnClick="btnSimpan_Click"
                            OnClientClick="return validatePayment();" />--%>

                        <asp:Button
                            ID="btnSimpan"
                            runat="server"
                            Text="Simpan Pembayaran"
                            CssClass="btn btn-success"
                            Enabled="false"
                            OnClick="btnSimpan_Click"
                            OnClientClick="return validatePayment();" />

                    </div>

                </div>

            </div>
        </div>

    </form>
</body>
</html>
