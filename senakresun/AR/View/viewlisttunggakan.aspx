<%@ Page Language="C#" AutoEventWireup="true" CodeFile="viewlisttunggakan.aspx.cs" Inherits="Report_viewlisttunggakan" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <!-------------------------------------------- Default Start ------------------------------------------------------>

    <meta charset="utf-8" />
    <title>List Tunggakan Marketing</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />


   <!-- App icon -->
    <link rel="shortcut icon" href="/assets/images/icon.ico" />

    <!-- Plugins css-->
    <link rel="stylesheet" href="/plugins/tooltipster/tooltipster.bundle.min.css" />
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />

    <!-- Plugins css-->
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/select.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <link href="/plugins/bootstrap-tagsinput/css/bootstrap-tagsinput.css" rel="stylesheet" />
    <link href="/plugins/select2/css/select2.min.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="/plugins/switchery/switchery.min.css" />

    <!-- App css -->
    <link href="/assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/icons.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/style.css" rel="stylesheet" type="text/css" />
    <script src="/assets/js/modernizr.min.js"></script>
    
    <link href="/assets/css/jquery-ui.css" rel="stylesheet" />
    <link href="/plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />
    <!-- jQuery  -->
    <script src="/Javascript/jquery-1.12.0.min.js"></script>

    <script src="/assets/js/popper.min.js"></script>
    <script src="/assets/js/bootstrap.min.js"></script>
    <script src="/assets/js/waves.js"></script>
    <script src="/assets/js/jquery.slimscroll.js"></script>

    <script src="/Javascript/jquery-ui.js"></script>


    <style type="text/css">
        .modalPopup {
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

        .xcenter {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 160px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

        .ui-autocomplete {
            max-height: 500px;
            overflow-y: auto;
            /* prevent horizontal scrollbar */
            overflow-x: hidden;
        }
        /* IE 6 doesn't support max-height
   * we use height instead, but this forces the menu to always be this tall
   */
        * html .ui-autocomplete {
            height: 500px;
        }

        .ui-autocomplete-loading {
            background: white url("/assets/images/Cube-1s-30px.gif") right center no-repeat;
        }
    </style>


    <script type="text/javascript">

        function jv_openModal_root() {
            setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
        }

        function SweetAlert(errMsg) {

            setTimeout(function () {

                swal(
                    {
                        title: errMsg,
                        confirmButtonClass: 'btn btn-confirm mt-2'
                    }
                ).then(function () {
                }).catch(swal.noop)
            }, 100);

        }

        $(document).ready(InIEvent);
        function InIEvent() {
            //(
            //    function () {

            //    });
            $('#datatable').DataTable();

            //Buttons examples
            //var table = $('#Grdtagihank').DataTable({
            //    lengthChange: false,
            //    buttons: ['copy', 'excel', 'pdf']
            //});
            var tes1 = $('#GRDataList').DataTable({
                "order": [],
                "paging": false,
                buttons: ['copy', 'excel', 'pdf'],
                screenX: true,
                "columnDefs": [{
                    "targets": 'no-sort',
                    "orderable": false,
                }]
            });
            var table = $('#GRDataRekap').DataTable({
                "order": [],
                "paging": false,
                buttons: ['copy', 'excel', 'pdf'],
                "columnDefs": [{
                    "targets": 'no-sort',
                    "orderable": false,
                }],
                screenX: true
                //,
                //ordering: [[0, 'asc']],
                //"scrollX": true,
                //retrieve: true,
                //onpageshow: true,
                //AllowPaging=false


            });
         

            $('#key-table').DataTable({
                keys: true
            });

            // Responsive Datatable
            $('#responsive-datatable').DataTable();

            // Multi Selection Datatable
            $('#selection-datatable').DataTable({
                select: {
                    style: 'multi'
                }
            });

            tes1.buttons().container().appendTo('#GRDataList_wrapper .col-md-6:eq(0)');
            table.buttons().container().appendTo('#GRDataRekap_wrapper .col-md-6:eq(0)');

            $("div").remove(".tooltip");
            $.getScript("/assets/js/jquery.core.js");


            $('#LnkAdd, #lnkCari, #lnkSaveGR,#btnsearch').tooltipster({
                animation: 'grow'
            });
            $('#LnkAdd, #lnkCari, #lnkSaveGR,#btncari').tooltipster({
                animation: 'grow'
            });
            $('.selectpicker').selectpicker();
            document.onclick = function (event) {
                // Compensate for IE<9's non-standard event model
                //
                if (event === undefined) event = window.event;
                var target = 'target' in event ? event.target : event.srcElement;
                // alert(event.clientY);
                if (target.getAttribute('tabindex') == '0') {
                    window.top.cekResize();

                    var x = event.clientX, y = event.clientY;
                    var papaWindow = parent.window;
                    setTimeout(function (e) {
                        papaWindow.scrollBy(0, y / 1.25);
                    }, 50);

                }
            };
            $('#txtTglL').datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });

            $('#txtTglLto').datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });

            $(function () {
                var table = $('#Grdtagihank').dataTable({
                    "order": [],
                    "columnDefs": [{ "targets": 'no-sort', "orderable": false }, { responsivePriority: 1, targets: 0 },
                    { responsivePriority: 2, targets: -1 }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true
                });
            });

            $(".dataTables_scrollHeadInner").css({ "width": "100%" });

            $(".table ").css({ "width": "100%" });

            $('form').parsley();

            //table.buttons().container()
            //    .appendTo('#GRDataRekap .col-md-6:eq(0)');
        }
    </script>


