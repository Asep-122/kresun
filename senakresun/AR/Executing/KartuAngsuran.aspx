<%@ Page Language="C#" AutoEventWireup="true" CodeFile="KartuAngsuran.aspx.cs" Inherits="AR_Executing_KartuAngsuran" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Kartu Angsuran</title>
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
            background: #fafafa
        }

        .table-scroll {
            overflow-x: auto
        }

        #tblSchedule {
            width: 100% !important
        }
    </style>
    <script type="text/javascript">

        function WarningAlert(message)
        {
            if (typeof swal === 'function')
                swal({ title: 'Peringatan', text: message, icon: 'warning', button: 'OK' });
            else
                alert(message);
        }

        function SweetAlert(message)
        {
            if (typeof swal === 'function')
                swal({ title: 'Berhasil', text: message, icon: 'success', button: 'OK' });
            else
                alert(message);
        }

        function showWarning(message) {
            if (typeof swal === 'function')
                swal({ title: message, icon: 'warning' });
            else
                alert(message);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid">
            <div class="card-box">
                <h4>Generate Kartu Angsuran</h4>
                <hr />
                <asp:HiddenField ID="hfIdPengajuan" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfExisting" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfSchedule" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfKodeBank" runat="server" ClientIDMode="Static" />

                <div class="row">
                    <div class="col-md-3">
                        <label>Nomor Pengajuan</label><asp:TextBox ID="txtNomorPengajuan" runat="server" CssClass="form-control" ReadOnly="true" /></div>
                    <div class="col-md-3">
                        <label>Koperasi</label><asp:TextBox ID="txtKoperasi" runat="server" CssClass="form-control" ReadOnly="true" /></div>
                    <div class="col-md-3">
                        <label>Total NOA</label><asp:TextBox ID="txtTotalNOA" runat="server" CssClass="form-control" ReadOnly="true" /></div>
                    <div class="col-md-3">
                        <label>Total Plafon</label><asp:TextBox ID="txtPlafon" runat="server" CssClass="form-control" ReadOnly="true" /></div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3">
                        <label>Tenor (bulan)</label><asp:TextBox ID="txtTenor" runat="server" CssClass="form-control" /></div>
                    <div class="col-md-3">
                        <label>Bunga Tahunan (%)</label><asp:TextBox ID="txtBunga" runat="server" CssClass="form-control" Text="12" /></div>
                    <div class="col-md-3">
                        <label>Metode Bunga</label><asp:DropDownList ID="ddlMetode" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Flat" Value="FLAT" />
                            <asp:ListItem Text="Efektif" Value="EFEKTIF" />
                            <asp:ListItem Text="Anuitas" Value="ANUITAS" />
                        </asp:DropDownList></div>
                    <div class="col-md-3">
                        <label>Tanggal Pencairan</label><asp:TextBox ID="txtTanggalPencairan" runat="server" CssClass="form-control" TextMode="Date" /></div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3">
                        <label>Angsuran Pertama</label><asp:TextBox ID="txtTanggalPertama" runat="server" CssClass="form-control" TextMode="Date" /></div>
                    <div class="col-md-3">
                        <label>Grace Period Pokok (bulan)</label><asp:TextBox ID="txtGrace" runat="server" CssClass="form-control" Text="0" /></div>
                    <div class="col-md-6 text-right" style="padding-top: 25px;">
                        <asp:Button ID="btnKembali" runat="server" Text="Kembali" CssClass="btn btn-secondary" OnClientClick="history.back();return false;" /><asp:Button ID="btnGenerate" runat="server" Text="Generate" CssClass="btn btn-primary" UseSubmitBehavior="false" OnClick="btnGenerate_Click" /><asp:Button ID="btnSimpan" runat="server" Text="Simpan" CssClass="btn btn-success" OnClick="btnSimpan_Click" /></div>
                </div>
                <hr />
                <div class="summary-box">
                    <div class="row">
                        <div class="col-md-4">Total Pokok: <strong id="sumPokok">Rp0</strong></div>
                        <div class="col-md-4">Total Bunga: <strong id="sumBunga">Rp0</strong></div>
                        <div class="col-md-4">Total Angsuran: <strong id="sumAngsuran">Rp0</strong></div>
                    </div>
                </div>
                <br />
                <div class="table-scroll">
                    <table class="table table-bordered table-striped" id="tblSchedule">
                        <thead>
                            <tr>
                                <th>No</th>
                                <th>Jatuh Tempo</th>
                                <th>Saldo Awal</th>
                                <th>Pokok</th>
                                <th>Bunga</th>
                                <th>Total Angsuran</th>
                                <th>Saldo Akhir</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>
        </div>
    </form>
    <script type="text/javascript">
        var scheduleTable = null;
        function money(value) { return 'Rp' + Math.round(value || 0).toLocaleString('id-ID'); }
        function initScheduleTable() { if (!window.jQuery || !$.fn || !$.fn.DataTable || !$('#tblSchedule').length) return false; if ($.fn.DataTable.isDataTable('#tblSchedule')) { scheduleTable = $('#tblSchedule').DataTable(); return true; } scheduleTable = $('#tblSchedule').DataTable({ searching: true, paging: true, ordering: false, info: true, lengthChange: true, pageLength: 10, lengthMenu: [[10, 25, 50, 100], [10, 25, 50, 100]], scrollX: true, autoWidth: false, language: { search: 'Cari:', searchPlaceholder: 'Cari kartu angsuran...', lengthMenu: 'Tampilkan _MENU_ data', info: 'Menampilkan _START_ - _END_ dari _TOTAL_ data', infoEmpty: 'Tidak ada data', infoFiltered: '(difilter dari _MAX_ total data)', zeroRecords: 'Data tidak ditemukan', emptyTable: 'Tidak ada data', paginate: { first: 'Awal', last: 'Akhir', next: 'Next', previous: 'Prev' } } }); return true; } function loadExistingSchedule() { if (!window.jQuery || !$.fn || !$.fn.DataTable) return; var text = $('#hfSchedule').val() || ''; if (!text) return; var rows; try { rows = JSON.parse(text); } catch (e) { console.error('Schedule JSON tidak valid.', e); return; } if (!initScheduleTable()) return; scheduleTable.clear(); var p = 0, i = 0, t = 0; $.each(rows, function (_, r) { scheduleTable.row.add([r.no, r.date, money(r.opening), money(r.principal), money(r.interest), money(r.payment), money(r.ending)]); p += Number(r.principal || 0); i += Number(r.interest || 0); t += Number(r.payment || 0); }); scheduleTable.draw(); $('#sumPokok').text(money(p)); $('#sumBunga').text(money(i)); $('#sumAngsuran').text(money(t)); }
        $(document).ready(function () {
            initScheduleTable();
            //if ($('#hfExisting').val() === '1') loadExistingSchedule();
            if ($('#hfSchedule').val()) loadExistingSchedule();
        });</script>
</body>
</html>
