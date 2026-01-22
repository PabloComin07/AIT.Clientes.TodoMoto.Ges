using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Framework;
using AIT.Base.Presentacion.WIN;
using AIT.Common.Presentacion.Procesos.CGral;

namespace AIT.GES_TodoMoto.Presentacion.WIN
{
    public partial class frmPrincipal : AIT.Gestion.Presentacion.WIN.frmPrincipal 
    {
        public frmPrincipal()
        {
            InitializeComponent();
            //AIT.Base.Presentacion.WIN.EntornoImpresion.Impresion_Ventas = new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.Impresion();
        }
        public string ObtenerVersion()
        {
            string version = "";
            if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
            {
                Version ver = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion;
                version = string.Format("{0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision);
            }
            else
            {
                version = "1.0.0.0";
            }
            return version;
        }
        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            this.Text = "SISTEMA DE GESTIÓN CENTRAL - TODO MOTO - Versión " + ObtenerVersion();
            PODatosEmpresa _PODatosEmpresa = new PODatosEmpresa();
            CargarModulos();
            //this.menuPrincipal.Items["menuCompras"].Visible = false;
            //this.menuPrincipal.Items["menuFinanzas"].Visible = false;
            //this.menuPrincipal.Items["menuContable"].Visible = false;
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuCompras", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoProveedor", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListadoProveedores", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator7", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuRegistrarComprobante", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaFactura_Det_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaNotaDebito_Det_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaNotaCredito_Det_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaLiqCompra_Det_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoReciboOficialProve", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaEntregaDeValores", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevaOrdenDePago", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuImputacionesMontosEntregadosACuenta_Prove", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuComprobantesRegistrados_Proveedores", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator18", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAnularComprobante_Compra", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuResumenCuentas_Proveedores", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListadoGralDeSaldos_Prove", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuGenerarArchivosCitiCompras", false);
            
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuFinanzas", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "menuContable", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoProductoBase", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoProductoCompuesto", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjusteDePrecios", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator14", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCentrosDeCostos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuSubCentrosDeCostos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator22", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCerrarMesIvaCompras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuLibroIVA_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCerrarMesIvaVentas", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjusteDePrecios", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuStockProductos", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuMovimientosStock", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuAjustesStock", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuFraccionamientoProductos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator15", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator16", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoRemitoVentas", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListadoRemitosVentas", true);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuNuevoRemitoCompras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuListadoRemitosCompras", false);

            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCumpleañosDeLaSemana", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator14", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuABMConceptos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuABMSubConceptos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuRegistroDeSubConceptos", false);

            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator24", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCentrosDeCostos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuSubCentrosDeCostos", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator22", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCerrarMesIvaCompras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuLibroIVA_Compras", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "toolStripSeparator23", false);
            UI_WIN.Setear_Visibilidad_Item_Menu(this.menuPrincipal, "mnuCerrarMesIvaVentas", false);


            this.ngbCompras.Visible = false;
            this.nbgCaja.Visible = false;
            AIT.Base.Entidades.Negocio.modoImpresionComprobantes = AIT.Base.Entidades.enmModoImpresion.A4_Completa;
            AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos = true;
            this.rbcHerramientas.Width = this.Width - 450;