</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(BeginRequestHandler);
            prm.add_endRequest(EndRequestHandler);
            function BeginRequestHandler(sender, args) {
                //Shows the modal popup - the update progress
                //alert("1");
                var popup = $find('<%= modalPopup.ClientID %>');
                if (popup != null) {
                    popup.show();
                }
            }
            function EndRequestHandler(sender, args) {
                //Hide the modal popup - the update progress
                //alert("2");
                var popup = $find('<%= modalPopup.ClientID %>');
                if (popup != null) {
                    popup.hide();
                }
            }
        </script>
        <asp:UpdateProgress ID="UpdateProgress" runat="server">
            <ProgressTemplate>
                <div class="xcenter">
                    <asp:Image ID="Image1" ImageUrl="/assets/images/loadx.gif" AlternateText="Processing" runat="server" Width="136px" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <ajaxToolkit:ModalPopupExtender ID="modalPopup" runat="server" TargetControlID="UpdateProgress"
            PopupControlID="UpdateProgress" BackgroundCssClass="modalPopup" />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="container-fluid">
                    <asp:Panel ID="Pnlsearch" Visible="true" runat="server">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="card-box ribbon-box">
                                    <div class="ribbon ribbon-custom">List SPSM Marketing</div>
                                    <p class="m-b-0">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-box">
                                                    <div class="form-group row">
                                                        <label for="inputpid" class="col-3 col-form-label">Periode</label>
                                                        <div class="col-9">
                                                            <%--<asp:DropDownList ID="ddlwilayah" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlcabang_SelectedIndexChanged"></asp:DropDownList>--%>
                                                            <div class="input-group">
                                                                <asp:TextBox CssClass="form-control" ID="txtTglL" TextMode="DateTime" runat="server"></asp:TextBox>
                                                                <div class="input-group-append">
                                                                    <span class="input-group-text"><i class="mdi mdi-calendar"></i></span>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row">
                                                        <label for="inputpid" class="col-3 col-form-label">Sumber Dana</label>
                                                        <div class="col-9">
                                                            <asp:DropDownList ID="ddlsumberdana" CssClass="form-control"  runat="server" data-style="btn-custom"></asp:DropDownList>
                                                        </div>
                                                    </div>                                                   
                                                    <div class="form-group row" style="display:none;">
                                                        <label for="inputpid" class="col-3 col-form-label" >PRODUK</label>
                                                        <div class="col-9">
                                                            <asp:DropDownList ID="ddlproduk" CssClass="form-control"  runat="server" data-style="btn-custom"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row">
                                                        <label for="inputpid" class="col-3 col-form-label">CABANG</label>
                                                        <div class="col-9">
                                                            <asp:DropDownList ID="ddlcabang" CssClass="selectpicker show-tick" runat="server" data-style="btn-custom" Enabled="false"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row">
                                                        <label for="inputpid" class="col-3 col-form-label">Report</label>
                                                        <div class="col-9">
                                                            <asp:DropDownList ID="ddlreport" runat="server" CssClass="form-control" data-style="btn-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlmarketing_SelectedIndexChanged">
                                                                <asp:ListItem Value="1">List Tunggakan</asp:ListItem>
                                                                <asp:ListItem Value="2">Rekap Tunggakan</asp:ListItem>
                                                                <%--<asp:ListItem Value="3">AO Gabungan</asp:ListItem>--%>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                               
                                                    <div class="form-group row">
                                                        <label for="inputpid" class="col-3 col-form-label">Marketing</label>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlmarketing" runat="server" CssClass="form-control" data-style="btn-custom">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-1" style="max-width: 0.333%;" runat="server"  id="data2">
                                                            <label for="inputpid" class="col-form-label">To</label>
                                                        </div>
                                                        <div class="col-3" runat="server" id="data1">
                                                            <asp:DropDownList ID="ddlmarketing2" runat="server" CssClass="form-control" data-style="btn-custom">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                   <div class="form-group row" runat="server" visible="false">
                                                        <label for="inputpid" class="col-3 col-form-label">Tampilkan</label>
                                                        <div class="col-9">
                                                            <asp:DropDownList ID="ddltampilkan" runat="server" CssClass="form-control" data-style="btn-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlmarketing_SelectedIndexChanged">
                                                                <asp:ListItem Value="1">Tidak Tampilkan Nama Penjamin</asp:ListItem>
                                                                <asp:ListItem Value="2">Tampilkan Nama Penjamin</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row">
                                                        <div class="col-3">
                                                            <button type="button" id="btncari" class="btn btn-custom waves-light text-white" href="#" runat="server" onserverclick="lnkCari_Click">Search</button>
                                                            <button type="button" id="btnsearch" class="btn btn-custom waves-light text-white" href="#" runat="server" onserverclick="btnSerach_Click">Report</button>
                                                            
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="PnlFront" runat="server">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="card-box ribbon-box">
                                    <div class="ribbon ribbon-custom">Data Rekap Tunggakan Marketing</div>
                                    <p class="m-b-0">
                                        <div class="card-box table-responsive">
                                            <%--<h4 class="m-t-0 header-title">Tunggakan Marketing</h4>--%>
                                           
                                            <div class="form-row">
                                                <div class="form-group" style="width: 95%;">
                                                    <asp:GridView ID="GRDataRekap" runat="server" ShowFooter="True" AllowPaging="false" AllowCustomPaging="true" AllowSorting="false" ShowHeaderWhenEmpty="true" CssClass="table table-bordered table-striped table-hover js-basic-example dataTable" OnRowDataBound="GRDataRekap_RowDataBound" AutoGenerateColumns="False" Width="100%">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="No">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblno1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Marketing">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblao" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ao")%>'></asp:Label>
                                                                    <asp:Label ID="lblstatuswo" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "status_wo")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:Label ID="lblsemua" runat="server" Text="Total"></asp:Label>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Jumlah Anggota">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbljumlahanggota" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "jumlah_nasabah","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <span style="display:block; padding:0; text-align: left"><asp:Label ID="lbltotalanggota" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotalanggota" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Plafon">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblplafon" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "plafon","{0:N0}")%>'></asp:Label>
                                                                    
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotalplafon" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalplafon" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Saldo Akhir">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblsaldoakhir" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "bakidb","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                     <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalsaldolakhir" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotalsaldolakhir" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tung. Pokok">
                                                                <ItemTemplate>
                                                                    <%--<span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltungpokok" runat="server" Font-Bold="true" /> </span>--%>
                                                                    <asp:Label ID="lbltungpokok" CssClass="" runat="server" Text='<%#Eval("tung_pokok","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotaltungpokok" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltungpokok" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tung. Bunga">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltungbunga" CssClass="" runat="server" Text='<%#Eval("tung_bunga","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotaltungbunga" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltungbunga" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tung. PJT">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltungpjt" CssClass="" runat="server" Text='<%#Eval("tung_pokok_jt","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotaltungpjt" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltungpjt" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Rasio">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblrasio" CssClass="" runat="server" Text='<%#Eval("rasio","{0:N2}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                     <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalrasio" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Cadangan">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblcadangan" CssClass="" runat="server" Text='<%#Eval("by_cadangan","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalcadangan" runat="server" Font-Bold="true" /> </span>
                                                       
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                    
                                                </div>
                                            </div>
                                        </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="Pnllist" runat="server">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="card-box ribbon-box">
                                    <div class="ribbon ribbon-custom" >Data List Tunggakan Marketing</div>
                                    <p class="m-b-0">
                                        <div class="card-box table-responsive">
                                            <%--<h4 class="m-t-0 header-title">Tunggakan Marketing</h4>--%>
                                           
                                            <div class="form-row">
                                                <div class="form-group" style="width: 95%;">
                                                    
                                                    <asp:GridView ID="GRDataList" runat="server" ShowFooter="True" AllowPaging="false" AllowCustomPaging="true" AllowSorting="false" ShowHeaderWhenEmpty="true" CssClass="table tes1 table-bordered table-striped table-hover js-basic-example dataTable" OnRowDataBound="GRDataList_RowDataBound" AutoGenerateColumns="False" Width="100%">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="No">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblno1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                            </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="AO Marketing">
                                                                <ItemTemplate>
                                                               <%--      <asp:Label ID="lblno13333" runat="server" Text='<%# ddlmarketing.SelectedItem.Text %>'></asp:Label>--%>
                                                                     <asp:Label ID="lblao1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ao")%>'></asp:Label>
                                                                   
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="No Rekening ERP">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblao1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_rekening")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                              <asp:TemplateField HeaderText="No Rekening CBS" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblao1x" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "no_rekening_cbs")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Nama Anggota">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblnama" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nama_nasabah")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                              <asp:TemplateField HeaderText="Nama Penjamin">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblnamapenjamin" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "namapenjamin")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:TemplateField>
                                                              <asp:TemplateField HeaderText="Jenis" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbljenis" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "panjang")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                            </asp:TemplateField>
                                                               <asp:TemplateField HeaderText="Catatan" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCatatan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Catatan")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Hari" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblhari" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "hari_tagih")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:Label Text="Total" runat="server" />
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Plafon">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblplafon1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "plafon","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                        <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalplafon1" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotalplafon1" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Saldo Akhir">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblsaldoakhir1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "bakidb","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotalsaldolakhir1" runat="server" />--%>
                                                                       <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalsaldolakhir1" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Terbayar">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblterbayar" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Terbayar","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotalterbayar" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalterbayar" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tunggakan">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltunggakan" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Tunggakan","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltunggakan" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotaltunggakan" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tung. Pokok">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltungpokok1" CssClass="" runat="server" Text='<%#Eval("tung_pokok","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                       <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltungpokok1" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotaltungpokok1" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tung. Bunga">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltungbunga1" CssClass="" runat="server" Text='<%#Eval("tung_bunga","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                      <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotaltungbunga1" runat="server" Font-Bold="true" /> </span>
                                                                    <%--<asp:Label ID="lbltotaltungbunga1" runat="server" />--%>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Rasio" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblrasio1" CssClass="" runat="server" Text='<%#Eval("rasio","{0:N2}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotalrasio1" runat="server" />--%>
                                                                    <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalrasio1" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Cadangan" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblcadangan1" CssClass="" runat="server" Text='<%#Eval("by_cadangan","{0:N0}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    <%--<asp:Label ID="lbltotalcadangan1" runat="server" />--%>
                                                                     <span style="display:block; padding:0; text-align: right"><asp:Label ID="lbltotalcadangan1" runat="server" Font-Bold="true" /> </span>
                                                                </FooterTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tgl JTH Akhir">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltgljth" CssClass="" runat="server" Text='<%#Eval("tgl_due","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tgl Tagih Pertama" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltgltgh" CssClass="" runat="server" Text='<%#Eval("tgltagihawal","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tgl JTH Akhir" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltgljth" CssClass="" runat="server" Text='<%#Eval("tgl_due","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="TglTagih BlmLunas" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltgljthx1" CssClass="" runat="server" Text='<%#Eval("tgltagihawaltgh","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="TglJth(TP) BlmLunas" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbltgljthx2" CssClass="" runat="server" Text='<%#Eval("tgljthtempotgh","{0:dd-MM-yyyy}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle Height="30px" CssClass="align-center"></HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnsearch" />
                <asp:PostBackTrigger ControlID="btncari" />
                <%--<asp:PostBackTrigger ControlID="Button1" />--%>
                

                <asp:PostBackTrigger ControlID="ddlcabang" />
                <asp:PostBackTrigger ControlID="ddlmarketing" />
                <asp:PostBackTrigger ControlID="ddlmarketing2" />
                <%--  <asp:PostBackTrigger ControlID="A1" />
                <asp:PostBackTrigger ControlID="A4" />--%>
            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>


