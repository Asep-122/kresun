<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ApprovalExecuting.aspx.cs" Inherits="AR_Executing_ApprovalExecuting" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Approval Pembiayaan Executing</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />
    <link href="/assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/icons.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/style.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/jquery-ui.css" rel="stylesheet" />
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .dataTables_wrapper { width: 100%; overflow: visible; }
        .dataTables_scroll { width: 100%; }
        .dataTables_scrollBody { overflow-x: auto !important; }
        .dataTables_scrollHeadInner, .dataTables_scrollHeadInner table { width: 100% !important; }
        .dataTables_filter, .dataTables_length { margin-bottom: 10px; }
        .approval-readonly { background-color: #f7f7f7; }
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
        function pageLoad() { initApprovalDataTables(); }
        function ensureDataTableHeader(tableId) {
            var $table = $(tableId);
            if (!$table.length || $table.children('thead').length) return;
            var $tbody = $table.children('tbody');
            if (!$tbody.length) return;
            var $headerRow = $tbody.children('tr').first();
            if (!$headerRow.length || !$headerRow.children('th').length) return;
            var $thead = $('<thead></thead>');
            $thead.append($headerRow);
            $table.prepend($thead);
        }
        function initApprovalDataTables() {
            initApprovalDataTable('#<%= GRListApproval.ClientID %>', 'Cari pengajuan approval...');
            initApprovalDataTable('#<%= GRDetailNOA.ClientID %>', 'Cari data nasabah...');
        }
        function initApprovalDataTable(tableId, placeholder) {
            var $table = $(tableId);
            if (!$table.length) return;
            ensureDataTableHeader(tableId);
            if ($.fn.DataTable.isDataTable(tableId)) return;
            $table.css('width', '100%');
            $table.DataTable({ searching: true, paging: true, ordering: false, info: true, lengthChange: true, pageLength: 10, lengthMenu: [[10,25,50,100],[10,25,50,100]], scrollX: true, autoWidth: false, language: { search: '', searchPlaceholder: placeholder } });
        }

        function WarningAlert(message) {
            if (typeof Sweetalert2 !== 'undefined') {
                Sweetalert2({
                    title: 'Peringatan',
                    text: message,
                    type: 'warning',
                    confirmButtonText: 'OK',
                    allowOutsideClick: false,
                    allowEscapeKey: false
                });
            } else {
                alert(message);
            }
        }

        function SweetAlert(message) {
            if (typeof Sweetalert2 !== 'undefined') {
                Sweetalert2({
                    title: 'Berhasil',
                    text: message,
                    type: 'success',
                    confirmButtonText: 'OK',
                    allowOutsideClick: false,
                    allowEscapeKey: false
                });
            } else {
                alert(message);
            }
        }


        function ConfirmAlert(button, message) {
            if (button.dataset.confirmed === 'true') {
                button.dataset.confirmed = 'false';
                return true;
            }

            event.preventDefault();

            swal({
                title: message,
                type: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Ya',
                cancelButtonText: 'Batal'
            }).then(function () {
                button.dataset.confirmed = 'true';
                button.click();
                button.disabled = true;
            });

            return false;
        }

        function ConfirmApprove(button) {
            return ConfirmAlert(
                button,
                'Apakah Anda yakin ingin menyimpan jurnal ini?'
            );
        }

        function ConfirmReject(button) {
            return ConfirmAlert(
                button,
                'Apakah Anda yakin ingin menolak jurnal ini?'
            );
        }


    </script>
</head>
<body>
<form id="form1" runat="server">
    <asp:ScriptManager ID="smMain" runat="server" />
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="page-title-box">
                    <h4 class="page-title">Realisasi Pembiayaan Executing</h4>
                </div>
            </div>
        </div>
        <asp:Panel ID="pnlList" runat="server">
            <div class="row">
                <div class="col-12">
                    <div class="card-box">
                        <div class="row align-items-center mb-3">
                            <div class="col-md-8"><h4 class="header-title mb-0">Daftar Pengajuan Menunggu Approval</h4></div>
                            <div class="col-md-4 text-right"><asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-secondary" OnClick="btnRefresh_Click" /></div>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView ID="GRListApproval" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped table-hover" 
                                OnRowCommand="GRListApproval_RowCommand" EmptyDataText="Tidak ada pengajuan menunggu approval." UseAccessibleHeader="true"
                                DataKeyNames="id,nomor_pengajuan">
                                <Columns>
                                    <asp:BoundField DataField="nomor_pengajuan" HeaderText="Nomor Pengajuan" />
                                    <asp:BoundField DataField="bank_facility" HeaderText="Bank" />
                                    <asp:BoundField DataField="koperasi" HeaderText="Koperasi" />
                                    <asp:BoundField DataField="jumlah_noa" HeaderText="Jumlah NOA" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="total_plafond" HeaderText="Total Plafon" DataFormatString="Rp{0:N0}" />
                                    <asp:BoundField DataField="total_sisa_outstanding" HeaderText="Total Outstanding" DataFormatString="Rp{0:N0}" />
                                    <asp:BoundField DataField="created_date" HeaderText="Tanggal" DataFormatString="{0:dd-MM-yyyy HH:mm}" />
                                    <asp:BoundField DataField="status_pengajuan_nama" HeaderText="Status" />
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDetail" runat="server" CommandName="DETAIL" CommandArgument='<%# Eval("id") %>' CssClass="btn btn-sm btn-primary">
                                                <i class="fa fa-search"></i>
                                            </asp:LinkButton> 
                                            <asp:LinkButton ID="btnCetakJournal" runat="server" CommandName="CETAK_JOURNAL" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CssClass="btn btn-sm btn-primary">
                                                <i class="fa fa-book"></i>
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
        <asp:Panel ID="pnlDetail" runat="server" Visible="false">
            <div class="row"><div class="col-12"><div class="card-box">
                <div class="row align-items-center mb-3"><div class="col-md-8">
                    <h4 class="header-title mb-0">Detail Pengajuan Executing</h4>
                </div>
                    <div class="col-md-4 text-right">
                        <asp:Button ID="btnBack" runat="server" Text="Kembali" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
                    </div>
                </div>
                <asp:HiddenField ID="hfIdPengajuan" runat="server" />
                <div class="row">
                    <asp:HiddenField ID="hfKodeBankFacility" runat="server" />
                    <div class="col-md-4 form-group"><label>Nomor Pengajuan</label><asp:TextBox ID="txtNomorPengajuan" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <div class="col-md-4 form-group"><label>Bank Facility</label><asp:TextBox ID="txtBank" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <%--<div class="col-md-4 form-group"><label>Koperasi</label><asp:TextBox ID="txtKoperasi" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>--%>
                    <%--<div class="col-md-4 form-group"><label>Pejabat Bank</label><asp:TextBox ID="txtPejabatBank" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>--%>
                    <%--<div class="col-md-4 form-group"><label>Perihal</label><asp:TextBox ID="txtPerihal" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>--%>
                    <div class="col-md-4 form-group"><label>Plafon</label><asp:TextBox ID="txtPlafon" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <div class="col-md-4 form-group"><label>Tenor</label><asp:TextBox ID="txtTenor" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <div class="col-md-4 form-group"><label>Bunga</label><asp:TextBox ID="txtBunga" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <div class="col-md-4 form-group"><label>Skema</label><asp:TextBox ID="txtSkema" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                    <div class="col-md-4 form-group"><label>Jaminan</label><asp:TextBox ID="txtJaminan" runat="server" CssClass="form-control approval-readonly" ReadOnly="true" /></div>
                </div>
                <hr />
                <h5 class="mb-3">Detail NOA</h5>
                <div class="table-responsive"><asp:GridView ID="GRDetailNOA" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped table-hover" EmptyDataText="Detail NOA tidak ditemukan." UseAccessibleHeader="true"><Columns>
                    <asp:BoundField DataField="no_rekening" HeaderText="NOA" /><asp:BoundField DataField="nama_nasabah" HeaderText="Nama Nasabah" /><asp:BoundField DataField="no_sk" HeaderText="No SK" /><asp:BoundField DataField="tgl_lahir" HeaderText="Tanggal Lahir" DataFormatString="{0:dd-MM-yyyy}" /><asp:BoundField DataField="nominal_gaji" HeaderText="Nominal Gaji" DataFormatString="Rp{0:N0}" /><asp:BoundField DataField="plafond" HeaderText="Plafon" DataFormatString="Rp{0:N0}" /><asp:BoundField DataField="sisa_outstanding" HeaderText="Sisa Outstanding" DataFormatString="Rp{0:N0}" /><asp:BoundField DataField="sisa_jangka" HeaderText="Sisa Jangka" /><asp:BoundField DataField="keterangan_jaminan" HeaderText="Keterangan Jaminan" />
                </Columns></asp:GridView></div>
                <div class="row">
                    <div class="col-md-4 form-group"><label>No. Persetujuan</label><asp:TextBox ID="txtPersetujuan" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-4 form-group"><label>No. Jaminan</label><asp:TextBox ID="txtNoJaminan" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-4 form-group"><label>Total Realisasi</label><asp:TextBox ID="txtTerRealisasi" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-4 form-group"><label>Realisasi Tenor (Bulan)</label><asp:TextBox ID="txtRealisasiTenor" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-4 form-group"><label>Suku Bunga Annuitas/ thn (%)</label><asp:TextBox ID="txtBungaAnuitas" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-4 form-group"><label>Tanggal Realisasi</label><asp:TextBox ID="txtTglRealisasi" Type="Date" runat="server" CssClass="form-control" /></div>
                    <%-- Nilai calculation tetap tersedia untuk code-behind, tetapi tidak ditampilkan sebagai input. --%>
                    <asp:TextBox ID="txtBankTerimaBersih" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtCashCollateral" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtByNotaris" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtByProvisiBank" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtByProvisiAdmBank" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtByMaterai" runat="server" Style="display:none;" />
                    <asp:TextBox ID="txtHutangExecuting" runat="server" Style="display:none;" />
                </div>
                <div class="form-group"><label>Keterangan</label><asp:TextBox ID="txtKeterangan" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" /></div>

                <asp:Panel ID="pnlJournalPreview" runat="server" CssClass="mt-4">
                    <div class="journal-card">
                        <div class="journal-card-title">
                            <span><i class="fa fa-book mr-2"></i>Journal Preview</span>
                            <span class="journal-card-subtitle">Pencatatan Debit &amp; Credit</span>
                        </div>
                        <div class="p-3">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <div class="journal-panel">
                                        <div class="journal-panel-header journal-debit-header">
                                            <span><i class="fa fa-arrow-circle-down mr-1"></i> Debit (D)</span>
                                            <span><asp:Label ID="lblJournalTotalDebitHeader" runat="server" Text="0" /></span>
                                        </div>
                                        <div class="table-responsive">
                                            <asp:GridView ID="GRJournalDebit" runat="server" AutoGenerateColumns="False" CssClass="table table-hover journal-table" GridLines="None" EmptyDataText="Tidak ada journal Debit." ShowHeaderWhenEmpty="true">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="No." ItemStyle-Width="45px">
                                                        <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="COA" HeaderText="COA" ItemStyle-Width="90px" />
                                                    <asp:BoundField DataField="Keterangan" HeaderText="Keterangan" />
                                                    <asp:BoundField DataField="Debit" HeaderText="Nominal" DataFormatString="{0:N0}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div class="journal-total journal-debit-total">
                                            <span>Total Debit</span>
                                            <span><asp:Label ID="lblJournalTotalDebit" runat="server" Text="0" /></span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <div class="journal-panel">
                                        <div class="journal-panel-header journal-credit-header">
                                            <span><i class="fa fa-arrow-circle-up mr-1"></i> Credit (C)</span>
                                            <span><asp:Label ID="lblJournalTotalCreditHeader" runat="server" Text="0" /></span>
                                        </div>
                                        <div class="table-responsive">
                                            <asp:GridView ID="GRJournalCredit" runat="server" AutoGenerateColumns="False" CssClass="table table-hover journal-table" GridLines="None" EmptyDataText="Tidak ada journal Credit." ShowHeaderWhenEmpty="true">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="No." ItemStyle-Width="45px">
                                                        <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="COA" HeaderText="COA" ItemStyle-Width="90px" />
                                                    <asp:BoundField DataField="Keterangan" HeaderText="Keterangan" />
                                                    <asp:BoundField DataField="Credit" HeaderText="Nominal" DataFormatString="{0:N0}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div class="journal-total journal-credit-total">
                                            <span>Total Credit</span>
                                            <span><asp:Label ID="lblJournalTotalCredit" runat="server" Text="0" /></span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="journal-status">
                                <div class="journal-status-icon"><i class="fa fa-check"></i></div>
                                <div>
                                    <div class="journal-status-title"><asp:Label ID="lblJournalBalanceStatus" runat="server" Text="Status: -" /></div>
                                    <div class="journal-status-description"><asp:Label ID="lblJournalBalanceDescription" runat="server" Text="Total Debit dan Credit belum dihitung." /></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <div class="journal-actions">
                    <asp:Button ID="btnHitung" runat="server" Text="Hitung" CssClass="btn btn-success" OnClick="btnHitung_Click" /> 
                    <asp:Button ID="btnApprove" Visible="false" runat="server" Text="Simpan" CssClass="btn btn-success" OnClick="btnApprove_Click" OnClientClick="return ConfirmApprove(this);" /> 
                    <asp:Button ID="btnReject" runat="server" Text="Ditolak" CssClass="btn btn-danger" OnClick="btnReject_Click" OnClientClick="return ConfirmReject(this);" />
                </div>
            </div></div></div>
        </asp:Panel>
    </div>
</form>
</body>
</html>
