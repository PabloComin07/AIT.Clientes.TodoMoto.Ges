using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AIT.Base.Presentacion.WIN;
using AIT.Common.Entidades.Comprobantes;
using AIT.Ventas.Entidades;
using AIT.Ventas.Presentacion.WIN;


namespace AIT.GES_TodoMoto.Presentacion.WIN.Ventas
{
    public partial class frmListadoComprobantes : AIT.Ventas.Presentacion.WIN.frmListadoComprobantes
    {
        public frmListadoComprobantes()
        {
            InitializeComponent();
            this.btnFacturar.Location = new Point(157, 12);
        }

        public List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda> listaOPBusq = null;
        public List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna> listaColEnBusq = null;
        public List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG> columnasGrilla = null;

        private void frmListadoComprobantes_Load(object sender, EventArgs e)
        {
            //listaOPBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda>();
            //listaColEnBusq = new List<AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna>();
            //columnasGrilla = new List<AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG>();


            //listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.Articulo);
            //listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.CodigoAlfaNumerico);
            //listaOPBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmOpcionesDeBusqueda.ListaPrecio);

            //listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.CodigoAlfaNumerico);
            //listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Articulo);
            //listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.Existencia);
            //listaColEnBusq.Add(AIT.Stock.Presentacion.WIN.frmBuscarArticuloParaCompraVenta.enmColumna.PrecioVentaConIva);

            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Codigo);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Descripcion);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.Cantidad);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioSinIva);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PrecioUnitarioConIva);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.PorcentajeDescuento);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalSinIva);
            //columnasGrilla.Add(AIT.Ventas.Presentacion.WIN.frmComprobanteVenta.eColG.SubTotalConIva);
        }


        public override void MostrarComrobante(int codigoTipoComprobate, int idComprobante)
        {
            AIT.Ventas.Presentacion.WIN.frmComprobanteVenta frm = null;
            object objetoComp = null;
            switch (codigoTipoComprobate)
            {
                case (int)enmTiposComprobantes.Presupuesto:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN_Ventas.Mostrar_Presupuesto(this.MdiParent, objetoComp, true, AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, listaOPBusq, listaColEnBusq, columnasGrilla);
                    break;
                case (int)enmTiposComprobantes.Cotizacion:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN_Ventas.Mostrar_Nota_Pedido(this, objetoComp, true, false, AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, listaOPBusq, listaColEnBusq, columnasGrilla);
                    break;
                case (int)enmTiposComprobantes.CotizacionCredito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = CotizacionCreditoVenta_Controller.GetInstance();
                    frm.buscarArticulosXCodigoAlfa = AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos;
                    frm.OpcionesDeBusquedaArticulos = this.listaOPBusq;
                    frm.columnasAMostrarEnGrilla = this.columnasGrilla;
                    frm.ColumnasAMostrarEnBusquedaArticulos = this.listaColEnBusq;
                    UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.CotizacionDebito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = CotizacionDebitoVenta_Controller.GetInstance();
                    frm.buscarArticulosXCodigoAlfa = AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos;
                    frm.OpcionesDeBusquedaArticulos = this.listaOPBusq;
                    frm.columnasAMostrarEnGrilla = this.columnasGrilla;
                    frm.ColumnasAMostrarEnBusquedaArticulos = this.listaColEnBusq;
                    UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.Factura:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN_Ventas.Mostrar_Factura(this.MdiParent, objetoComp, true, false, AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, listaOPBusq, listaColEnBusq, columnasGrilla);
                    break;
                case (int)enmTiposComprobantes.Ticket:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = Ticket_Controller.GetInstance(AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, false);
                    frm.buscarArticulosXCodigoAlfa = AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos;
                    frm.OpcionesDeBusquedaArticulos = this.listaOPBusq;
                    frm.columnasAMostrarEnGrilla = this.columnasGrilla;
                    frm.ColumnasAMostrarEnBusquedaArticulos = this.listaColEnBusq;
                    UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.Ticket_Factura:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    frm = Ticket_Factura_Controller.GetInstance(AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, false);
                    frm.buscarArticulosXCodigoAlfa = AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos;
                    frm.OpcionesDeBusquedaArticulos = this.listaOPBusq;
                    frm.columnasAMostrarEnGrilla = this.columnasGrilla;
                    frm.ColumnasAMostrarEnBusquedaArticulos = this.listaColEnBusq;
                    UI_WIN.MostrarFormulario(this.MdiParent, frm, enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.LiquidacionDeCompra_Ventas:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN.MostrarFormulario(this.MdiParent, LiquidacionDeCompra_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.NotaCredito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN_Ventas.Mostrar_Nota_Credito(this.MdiParent, objetoComp, true, AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, listaOPBusq, listaColEnBusq, columnasGrilla);
                    break;
                case (int)enmTiposComprobantes.Ticket_NotaCredito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN.MostrarFormulario(this.MdiParent, Ticket_NotaCredito_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.NotaDebito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN_Ventas.Mostrar_Nota_Debito(this.MdiParent, objetoComp, true, false, AIT.Base.Entidades.Negocio.mostrarCodigoAlfa_Articulos, listaOPBusq, listaColEnBusq, columnasGrilla);
                    break;
                case (int)enmTiposComprobantes.Ticket_NotaDebito:
                    objetoComp = _poComprobanteVenta.ObtenerComprobante(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN.MostrarFormulario(this.MdiParent, Ticket_NotaDebito_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.Recibo:
                    objetoComp = this._PORecibos.ObtenerRecibo(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    if (((Recibo)objetoComp).esReciboACuenta)
                    {
                        UI_WIN.MostrarFormulario(this.MdiParent, ReciboDeValores_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    }
                    else
                    {
                        UI_WIN.MostrarFormulario(this.MdiParent, Recibo_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    }
                    break;
                case (int)enmTiposComprobantes.ReciboDeValores:
                    objetoComp = this._PORecibos.ObtenerRecibo(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN.MostrarFormulario(this.MdiParent, ReciboDeValores_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                case (int)enmTiposComprobantes.Retenciones:
                    objetoComp = this._PORecibos.ObtenerRecibo(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    if (((Recibo)objetoComp).esReciboACuenta)
                    {
                        UI_WIN.MostrarFormulario(this.MdiParent, ReciboDeValores_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    }
                    else
                    {
                        UI_WIN.MostrarFormulario(this.MdiParent, Recibo_Controller.GetInstance(), enmEstadosForms.Visualizando, objetoComp, true);
                    }
                    break;
                case (int)enmTiposComprobantes.ReciboSinMembrete:
                    objetoComp = this._PORecibos.ObtenerRecibo(idComprobante, AIT.Base.Entidades.Negocio.sucursalActual.nroSucursal);
                    UI_WIN.MostrarFormulario(this.MdiParent, Recibo_Controller.GetInstance(true, false), enmEstadosForms.Visualizando, objetoComp, true);
                    break;
                default:
                    break;
            }
        }
    }
}