<!-- App js -->
<script src="/assets/js/jquery.app.js"></script>
<!-- Toastr js -->
<script src="/plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>
<!-- Sweet Alert Js  -->
<script src="/plugins/sweet-alert/sweetalert2.min.js"></script>

<!-- Parsley js -->
<script type="text/javascript" src="/plugins/parsleyjs/parsley.min.js"></script>
<script src="/plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>

<!-- Tooltipster js -->
<script src="/plugins/tooltipster/tooltipster.bundle.min.js"></script>

<!-- Required datatable js -->
<script src="/plugins/datatables/jquery.dataTables.min.js"></script>
<script src="/plugins/datatables/dataTables.bootstrap4.min.js"></script>

<!-- Responsive examples -->
<script src="/plugins/datatables/dataTables.responsive.min.js"></script>
<script src="/plugins/datatables/responsive.bootstrap4.min.js"></script>

<script src="/plugins/tablesaw/js/tablesaw.js"></script>
<script src="/plugins/tablesaw/js/tablesaw-init.js"></script>
<script src="/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>
<!-- Buttons examples -->
<script src="/plugins/datatables/dataTables.buttons.min.js"></script>
<script src="/plugins/datatables/buttons.bootstrap4.min.js"></script>
<script src="/plugins/datatables/jszip.min.js"></script>
<script src="/plugins/datatables/pdfmake.min.js"></script>
<script src="/plugins/datatables/vfs_fonts.js"></script>
<script src="/plugins/datatables/buttons.html5.min.js"></script>
<script src="/plugins/datatables/buttons.print.min.js"></script>
<!-- Key Tables -->
<script src="/plugins/datatables/dataTables.keyTable.min.js"></script>
<script src="/assets/js/jquery.core.js"></script>
<!-- plugin js -->
<script src="/plugins/moment/moment.js"></script>

</html>