            this.listaOPBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            this.listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);

            this.listaColEnBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Existencia);
            this.listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            this.columnasGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.CodigoAlfa);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioSinIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalSinIva);
            this.columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);

            this.nbiBalanceMensual.Visible = false;

            AIT.Common.Entidades.Config.ConfigPOS.chkDescargaStockVisible = true;
            AIT.Common.Entidades.Config.ConfigPOS.chkDescargaStockChecked = true;
            AIT.Common.Entidades.Config.ConfigPOS.ImprimirCodigoNumericoEnDescrip_CF = false;
            AIT.Common.Entidades.Config.ConfigPOS.ImprimirCodigoAlfaNumericoEnDescrip_CF = true;
            AIT.Base.Presentacion.WIN.EntornoImpresion.Impresion_Ventas = new AIT.GES_TodoMoto.Presentacion.WIN.Impresion();
            AIT.Ventas.LogicaNegocios.BLLogicaNegocios.IVentas_Manager = new IVentas_Manager_Controller();
            
            AIT.Common.Entidades.Config.ConfigPOS.facturacionElectronica = true;
            AIT.Common.Entidades.Config.ConfigPOS.marcarComprobanteElectronicoPorDefecto = true;
            AIT.Base.Entidades.Negocio.sucursalActual = AIT.Base.LogicaNegocios.CGral.BLNegocio.ObtenerDatos_Sucursal(AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
            _2R_IT.E_Comp.Entidades.ConfigApp.rutaConfigAppJson = AIT.Base.Entidades.Negocio.sucursalActual.rutaConfigAppJson;

            _PODatosEmpresa = new AIT.Common.Presentacion.Procesos.CGral.PODatosEmpresa();
            AIT.Base.Entidades.Negocio.DatosEmpresa = _PODatosEmpresa.ObtenerDatosEmpresa(AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
            if (AIT.Base.Entidades.Negocio.DatosEmpresa != null)
            {
                AIT.Base.Entidades.Negocio.sucursalActual.actividadEmpresa = AIT.Base.Entidades.Negocio.DatosEmpresa.actividadEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.cuit = AIT.Base.Entidades.Negocio.DatosEmpresa.cuitEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.domicilioSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.direccionEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.emailSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.emailEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.telefonoSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.telefonoEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.logoEmpresa = AIT.Base.Entidades.Negocio.DatosEmpresa.logoEmpresa;
                AIT.Base.Entidades.Negocio.sucursalActual.nombreLocalidadSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.Localidad;
                AIT.Base.Entidades.Negocio.sucursalActual.nombreProvinciaSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.Provincia;
                AIT.Base.Entidades.Negocio.sucursalActual.nombreSucursal = AIT.Base.Entidades.Negocio.DatosEmpresa.nombreEmpresa;
            }
        }

        public override void ListadoDetalladoArticulos()
        {
            List<AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art> columnasAMostrar=new List<AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art>();
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.CodigoAlfanumerico);
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Descripcion);
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Marca);
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.PrecioUnitario);
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.SubRubro);
            columnasAMostrar.Add(AIT.Stock.Presentacion.WIN.frmListadoArticulos_Detallado.eColG_Art.Rubro);

            AIT.Stock.Presentacion.WIN.UI_WIN_Stock.ListadoDetalladoArticulos(this, true,AIT.Stock.Entidades.enmTipoArticulo.Articulo_LP, true, columnasAMostrar);

           
        }

        public override void Nueva_Factura()
        {
            base.Nueva_Factura();
            //AIT.Ventas.Presentacion.WIN.frmComprobanteVenta frm = null;
            //frm = AIT.Ventas.Presentacion.WIN.FacturaVenta_Controller.GetInstance(true, true, this.columnasGrilla, this.listaOPBusq, this.listaColEnBusq);
            //UI_WIN.MostrarFormulario(this, frm, enmEstadosForms.Agregando, null, true);
            //frm.chkEsComprobanteElectronico.Checked = false;
        }
        public override void MigrarDatos()
        {
            try
            {
                AIT.TodoMoto.Presentacion.WIN.frmExtractorDatos frm = new AIT.TodoMoto.Presentacion.WIN.frmExtractorDatos();
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Atención",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        public override void ListadoComprobantes_Ventas()
        {
            AIT.GES_TodoMoto.Presentacion.WIN.Ventas.frmListadoComprobantes frm = new AIT.GES_TodoMoto.Presentacion.WIN.Ventas.frmListadoComprobantes();
            frm.listaColEnBusq = this.listaColEnBusq;
            frm.listaOPBusq = this.listaOPBusq;
            frm.columnasGrilla = this.columnasGrilla;
            UI_WIN.MostrarFormulario(this, frm, true);
        }

        public override void MostrarLibroIVA_Compras()
        {
            base.MostrarLibroIVA_Compras();
        }

        public override void MostrarLibroIVA_Ventas()
        {
            base.MostrarLibroIVA_Ventas();
        }

        public override void NuevoRemito_Ventas()
        {
            base.NuevoRemito_Ventas();
        }
    }
}
