using AIT.Base.AccesoDatos;
using AIT.Common.Entidades.Comprobantes;
using AIT.Stock.AccesoDatos;
using AIT.Stock.Entidades;
using AIT.Ventas.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AIT.GES_TodoMoto.Presentacion.WIN
{
    public class IVentas_Manager_Controller : AIT.Ventas.LogicaNegocios.IVentas_Manager_Controller
    {
        public override bool ActualizarStockAlmacen(Helper helper, ItemComprobanteVenta item, int codigoAlmacen, decimal cantidad, decimal unidades, DateTime fechaHora, enmTiposMovimientosStock tipoMovimStock, ComprobanteVenta CompVta)
        {
            Articulo articulo = null;
            bool ok = false;
            DLStock_Manager _DLStock_Manager = new DLStock_Manager();
            MovimientoStock movimiento = null;
            AIT.Stock.AccesoDatos.DLArticulos dLArticulos = new DLArticulos();
            try
            {
                //****Registro el movimiento*******************
                if (tipoMovimStock != enmTiposMovimientosStock.SIN_MOVIMIENTO)
                {
                    articulo = dLArticulos.ObtenerArticulo_x_CodigoAlfa(helper, item.CodigoAlfaNumerico, 0);
                    if (articulo == null || articulo.idArticulo <= 0)
                    {
                        return false;
                    }

                    movimiento = new MovimientoStock(tipoMovimStock, CompVta.compGral.FechaComprobante, item.CodigoAlmacen, null, 0, null, articulo.Codigo, item.DescripcionArticulo, item.NroOriginal, unidades, cantidad, item.CodigoUnidadMedida, item.SimboloUnidadMedida, CompVta.compGral.idComprobante, CompVta.compGral.codigoTipoComprobante, "");
                    if (codigoAlmacen > 0)
                    {
                        movimiento.objAlmacen_Origen = AIT.Stock.AccesoDatos.DLAlmacenes.ObtenerAlmacen(helper, item.CodigoAlmacen);
                    }
                    if (tipoMovimStock == enmTiposMovimientosStock.ELIMINACION_COMPROBANTE_VENTA)
                    {
                        movimiento.Observaciones = "Elim. ";
                        if (CompVta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.NotaCredito || CompVta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.CotizacionCredito || CompVta.compGral.codigoTipoComprobante == (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Ticket_NotaCredito)
                        {
                            movimiento.esSalida = true;
                        }
                    }

                    movimiento.Observaciones = CompVta.compGral.AbrevTipoComprobante + " " + CompVta.compGral.Letra.ToString() + " " + string.Format("{0:D4}", CompVta.compGral.PuntoVenta) + " " + string.Format("{0:D8}", CompVta.compGral.NroComprobante) + " | Cliente: " + CompVta.Cliente.razonSocial;
                    if (AIT.Base.Entidades.Negocio.UsuarioLogueadoActual != null)
                    {
                        movimiento.Observaciones += " [Usuario: " + AIT.Base.Entidades.Negocio.UsuarioLogueadoActual.NombreUsuario + "]";
                    }
                    
                    if (movimiento.esSalida)
                    {
                        ok = _DLStock_Manager.DisminuirStock(helper, codigoAlmacen, articulo.Codigo, cantidad, fechaHora);
                    }
                    else
                    {
                        ok = _DLStock_Manager.IncrementarStock(helper, codigoAlmacen, articulo.Codigo, cantidad, fechaHora);
                    }

                    ok = _DLStock_Manager.AgregarMovimientoStock(helper, movimiento);
                }

                //**********************************************
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return ok;
        }


        //public virtual void ActualiarStock_De_Repositorio_Externo(ComprobanteVenta CompVta)
        //{
        //    bool ok = false;
        //    bool descargaStock = false;
        //    int CodigoArticulo = 0;
        //    int CodigoAlmacen = 0;
        //    decimal Cantidad = 0;
        //    decimal unidades = 0;
        //    Articulo articulo = null;
        //    DateTime fechaHora = DateTime.Now;
        //    MovimientoStock movimiento = null;
        //    string cadenaConexionBDStock = "";
        //    Helper helperExterno = null;
        //    Helper helper = new Helper();
        //    AIT.Stock.AccesoDatos.DLArticulos dLArticulos = new DLArticulos();

        //    try
        //    {
        //        if (CompVta != null)
        //        {
        //            if (CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.Cotizacion && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.CotizacionCredito && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.Factura && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.NotaCredito && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.Ticket && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.Ticket_Factura && CompVta.compGral.codigoTipoComprobante != (int)enmTiposComprobantes.Ticket_NotaCredito)
        //            {
        //                return;
        //            }
        //            descargaStock = true;
        //            if (CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.NotaCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.CotizacionCredito || CompVta.compGral.codigoTipoComprobante == (int)enmTiposComprobantes.Ticket_NotaCredito)
        //            {
        //                descargaStock = false;
        //            }

        //            cadenaConexionBDStock = Negocio.sucursalActual.cadenaConexionBDStock; //FuncionesUtiles.ObtenerValorElementoXML("C:\\A-IT\\ConfigPOS\\ConfigPOS.xml", "ConfigPOS/ConnDBStock");
        //            if (cadenaConexionBDStock.Trim().Length > 0)
        //            {
        //                helperExterno = new Helper(cadenaConexionBDStock);
        //            }
        //            else
        //            {
        //                return;
        //            }
        //            if (this._DLStock_Manager == null)
        //            {
        //                this._DLStock_Manager = new DLStock_Manager();
        //            }
        //            foreach (var item in CompVta.listaItems)
        //            {
        //                CodigoArticulo = FuncionesComunes.ConvertirValorAInt(item.CodigoArticulo);
        //                CodigoAlmacen = item.CodigoAlmacen;
        //                if (item.Unidades.Trim().Length > 0)
        //                {
        //                    unidades = FuncionesComunes.ConvertirValorADecimal(item.Unidades, AIT.Base.Entidades.Negocio.CantidadDecimalesCantidades());
        //                }
        //                if (CodigoArticulo > 0 && item.MueveStock)
        //                {
        //                    ok = false;
        //                    articulo = dLArticulos.ObtenerArticulo_x_CodigoAlfa(helperExterno, item.CodigoAlfaNumerico, 0);

        //                    if (articulo != null)
        //                    {
        //                        CodigoArticulo = articulo.Codigo;
        //                        Cantidad = FuncionesComunes.ConvertirValorADecimal(item.Cantidad, AIT.Base.Framework.eLugaresDecimales.DosDecimales);
        //                        if (descargaStock)
        //                        {
        //                            ok = _DLStock_Manager.DisminuirStock(helperExterno, CodigoAlmacen, CodigoArticulo, Cantidad, fechaHora);
        //                            movimiento = new MovimientoStock(enmTiposMovimientosStock.VENTA_PRODUCTO, CompVta.compGral.FechaComprobante, item.CodigoAlmacen, null, 0, null, CodigoArticulo, item.DescripcionArticulo, item.NroOriginal, unidades, Cantidad, item.CodigoUnidadMedida, item.SimboloUnidadMedida, CompVta.compGral.idComprobante, CompVta.compGral.codigoTipoComprobante, "");
        //                        }
        //                        else
        //                        {
        //                            ok = _DLStock_Manager.IncrementarStock(helperExterno, CodigoAlmacen, CodigoArticulo, Cantidad, fechaHora);
        //                            movimiento = new MovimientoStock(enmTiposMovimientosStock.DEVOLUCION_PRODUCTO, CompVta.compGral.FechaComprobante, item.CodigoAlmacen, null, 0, null, CodigoArticulo, item.DescripcionArticulo, item.NroOriginal, unidades, Cantidad, item.CodigoUnidadMedida, item.SimboloUnidadMedida, CompVta.compGral.idComprobante, CompVta.compGral.codigoTipoComprobante, "");
        //                        }


        //                        //****Registro el movimiento*******************
        //                        if (CodigoAlmacen > 0)
        //                        {
        //                            movimiento.objAlmacen_Origen = AIT.Stock.AccesoDatos.DLAlmacenes.ObtenerAlmacen(helperExterno, item.CodigoAlmacen);
        //                        }

        //                        movimiento.Observaciones = CompVta.compGral.AbrevTipoComprobante + " " + CompVta.compGral.Letra.ToString() + " " + string.Format("{0:D4}", CompVta.compGral.PuntoVenta) + " " + string.Format("{0:D8}", CompVta.compGral.NroComprobante) + " | Cliente: " + CompVta.Cliente.razonSocial;
        //                        if (AIT.Base.Entidades.Negocio.UsuarioLogueadoActual != null)
        //                        {
        //                            movimiento.Observaciones += " [Usuario: " + AIT.Base.Entidades.Negocio.UsuarioLogueadoActual.NombreUsuario + "]";
        //                        }
        //                        ok = _DLStock_Manager.AgregarMovimientoStock(helperExterno, movimiento);
        //                        if (ok)
        //                        {
        //                            helper.EjecutarNonQueryStringSQL("UPDATE Items_Comprobante_Venta SET idMovStock = " + movimiento.idMovimientoStock.ToString() + " WHERE idComprobante = " + CompVta.compGral.idComprobante.ToString() + " AND nroItem = " + item.nroItem.ToString());
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}
