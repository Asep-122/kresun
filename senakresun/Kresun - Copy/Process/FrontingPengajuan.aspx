<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FrontingPengajuan.aspx.cs" Inherits="Kresun_FrontingPengajuan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- Plugins css-->
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <!-- App css -->
    <link href="/assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/icons.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/style.css" rel="stylesheet" type="text/css" />

    <script src="/assets/js/modernizr.min.js"></script>

    <link href="/assets/css/jquery-ui.css" rel="stylesheet" />

    <link href="/plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <!-- jQuery -->
    <script src="/Javascript/jquery-1.12.0.min.js"></script>
    <script src="/assets/js/popper.min.js"></script>
    <script src="/assets/js/bootstrap.min.js"></script>
    <script src="/assets/js/waves.js"></script>
    <script src="/assets/js/jquery.slimscroll.js"></script>

    <script src="/Javascript/jquery-ui.js"></script>

    <!-- Toastr css -->
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />

    <!-- Modal -->
    <link href="/plugins/custombox/css/custombox.min.css" rel="stylesheet" />

    <!-- Tooltipster css -->
    <link rel="stylesheet" href="/plugins/tooltipster/tooltipster.bundle.min.css" />

    <!-- DataTables -->
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- Responsive datatable examples -->
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />


    <script>

        $(document).on('change', '#<%= DDLSD.ClientID %>', function () {

            var namaBank = $(this).find('option:selected').text();

            $('#<%= NamaSd.ClientID %>').val(namaBank);
        });


        $(document).on('change', '#<%= txtNamaAo.ClientID %>', function () {

            var namaBank = $(this).find('option:selected').text();

            $('#<%= txtNamaAo.ClientID %>').val(namaBank);
        });

        $(document).on('change', '#<%= txtTelpAo.ClientID %>', function () {

            var namaBank = $(this).find('option:selected').text();

            $('#<%= txtTelpAo.ClientID %>').val(namaBank);
        });

        $(document).on('change', '#<%= DDLSD.ClientID %>', function () {

            var namaBank = $(this).find('option:selected').text();

            $('#<%= NamaSd.ClientID %>').val(namaBank);

        });

        $(document).on('change', '#<%= ddlNomorMarketing.ClientID %>', function () {

            var selectedOption = this.options[this.selectedIndex];

            if (!selectedOption || this.selectedIndex === 0) {
                $('#<%= txtNamaAo.ClientID %>').val('');
                $('#<%= txtTelpAo.ClientID %>').val('');
                return;
            }

            var detailKry = selectedOption.text;
            var noTelp = selectedOption.getAttribute('data-notelpon'); 

            var bagian = detailKry.split('-');
            var namaAo = bagian[0].trim();
            var kodeNik = bagian[1].trim();

            $('#<%= txtNamaAo.ClientID %>').val(namaAo);
    $('#<%= txtTelpAo.ClientID %>').val(noTelp);

    console.log('Detail:', detailKry);
    console.log('Nama AO:', namaAo);
    console.log('Kode NIK:', kodeNik);
    console.log('No HP AO:', noTelp);
});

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
                        btndelete.click();
                    }).catch(function (reason) {
                        // The action was canceled by the user
                        return false
                    });
            }
        }



        function Alert(h, t, p, i, fr) {
            setTimeout(function () {
                $.toast({
                    heading: h,
                    position: p,
                    loaderBg: '#5ba035',
                    icon: i,
                    hideAfter: 2000,
                    stack: 1,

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

        function sweetAlertsave(btnSimpan, errMsg, evt) {
            if (btnSimpan.dataset.confirmed === "true") {
                btnSimpan.dataset.confirmed = "false";
                return true;
            }

            if (evt) evt.preventDefault();

            swal({
                title: errMsg,
                type: 'warning',          
                showCancelButton: true,
                confirmButtonClass: 'btn btn-confirm mt-2',
                confirmButtonText: "Yes",
                cancelButtonText: "No"
            }).then(function () {
                btnSimpan.dataset.confirmed = "true";
                btnSimpan.click();
                btnSimpan.disabled = true;
            }).catch(function () {
                // user klik Cancel / dismiss
                return false;
            });

            return false;
        }




        function formatRibuanValue(angka) {
            if (angka === null || angka === undefined || isNaN(angka)) return '0';
            var bulat = Math.round(angka);
            return bulat.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');
        }


function hitungNilaiFee() {
            var nominal = parseInt(
                ($('#<%= txtNominalPengajuan.ClientID %>').val() || '')
                    .replace(/\./g, ''),
                10
            ) || 0;

            var feeSenaPercent = parseFloat(
                ($('#<%= FeeSena.ClientID %>').val() || '0')
                    .replace(',', '.')
            ) || 0;

            var feeAoPercent = parseFloat(
                ($('#<%= FeeAo.ClientID %>').val() || '0')
                    .replace(',', '.')
            ) || 0;

            var feePerubahanPercent = parseFloat(
                ($('#<%= FeeBonus.ClientID %>').val() || '0')
                    .replace(',', '.')
            ) || 0;


            // 1. Hitung Nilai Fee Sena dari Nominal Pengajuan
            var nilaiFeeSena = nominal * feeSenaPercent / 100;


            // 2. Fee AO dihitung dari Nilai Fee Sena
            var nilaiFeeAo = nominal * feeAoPercent / 100;


            // 3. Nilai Perubahan dihitung dari Nilai Fee Sena
            var nilaiPerubahan = nominal * feePerubahanPercent / 100;


            // Tampilkan hasil
            $('#<%= NilaiFeeSena.ClientID %>').val(
                formatRibuanValue(nilaiFeeSena)
            );

            $('#<%= NilaiFeeAo.ClientID %>').val(
                formatRibuanValue(nilaiFeeAo)
            );

            $('#<%= txtPerubahan.ClientID %>').val(
                        formatRibuanValue(nilaiPerubahan)
                    );


            console.log("Nominal:", nominal);
            console.log("Fee Sena %:", feeSenaPercent);
            console.log("Fee AO %:", feeAoPercent);
            console.log("Fee Bonus %:", feePerubahanPercent);

            console.log(
                "Nilai Fee Sena:",
                $('#<%= NilaiFeeSena.ClientID %>').val()
            );

            console.log(
                "Nilai Fee AO:",
                $('#<%= NilaiFeeAo.ClientID %>').val()
            );

            console.log(
                "Nilai Perubahan:",
    $('#<%= txtPerubahan.ClientID %>').val()
);
        }

        function formatRibuan(input) {
            // Simpan posisi kursor supaya tidak lompat ke akhir saat ngetik di tengah
            var posisiKursor = input.selectionStart;
            var panjangSebelum = input.value.length;

            // Ambil hanya digit angka, buang semua titik/karakter lain
            var angkaBersih = input.value.replace(/\D/g, '');

            if (angkaBersih === '') {
                input.value = '';
                return;
            }

            // Sisipkan titik setiap 3 digit dari belakang
            var hasilFormat = angkaBersih.replace(/\B(?=(\d{3})+(?!\d))/g, '.');

            input.value = hasilFormat;

            // Koreksi posisi kursor supaya tidak lompat ke akhir input
            var panjangSesudah = hasilFormat.length;
            var selisih = panjangSesudah - panjangSebelum;
            var posisiBaru = posisiKursor + selisih;

            if (posisiBaru < 0) posisiBaru = 0;
            input.setSelectionRange(posisiBaru, posisiBaru);
}


        function previewKTP(input) {

            const img = document.getElementById('<%= imgktp.ClientID %>');
            const pdf = document.getElementById('pdfKtp');

            if (!input.files || input.files.length === 0) {
                img.style.display = 'none';
                pdf.style.display = 'none';

                img.src = '';
                pdf.src = '';

                return;
            }

            const file = input.files[0];

            // Maksimal 2 MB
            if (file.size > 2 * 1024 * 1024) {
                alert('Ukuran file maksimal 2 MB.');

                input.value = '';

                img.style.display = 'none';
                pdf.style.display = 'none';

                return;
            }

            // JPG / PNG
            if (file.type === 'image/jpeg' || file.type === 'image/png') {

                pdf.style.display = 'none';
                pdf.src = '';

                const reader = new FileReader();

                reader.onload = function (e) {
                    img.src = e.target.result;
                    img.style.display = 'block';
                };

                reader.readAsDataURL(file);

                return;
            }

            // PDF
            if (file.type === 'application/pdf') {

                img.style.display = 'none';
                img.src = '';

                const url = URL.createObjectURL(file);

                pdf.src = url;
                pdf.style.display = 'block';

                return;
            }

            // function SweetAlert(message, icon) {
            //     swal({
            //         title: message,
            //         icon: icon || 'warning',   SweetAlert2 pakai 'icon', bukan 'type'
            //         confirmButtonText: 'OK'
            //     });
            // }

            // Format tidak diperbolehkan
            alert('Format file harus JPG, JPEG, PNG, atau PDF.');

            input.value = '';

            img.style.display = 'none';
            pdf.style.display = 'none';

            $(function () {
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
                var tableX = $('#GRList').dataTable({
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

    <form id="form1" runat="server" enctype="multipart/form-data">

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">

            <ContentTemplate>

                <div class="container-fluid">

                    <div class="row">

                        <div class="col-sm-12">

                            <div class="page-title-box">

                                <div class="btn-group pull-right">

                                    <ol class="breadcrumb hide-phone p-0 m-0">

                                        <li class="breadcrumb-item">
                                            <a href="#">Smart</a>
                                        </li>

                                        <li class="breadcrumb-item">
                                            <a href="#">Kresun</a>
                                        </li>

                                        <li class="breadcrumb-item">
                                            <a href="#">Fronting</a>
                                        </li>

                                        <li class="breadcrumb-item">
                                            <a href="FrontingPengajuan.aspx">Fronting Pengajuan
                                            </a>
                                        </li>

                                    </ol>

                                </div>

                                <h4 class="page-title">Fronting Pengajuan
                                </h4>

                            </div>

                        </div>

                    </div>


                    <asp:Panel ID="pnlFilter" Visible="false" runat="server">

                        <div class="row">

                            <div class="col-md-12">

                                <div class="card-box">

                                    <div class="form-row">

                                        <div class="form-group col-md-6">

                                            <div class="form-group">

                                                <label class="col-form-label">
                                                    Search By
                                                </label>

                                                <div class="form-group col-md-6">

                                                    <asp:DropDownList
                                                        ID="ddlSearch"
                                                        runat="server"
                                                        CssClass="selectpicker show-tick"
                                                        data-style="btn-success">

                                                        <asp:ListItem Value=" and a.no_memo ">
                                                            No Bukti
                                                        </asp:ListItem>

                                                        <asp:ListItem Value=" and x.tipebiaya ">
                                                            Type Biaya
                                                        </asp:ListItem>

                                                    </asp:DropDownList>

                                                    <asp:TextBox
                                                        CssClass="form-control"
                                                        ID="txtSearch"
                                                        runat="server">
                                                    </asp:TextBox>

                                                </div>

                                                <div class="form-group col-md-6">

                                                    <asp:Button
                                                        ID="lnkCari"
                                                        class="btn btn-success waves-light text-white"
                                                        runat="server"
                                                        Text="Cari"
                                                        OnClick="lnkCari_Click" />

                                                </div>

                                            </div>

                                        </div>

                                    </div>

                                </div>

                            </div>

                        </div>

                    </asp:Panel>


                    <asp:Panel ID="pnlHeader" runat="server">

                        <div class="row">

                            <div class="col-12">

                                <div class="card-box table-responsive">

                                    <asp:Button
                                        ID="btnAddPengajuan"
                                        class="btn btn-success waves-light text-white"
                                        runat="server"
                                        Text="Tambah Pengajuan"
                                        OnClick="btnAdd_Click" />

                                </div>

                            </div>

                        </div>

                    </asp:Panel>


                    <!-- Panel Front (List) -->

                    <asp:Panel ID="PnlFront" runat="server">

                        <div class="row">

                            <div class="col-md-12">

                                <div class="card-box">

                                    <h4 class="m-t-0 header-title">Data Pengajuan
                                    </h4>

                                    <div class="form-row">

                                        <div class="form-group" style="width: 100%;">

                                            <asp:GridView
                                                ID="GRData"
                                                runat="server"
                                                CssClass="table table-bordered table-striped table-hover js-basic-example dataTable"
                                                ShowHeaderWhenEmpty="True"
                                                OnRowCommand="GRData_RowCommand"
                                                AutoGenerateColumns="False"
                                                Width="100%">

                                                <Columns>

                                                    <asp:TemplateField HeaderText="Id">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblIdPengajuan"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "id")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Tanggal Pengajuan">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lbltglPengajuan"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "tgl_pengajuan","{0:dd-MM-yyyy}")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Catatan">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblNotelpNasabah"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "catatan_memo")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Nominal Pengajuan">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblNominal"
                                                                CssClass=""
                                                                runat="server"
                                                                Text='<%#Eval("nominal_pengajuan","{0:N0}")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Kode Sumber Dana">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblKodeSumberDana"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "KodeSumberDana")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Sumber Dana">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblSumberDana"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "NamaBank")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>

                                                    </asp:TemplateField>

                                                    <asp:TemplateField Visible="false" HeaderText="Realisasi Nominal">

                                                        <ItemTemplate>

                                                            <asp:Label
                                                                ID="lblRealisasi"
                                                                runat="server"
                                                                Text='<%#DataBinder.Eval(Container.DataItem, "realisasi_nominal_pengajuan")%>'>
                                                            </asp:Label>

                                                        </ItemTemplate>

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField Visible="false" HeaderText="File KTP">

                                                        <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>

                                                        <ItemTemplate>

                                                            <asp:HyperLink
                                                                ID="lnkLihatKTP"
                                                                runat="server"
                                                                NavigateUrl='<%#DataBinder.Eval(Container.DataItem, "path_file")%>'
                                                                Target="_blank"
                                                                CssClass="btn btn-info btn-sm"
                                                                Visible='<%#!string.IsNullOrEmpty(Eval("path_file") as string)%>'>

                                                                <i class="mdi mdi-file-eye"></i>
                                                                Lihat KTP

                                                            </asp:HyperLink>

                                                        </ItemTemplate>

                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Action">

                                                        <HeaderStyle
                                                            CssClass="align-center"
                                                            Width="10%"></HeaderStyle>

                                                        <ItemStyle
                                                            HorizontalAlign="Right"></ItemStyle>

                                                        <ItemTemplate>

                                                            <asp:LinkButton
                                                                ID="btnApprove"
                                                                runat="server"
                                                                CausesValidation="False"
                                                                data-toggle="tooltip"
                                                                data-placement="left"
                                                                title="Approve"
                                                                CommandName="APPROVE"
                                                                CommandArgument="<%# ((GridViewRow) Container).RowIndex %>">

                                                                <i class="mdi mdi-check-circle"></i>
                                                                Approve

                                                            </asp:LinkButton>


                                                            <asp:LinkButton
                                                                ID="btnTolak"
                                                                runat="server"
                                                                CausesValidation="False"
                                                                data-toggle="tooltip"
                                                                data-placement="left"
                                                                title="Edit"
                                                                CommandName="EDIT_DATA"
                                                                CommandArgument="<%# ((GridViewRow) Container).RowIndex %>">

                                                                <i class="mdi mdi-pencil"></i>
                                                                Edit

                                                            </asp:LinkButton>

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


                    <!-- Footer -->

                    <asp:Panel ID="Pnlfooter4" Visible="false" runat="server">

                        <div class="row">

                            <div class="col-md-12">

                                <div class="card-box">

                                    <div class="card-box table-responsive">

                                        <asp:Button
                                            ID="btnCancel"
                                            UseSubmitBehavior="false"
                                            runat="server"
                                            CssClass="btn btn-success waves-light text-white"
                                            OnClick="btnCancel_Click"
                                            Text="Close"
                                            Width="65px" />

                                    </div>

                                </div>

                            </div>

                        </div>

                    </asp:Panel>


                    <!-- Panel Pengajuan -->

                    <asp:Panel
                        ID="Pnlsearch"
                        Visible="false"
                        runat="server">

                        <asp:HiddenField
                            ID="hdnMode"
                            runat="server"
                            Value="ADD" />

                        <asp:HiddenField
                            ID="hdnIdApprove"
                            runat="server" />

                        <div class="row">

                            <div class="col-lg-12">

                                <div class="card-box ribbon-box">

                                    <div class="ribbon ribbon-custom">
                                        Pengajuan
                                    </div>

                                    <p class="m-b-0">

                                        <div class="row">

                                            <div class="col-md-12">

                                                <asp:Panel
                                                    ID="pnladdPengajuan"
                                                    runat="server">

                                                    <!-- GRID 2 KOLOM -->

                                                    <!-- GRID 2 KOLOM -->
<div class="row">

    <!-- KARTU 1 -->
    <div class="col-12 col-lg-6 mb-3">
        <asp:UpdatePanel
            ID="upKartu1SumberDana"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <div class="card-box ribbon-box h-100">

                    <div class="ribbon ribbon-custom">
                        Sumber Dana &amp; Fee
                    </div>

                    <p class="m-b-0"></p>

                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Sumber Dana
                        </span>

                        <asp:DropDownList
                            AutoPostBack ="true"
                            ID="DDLSD"
                            CssClass="mb-1 mt-4 form-control"
                            runat="server"
                            OnSelectedIndexChanged="ddlSumberDana_SelectedIndexChanged"
                            data-style="btn-custom"
                            required="required">
                        </asp:DropDownList>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nama Bank
                        </span>

                        <asp:TextBox
                            ID="NamaSd"
                            Enabled="false"
                            CssClass="form-control"
                            MaxLength="15"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Fee Sena
                        </span>

                        <asp:TextBox
                            ID="FeeSena"
                            CssClass="form-control"
                            MaxLength="15"
                            Text="4"
                            onkeyup="hitungNilaiFee();"
                            onchange="hitungNilaiFee();"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                        <span class="input-group-text">
                            %
                        </span>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Fee AO
                        </span>

                        <asp:TextBox
                            ID="FeeAo"
                            CssClass="form-control"
                            MaxLength="15"
                            onchange="hitungNilaiFee();"
                            Text="2,5"
                            onkeyup="hitungNilaiFee();"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                        <span class="input-group-text">
                            %
                        </span>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Fee Terima Bersih
                        </span>

                        <asp:TextBox
                            ID="FeeBonus"
                            CssClass="form-control"
                            onkeyup="hitungNilaiFee();"
                            onchange="hitungNilaiFee();"
                            MaxLength="15"
                            Text="1,5"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                        <span class="input-group-text">
                            %
                        </span>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>
    </div>


    <!-- KARTU 2 -->
    <div class="col-12 col-lg-6 mb-3">

        <asp:UpdatePanel
            ID="upKartu2Marketing"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <div class="card-box ribbon-box h-100">

                    <div class="ribbon ribbon-custom">
                        Data Marketing (AO)
                    </div>

                    <p class="m-b-0"></p>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nomor Marketing
                        </span>

                        <asp:DropDownList
                            OnSelectedIndexChanged="ddlNomorMarketing_SelectedIndexChanged"
                            AutoPostBack="true"
                            ID="ddlNomorMarketing"
                            CssClass="mb-1 mt-4 form-control"
                            runat="server"
                            data-style="btn-custom"
                            required="required">
                        </asp:DropDownList>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nama AO
                        </span>

                        <asp:TextBox
                            ID="txtNamaAo"
                            Enabled="false"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="15"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            No. HP AO
                        </span>

                        <asp:TextBox
                            ID="txtTelpAo"
                            Enabled="false"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="15"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>


    <!-- KARTU 3 -->
    <div class="col-12 col-lg-6 mb-3">

        <asp:UpdatePanel
            ID="upKartu3KTP"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="false">

            <ContentTemplate>

                <div class="card-box ribbon-box h-100">

                    <div class="ribbon ribbon-custom">
                        Data Nasabah &amp; KTP
                    </div>

                    <p class="m-b-0"></p>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nama Nasabah
                        </span>

                        <asp:TextBox
                            ID="NamaNasabah"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="15"
                            runat="server"
                            required="required"
                            placeholder="Contoh: Mamat">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            No KTP
                        </span>

                        <asp:TextBox
                            ID="NoKtp"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="16"
                            runat="server"
                            required="required"
                            onkeyup="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            No Telpon Nasabah
                        </span>

                        <asp:TextBox
                            ID="TxtNoTelponNasabah"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="15"
                            runat="server"
                            required="required"
                            onkeyup="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nopen
                        </span>

                        <asp:TextBox
                            ID="txtNopen"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="32"
                            runat="server"
                            required="required">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Upload KTP
                        </span>

                        <asp:FileUpload
                            ID="fuKTP"
                            CssClass="mb-1 mt-4 form-control"
                            runat="server"
                            onchange="previewKTP(this)" />

                    </div>


                    <div class="col-md-12">

                        <small class="form-text text-muted">
                            Format: JPG, JPEG, PNG, atau PDF. Maksimal 2 MB.
                        </small>

                    </div>


                    <asp:Image
                        ID="imgktp"
                        runat="server"
                        Height="300px"
                        Width="550px"
                        Style="display: none; object-fit: contain;" />


                    <iframe
                        id="pdfKtp"
                        style="display: none; width: 550px; height: 500px; border: 1px solid #ddd;">
                    </iframe>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>


    <!-- KARTU 4 -->
    <div class="col-12 col-lg-6 mb-3">

        <asp:UpdatePanel
            ID="upKartu4Nominal"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <div class="card-box ribbon-box h-100">

                    <div class="ribbon ribbon-custom">
                        Nominal &amp; Perhitungan
                    </div>

                    <p class="m-b-0"></p>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nominal Pengajuan
                        </span>

                        <asp:TextBox

                            ID="txtNominalPengajuan"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="18"
                            runat="server"
                            required="required"
                            onkeyup="formatRibuan(this); hitungNilaiFee();"
                            onkeypress="return isnumerickey(event);"
                            placeholder="Contoh: 2.000.000">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nilai Perubahan
                        </span>

                        <asp:TextBox
                            ID="txtPerubahan"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="18"
                            runat="server"
                            required="required"
                            ReadOnly="True"
                            onkeyup="formatRibuan(this);"
                            onkeypress="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nilai Fee Sena
                        </span>

                        <asp:TextBox
                            ID="NilaiFeeSena"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="18"
                            runat="server"
                            required="required"
                            ReadOnly="True"
                            onkeyup="hitungNilaiFee();"
                            onkeypress="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Nilai Fee AO
                        </span>

                        <asp:TextBox
                            ID="NilaiFeeAo"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="18"
                            runat="server"
                            required="required"
                            ReadOnly="True"
                            onkeyup="hitungNilaiFee();"
                            onkeypress="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Relaisasi
                        </span>

                        <asp:TextBox
                            ID="TxtRealisasi"
                            CssClass="mb-1 mt-4 form-control"
                            MaxLength="18"
                            runat="server"
                            required="required"
                            onkeyup="formatRibuan(this);"
                            onkeypress="return isnumerickey(event);">
                        </asp:TextBox>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>


    <!-- KARTU CATATAN -->
    <div class="col-12 col-lg-6 mb-3">

        <asp:UpdatePanel
            ID="upKartuCatatan"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <div class="card-box ribbon-box h-100">

                    <div class="ribbon ribbon-custom">
                        Catatan
                    </div>

                    <p class="m-b-0"></p>


                    <div class="form-check-inline col-md-12">

                        <span class="mb-1 mt-4 col-md-7 col-form-label font-weight-bold">
                            Catatan
                        </span>

                        <asp:TextBox
                            ID="txtCatatan"
                            CssClass="mb-1 mt-4 form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            MaxLength="50"
                            runat="server"
                            placeholder="Masukkan catatan maksimal 50 karakter">
                        </asp:TextBox>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>

</div>
<!-- AKHIR GRID 2 KOLOM -->

                                                    <!-- AKHIR GRID 2 KOLOM -->


                                                    <div class="row">

                                                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">

                                                            <div class="btn-group mb-2">

                                                                <div class="col-md-12">

                                                                    <div class="button-list">

                                                                        <br />

                                                                        <asp:Button
                                                                            ID="btnSimpanPengajuan"
                                                                            class="btn btn-success waves-light text-white"
                                                                            runat="server"
                                                                            Text="Save"
                                                                            OnClick="btnSimpanPengajuan_Click"
                                                                            OnClientClick="return sweetAlertsave(this, 'Apakah anda yakin ingin menyimpan data ini ?');" />


                                                                        <asp:Button
                                                                            ID="btnConfirmApprove"
                                                                            runat="server"
                                                                            CssClass="btn btn-success waves-light text-white"
                                                                            Text="Approve"
                                                                            OnClick="btnConfirmApprove_Click"
                                                                            CausesValidation="False"
                                                                            OnClientClick="return sweetAlertsave(this, 'Setujui pengajuan ini?');"
                                                                            Visible="false" />


                                                                        <asp:Button
                                                                            ID="btnBatalApprove"
                                                                            runat="server"
                                                                            CssClass="btn btn-secondary waves-light text-white"
                                                                            Text="Tolak"
                                                                            OnClick="btnTolakApprove_Click"
                                                                            OnClientClick="return sweetAlertsave(this, 'Tolak pengajuan ini?');"
                                                                            CausesValidation="False"
                                                                            Visible="false" />


                                                                        <asp:Button
                                                                            ID="btnConfirmEdit"
                                                                            runat="server"
                                                                            CssClass="btn btn-success waves-light text-white"
                                                                            Text="Simpan Perubahan"
                                                                            OnClick="btnConfirmEdit_Click"
                                                                            CausesValidation="False"
                                                                            OnClientClick="return sweetAlertsave(this, 'Simpan perubahan data ini?');"
                                                                            Visible="false" />


                                                                        <asp:Button
                                                                            ID="btnBatalEdit"
                                                                            runat="server"
                                                                            UseSubmitBehavior="false"
                                                                            CssClass="btn btn-secondary waves-light text-white"
                                                                            Text="Batal"
                                                                            OnClick="btnBatalEdit_Click"
                                                                            CausesValidation="False"
                                                                            Visible="false" />

                                                                    </div>

                                                                </div>

                                                            </div>

                                                        </div>

                                                    </div>

                                                </asp:Panel>

                                            </div>

                                        </div>

                                    </p>

                                </div>

                            </div>

                        </div>

                    </asp:Panel>

                </div>

            </ContentTemplate>

            <Triggers>

                <asp:PostBackTrigger
                    ControlID="btnSimpanPengajuan" />

                <asp:PostBackTrigger
                    ControlID="btnConfirmEdit" />

            </Triggers>

        </asp:UpdatePanel>

    </form>

</body>

<!-- Parsley js -->
<script
    type="text/javascript"
    src="/plugins/parsleyjs/parsley.min.js">
</script>

<script src="/plugins/bootstrap-select/js/bootstrap-select.js"
    type="text/javascript">
</script>

<script>

</script>

<script>

    $(document).on(
        'changed.bs.select',
        '#<%= DDLSD.ClientID %>',
        function () {

            var selectedOption =
                $(this).find('option:selected');

            var NamaSd =
                selectedOption.text();

            $('#<%= NamaSd.ClientID %>')
            .val(NamaSd);

    });

</script >

<script src="/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js">
</script>

<!-- Sweet Alert Js -->
<script src="/plugins/sweet-alert/sweetalert2.min.js">
</script>

<!-- Tooltipster js -->
<script src="/plugins/tooltipster/tooltipster.bundle.min.js">
</script>

<!-- Required datatable js -->
<script src="/plugins/datatables/jquery.dataTables.min.js">
</script>

<script src="/plugins/datatables/dataTables.bootstrap4.min.js">
</script>

<!-- Responsive examples -->
<script src="/plugins/datatables/dataTables.responsive.min.js">
</script>

<script src="/plugins/datatables/responsive.bootstrap4.min.js">
</script>

<!-- App js -->
<script src="/assets/js/jquery.app.js">
</script>

<!-- Toastr js -->
<script
    src="/plugins/jquery-toastr/jquery.toast.min.js"
    type="text/javascript">
</script>

</html>
