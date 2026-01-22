using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using AIT.Base.Framework;
using AIT.Ventas.Entidades;
using CrystalDecisions.CrystalReports.Engine;
//using _2R_IT.E_Comp.Entidades;
//using _2R_IT.E_Comp.LNegoF:\Proyectos\AllianceIT\Clientes\TodoMoto\GES_TodoMoto\AIT.GES_TodoMoto.Presentacion.WIN\Reportes\CompElectronicos\ImpresionComprobante.cscios;

namespace AIT.GES_TodoMoto.Presentacion.WIN.Reportes.CompElectronicos
{
    public static class ImpresionComprobante
    {
        private static dsComprobantes _dsComprobantes = new dsComprobantes();

        //public static void VistaPrevia(_2R_IT.E_Comp.Entidades.Comprobante comprobante)
        //{
        //    frmVisorImpresion frm = new frmVisorImpresion();
        //    //frm.Reporte = ObtenerReporteComprobante(comprobante);
        //    frm.Reporte = ObtenerReporteComprobante_OyD(comprobante);
        //    frm.ShowDialog();
        //}

        public static string CalcularDigitoVerificador_Modulo10(string cadenaDigitos)
        {
            int i;
            string cod;
            //string digito;
            int sumaImpares;
            int sumaPares;
            int total;
            int digito;
            string CodBarra;
            cod = cadenaDigitos;

            CodBarra = cod;

            //Sumar todos los caracteres impares y los pares
            sumaPares = 0;
            sumaImpares = 0;
            i = 1;
            foreach (char item in cod)
            {
                digito = int.Parse(item.ToString());
                //if i Mod 2 = 0 es par
                if (i % 2 == 0)
                {
                    // es par
                    sumaPares += digito;
                }
                else
                {
                    sumaImpares += digito;
                }
                i++;
            }

            //Multiplico la suma de impares x 3
            sumaImpares = sumaImpares * 3;

            //Sumo los resultados
            total = sumaPares + sumaImpares;

            //Buscar el menor número que sumado al resultado obtenido en la etapa 4 dé un número múltiplo de 10. 
            //Este será el valor del dígito verificador del módulo 10
            digito = 10 - (total % 10);
            if (digito == 10)
            {
                digito = 0;
            }

            return digito.ToString();
        }

        
        private static void ObtenerCodigoYTipoComprobante(int codigoTipoComp, string letraComp, out string tipoComprobante, out string codigoTipoComprobante)
        {
            tipoComprobante = "";
            codigoTipoComprobante = "";
            switch (codigoTipoComp)
            {
                case (int) AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.Factura:
                    tipoComprobante = "Factura";
                    if (letraComp.Trim().ToUpper() == "A")
                    {
                        codigoTipoComprobante = "001";
                    }
                    else if (letraComp.Trim().ToUpper() == "B")
                    {
                        codigoTipoComprobante = "006";
                    }
                    else if (letraComp.Trim().ToUpper() == "C")
                    {
                        codigoTipoComprobante = "011";
                    }
                    else if (letraComp.Trim().ToUpper() == "E")
                    {
                        codigoTipoComprobante = "019";
                    }
                    break;
                case (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.NotaCredito:
                    tipoComprobante = "Nota Crédito";
                    if (letraComp.Trim().ToUpper() == "A")
                    {
                        codigoTipoComprobante = "003";
                    }
                    else if (letraComp.Trim().ToUpper() == "B")
                    {
                        codigoTipoComprobante = "008";
                    }
                    else if (letraComp.Trim().ToUpper() == "C")
                    {
                        codigoTipoComprobante = "013";
                    }
                    else if (letraComp.Trim().ToUpper() == "E")
                    {
                        codigoTipoComprobante = "021";
                    }
                    break;
                case (int)AIT.Common.Entidades.Comprobantes.enmTiposComprobantes.NotaDebito:
                    tipoComprobante = "Nota Débito";
                    if (letraComp.Trim().ToUpper() == "A")
                    {
                        codigoTipoComprobante = "002";
                    }
                    else if (letraComp.Trim().ToUpper() == "B")
                    {
                        codigoTipoComprobante = "007";
                    }
                    else if (letraComp.Trim().ToUpper() == "C")
                    {
                        codigoTipoComprobante = "012";
                    }
                    else if (letraComp.Trim().ToUpper() == "E")
                    {
                        codigoTipoComprobante = "020";
                    }
                    break;
                default:
                    break;
            }
        }
        
        public static CrystalDecisions.CrystalReports.Engine.ReportDocument ObtenerReporteComprobante(AIT.Ventas.Entidades.ComprobanteVenta comprobante, System.Drawing.Image qr = null)
        {
            CrystalDecisions.CrystalReports.Engine.ReportDocument reporte = null;
            dsComprobantes.ComprobanteRow filaComp = null;
            dsComprobantes.ItemsComprobanteRow filaItem = null;
            string tipoComprobante="Sin Definir";
            string categoriaFiscal = "CONSUMIDOR FINAL";
            string codigoTipoComp = "";
            string direccion = "";
            string codigoBarras = "";
            string digitoVerificador = "";
            bool esDNI = true;
            byte[] imageData;
            InfoCompQR infoCompQR = null;
            JavaScriptSerializer js = null;
            string json = "";
            string jsonB64 = "";
            try
            {
                if (comprobante != null)
                {
                    if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                    {
                        reporte = new rptComprobante_A();
                    }
                    else
                    {
                        reporte = new rptComprobante_BC();
                    }
                    _2R_IT.E_Comp.Entidades.Config.CargarDatosConfiguracion();
                   // ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtNombreFantasia"]).Text = _2R_IT.E_Comp.Entidades.Config.NombreFantasia_Emisor;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtRazonSocial_Emisor"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.razonSocial;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtDireccion_Emisor"]).Text = _2R_IT.E_Comp.Entidades.Config.Domicilio_Emisor;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTelFax_Emisor"]).Text = _2R_IT.E_Comp.Entidades.Config.Telefono_Emisor;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtEmail_Emisor"]).Text = _2R_IT.E_Comp.Entidades.Config.Email_Emisor;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Cons. Final";
                    
                    switch (AIT.Common.Entidades.Config.ConfigPOS.CodigoCategoriaFiscalEmisor)
                    {
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.ConsumidorFinal:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Cons. Final";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.Exento:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Exento";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.MonotributistaSocial:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Monotrib. Social";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.Monotributo:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Monotributo";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.NoCategorizado:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "No Categorizado";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.NoResponsable:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "No Responsable";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.ResponsableInscripto:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Responsable Inscripto";
                            break;
                        case (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.ResponsableNoInscripto:
                            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategoriaFiscal_Emisor"]).Text = "Responsable No Inscripto";
                            break;
                        default:
                            break;
                    }
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCuit_Emisor"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.cuitEmpresa;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtIngBrutos_Emisor"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.nroInscIngBrutos;
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtFechaInicioActividades"]).Text = AIT.Base.Entidades.Negocio.DatosEmpresa.fechaInicioActividades;

                    ObtenerCodigoYTipoComprobante(comprobante.compGral.codigoTipoComprobante, comprobante.compGral.Letra.ToString(), out tipoComprobante, out codigoTipoComp);

                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCodigoTipoComp"]).Text = "Cód.: " + codigoTipoComp;

                    ((TextObject)reporte.ReportDefinition.Sections[2].ReportObjects["lblTipoDoc_Cliente"]).Text = "DNI:";
                    if (AIT.Base.Framework.FuncionesComunes.ValidarCuit(comprobante.Cliente.nroCuit))
                    {
                        esDNI = false;
                        ((TextObject)reporte.ReportDefinition.Sections[2].ReportObjects["lblTipoDoc_Cliente"]).Text = "CUIT/CUIL:";
                    }
                    
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCompAsoc"]).Text = comprobante.ObtenerString_ComprobantesAsoc();
                    
                    
                    categoriaFiscal = comprobante.Cliente.categoriaFiscal.DescripcionCategoria.ToUpper(); 

                    dsComprobantes dsComprobante = new dsComprobantes();
                    filaComp = dsComprobante.Comprobante.NewComprobanteRow();
                    filaComp["idComp"] = 1;
                    filaComp["tipoComprobante"] = tipoComprobante;
                    filaComp["fecha"] = comprobante.compGral.FechaComprobante.ToShortDateString();
                    filaComp["fechaVto"] = comprobante.fechaVencimiento.ToShortDateString();
                    filaComp["ptoVta"] = string.Format("{0:D4}", comprobante.compGral.PuntoVenta);
                    filaComp["nroComprobante"] = string.Format("{0:D8}", comprobante.compGral.NroComprobante);
                    filaComp["letra"] = comprobante.compGral.Letra.ToString();
                    filaComp["RazonSocial_Cliente"] = comprobante.Cliente.razonSocial;
                    direccion = comprobante.Cliente.domicilio.Direccion;
                    if (comprobante.Cliente.domicilio.localidad !=null)
                    {
                        direccion += " - " + comprobante.Cliente.domicilio.localidad.NombreLocalidad;
                        direccion += ", " + comprobante.Cliente.domicilio.localidad.Provincia.NombreProvincia;
                    }
                    filaComp["Direccion_Cliente"] = direccion;
                    filaComp["CategoriaFiscal_Cliente"] = categoriaFiscal ;
                    filaComp["CUIT_Cliente"] = comprobante.Cliente.nroCuit;
                    if (esDNI)
                    {
                        filaComp["CUIT_Cliente"] = comprobante.Cliente.nroDocumento.ToString("N0");
                    }
                    
                    filaComp["CondicionDeVenta"] = "Cuenta Corriente";
                    if (comprobante.esVentaContado)
                    {
                        filaComp["CondicionDeVenta"] = "Contado";
                    }
                    filaComp["Remitos"] = comprobante.compGral.NroRemito;
                    filaComp["SubTotal"] = comprobante.SubTotal.ToString("N2");
                    filaComp["porcentDtoGral"] = comprobante.PorcentajeDescuento.ToString("N2");
                    filaComp["porcentRgoGral"] = comprobante.PorcentajeRecargo.ToString("N2");
                    filaComp["montoDtoGral"] = (comprobante.MontoDescuentoConIva * -1).ToString("N2");
                    filaComp["montoRgoGral"] = comprobante.MontoRecargoConIva.ToString("N2");
                    if (comprobante.compGral.Letra.ToString().ToUpper()=="A")
                    {
                        filaComp["montoDtoGral"] = (comprobante.MontoDescuentoSinIva * -1).ToString("N2");
                        filaComp["montoRgoGral"] = comprobante.MontoRecargoSinIva.ToString("N2");
                        filaComp["ImporteNetoGravado"] = comprobante.SubTotalNeto.ToString("N2");
                        filaComp["ImporteNetoNoGravado"] = comprobante.SubTotalNeto_No_Gravado.ToString("N2");
                        filaComp["ImporteTotalIVA"] = comprobante.MontoTotalIVA.ToString("N2");
                    }
                    else
                    {
                        filaComp["ImporteNetoGravado"] = (comprobante.SubTotal + comprobante.MontoRecargoConIva - comprobante.MontoDescuentoConIva).ToString("N2");
                    }
                    filaComp["ImporteTotalOtrosTributos"] = comprobante.MontoTotalOtrosImp.ToString("N2");
                    filaComp["TotalEnLetras"] = AIT.Base.Framework.FuncionesComunes.ConvertirMontoATexto(comprobante.MontoTotal, "") + "  .---";
                    filaComp["TotalComprobante"] = comprobante.MontoTotal.ToString("N2");
                    filaComp["CAE"] = comprobante.compGral.CAE;
                    if (comprobante.compGral.fechaVtoCAE>DateTime.Parse("01/01/2000"))
                    {
                        filaComp["FechaVtoCAE"] = comprobante.compGral.fechaVtoCAE.ToShortDateString();
                    }
                    

                    infoCompQR = new InfoCompQR();
                    infoCompQR.ver = 1;
                    if (FuncionesComunes.IsNumeric(comprobante.compGral.CAE))
                    {
                        infoCompQR.codAut = FuncionesComunes.ConvertirValorALong(comprobante.compGral.CAE);
                    }                    
                    infoCompQR.fecha = comprobante.compGral.FechaComprobante.Year.ToString() + "-" + string.Format("{0:D2}", comprobante.compGral.FechaComprobante.Month) + "-" + string.Format("{0:D2}", comprobante.compGral.FechaComprobante.Day);
                    infoCompQR.cuit = FuncionesComunes.ConvertirValorALong(AIT.Base.Entidades.Negocio.sucursalActual.cuit.Trim().Replace("-", "").Replace(".", ""));
                    infoCompQR.importe = FuncionesComunes.ConvertirValorADecimal(comprobante.MontoTotal.ToString("N2"), 2);//.Replace(",", ".");
                    infoCompQR.moneda = "PES";
                    infoCompQR.ctz = 1;
                    infoCompQR.nroCmp = comprobante.compGral.NroComprobante;
                    infoCompQR.ptoVta = comprobante.compGral.PuntoVenta;
                    switch (comprobante.compGral.codigoTipoComprobante)
                    {
                        case 1: //Factura
                            if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                            {
                                infoCompQR.tipoCmp = 1;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "B")
                            {
                                infoCompQR.tipoCmp = 6;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "C")
                            {
                                infoCompQR.tipoCmp = 11;
                            }
                            break;
                        case 2: //Nota Credito
                            if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                            {
                                infoCompQR.tipoCmp = 3;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "B")
                            {
                                infoCompQR.tipoCmp = 8;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "C")
                            {
                                infoCompQR.tipoCmp = 13;
                            }
                            break;
                        case 3: //Nota Debito
                            if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                            {
                                infoCompQR.tipoCmp = 2;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "B")
                            {
                                infoCompQR.tipoCmp = 7;
                            }
                            else if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "C")
                            {
                                infoCompQR.tipoCmp = 12;
                            }
                            break;
                        default:
                            break;
                    }

                    infoCompQR.tipoCodAut = "E";
                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "DNI:"; 
                    if (comprobante.Cliente.nroCuit.Trim().Length == 0)
                    {
                        comprobante.Cliente.nroCuit = "0";
                    }
                    if (comprobante.Cliente.tipoDoc.Trim().ToUpper() == "CUIT")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "CUIT:";
                        infoCompQR.tipoDocRec = 80;
                        infoCompQR.nroDocRec = FuncionesComunes.ConvertirValorALong(comprobante.Cliente.nroCuit.Replace("-", "").Replace(".", ""));
                    }
                    else if (comprobante.Cliente.tipoDoc.Trim().ToUpper() == "CUIL")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "CUIL:";
                        infoCompQR.tipoDocRec = 86;
                        infoCompQR.nroDocRec = FuncionesComunes.ConvertirValorALong(comprobante.Cliente.nroCuit.Replace("-", "").Replace(".", ""));

                    }
                    else if (comprobante.Cliente.tipoDoc.Trim().ToUpper() == "DNI")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "DNI:";
                        infoCompQR.tipoDocRec = 96;
                        infoCompQR.nroDocRec = FuncionesComunes.ConvertirValorALong(comprobante.Cliente.nroDocumento.ToString().Replace("-", "").Replace(".", ""));
                    }
                    else if (comprobante.Cliente.tipoDoc.Trim().ToUpper() == "LE")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "LE:";
                        infoCompQR.tipoDocRec = 89;
                        infoCompQR.nroDocRec = FuncionesComunes.ConvertirValorALong(comprobante.Cliente.nroDocumento.ToString().Replace("-", "").Replace(".", ""));
                    }
                    else if (comprobante.Cliente.tipoDoc.Trim().ToUpper() == "LC")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "LC:";
                        infoCompQR.tipoDocRec = 90;
                        infoCompQR.nroDocRec = FuncionesComunes.ConvertirValorALong(comprobante.Cliente.nroDocumento.ToString().Replace("-", "").Replace(".", ""));
                    }
                    else
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["lblTipoDoc_Cliente"]).Text = "DNI:";
                        infoCompQR.tipoDocRec = 99;
                    }

                    js = new JavaScriptSerializer();
                    json = js.Serialize(infoCompQR);
                    jsonB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                    json = "https://www.afip.gob.ar/fe/qr/" + "?p=" + jsonB64;
                    filaComp["codigoQR"] = FuncionesComunes.ConvertirImagenAByte(FuncionesComunes.ObtenerImagenQR(json, ZXing.QrCode.Internal.ErrorCorrectionLevel.L));


                    dsComprobante.Comprobante.AddComprobanteRow(filaComp);

                    int i = 1;
                    foreach (var item in comprobante.listaItems)
                    {
                        if (item.DescripcionArticulo.Trim().Length > 0)
                        {
                            filaItem = dsComprobante.ItemsComprobante.NewItemsComprobanteRow();
                            filaItem["idComp"] = 1;
                            filaItem["nroItem"] = i;
                            filaItem["Codigo"] = item.CodigoAlfaNumerico;
                            filaItem["Descripcion"] = item.DescripcionArticulo;
                            filaItem["Cantidad"] = item.Cantidad;
                            filaItem["Unidades"] = item.Unidades;
                            filaItem["UnidadMedida"] = item.SimboloUnidadMedida;
                            filaItem["AlicuotaIVA"] = item.AlicuotaIva.ToString("N2");
                            filaItem["PorcentDto"] = item.PorcentajeDescuento;
                            filaItem["PrecioUnitario"] = item.PrecioVentaConIva.ToString("N2");
                            filaItem["SubTotal"] = item.SubTotal;
                            if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                            {
                                filaItem["PrecioUnitario"] = item.PrecioVentaSinIva.ToString("N2");
                                filaItem["SubTotal"] = item.SubTotalSinIva;
                            }
                            i++;
                            dsComprobante.ItemsComprobante.AddItemsComprobanteRow(filaItem);
                        }
                    }
                    
                    reporte.SetDataSource(dsComprobante);
                    i = 0;
                    if (comprobante.compGral.Letra.ToString().Trim().ToUpper() == "A")
                    {
                        foreach (var iva in comprobante.listaImpuestos)
                        {
                            if (iva.EsIVA && iva.MontoImpuesto > 0)
                            {
                                i++;
                                switch (i)
                                {
                                    case 1:
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_1"]).Text = iva.NombreImpuesto;
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_1"]).Text = "";
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_1"]).Text = iva.MontoImpuesto.ToString("N2");
                                        break;
                                    case 2:
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_2"]).Text = iva.NombreImpuesto;
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_2"]).Text = "";
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_2"]).Text = iva.MontoImpuesto.ToString("N2");
                                        break;
                                    case 3:
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_3"]).Text = iva.NombreImpuesto;
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_3"]).Text = "";
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_3"]).Text = iva.MontoImpuesto.ToString("N2");
                                        break;
                                    case 4:
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_4"]).Text = iva.NombreImpuesto;
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_4"]).Text = "";
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_4"]).Text = iva.MontoImpuesto.ToString("N2");
                                        break;
                                    case 5:
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_5"]).Text = iva.NombreImpuesto;
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_5"]).Text = "";
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_5"]).Text = iva.MontoImpuesto.ToString("N2");
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                    foreach (var imp in comprobante.listaImpuestos)
                    {
                        if (!imp.EsIVA && imp.MontoImpuesto > 0)
                        {
                            i++;
                            switch (i)
                            {
                                case 1:
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_1"]).Text = imp.NombreImpuesto;
                                    if (imp.AlicuotaImpuesto != 0)
                                    {
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_1"]).Text = "";
                                    }                                    
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_1"]).Text = imp.MontoImpuesto.ToString("N2");
                                    break;
                                case 2:
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_2"]).Text = imp.NombreImpuesto;
                                    if (imp.AlicuotaImpuesto != 0)
                                    {
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_2"]).Text = "";
                                    }
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_2"]).Text = imp.MontoImpuesto.ToString("N2");
                                    break;
                                case 3:
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_3"]).Text = imp.NombreImpuesto;
                                    if (imp.AlicuotaImpuesto != 0)
                                    {
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_3"]).Text = "";
                                    }
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_3"]).Text = imp.MontoImpuesto.ToString("N2");
                                    break;
                                case 4:
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_4"]).Text = imp.NombreImpuesto;
                                    if (imp.AlicuotaImpuesto != 0)
                                    {
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_4"]).Text = "";
                                    }
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_4"]).Text = imp.MontoImpuesto.ToString("N2");
                                    break;
                                case 5:
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_5"]).Text = imp.NombreImpuesto;
                                    if (imp.AlicuotaImpuesto != 0)
                                    {
                                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtAlicuota_5"]).Text = "";
                                    }
                                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_5"]).Text = imp.MontoImpuesto.ToString("N2");
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    //codigoBarras = AIT.Base.Entidades.Negocio.sucursalActual.cuit.Replace("-", "") + codigoTipoComp + string.Format("{0:D5}", comprobante.compGral.PuntoVenta) + comprobante.compGral.CAE + comprobante.compGral.fechaVtoCAE.Year.ToString() + string.Format("{0:D2}", comprobante.compGral.fechaVtoCAE.Month) + string.Format("{0:D2}", comprobante.compGral.fechaVtoCAE.Day);
                    //digitoVerificador = CalcularDigitoVerificador_Modulo10(codigoBarras);
                    //((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigoBarras"]).Text = codigoBarras + digitoVerificador;
                    //((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigoBarrasNros"]).Text = codigoBarras + digitoVerificador;

                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtLeyenda"]).Text = "";
                    if (AIT.Common.Entidades.Config.ConfigPOS.CodigoCategoriaFiscalEmisor == (int)AIT.Common.Entidades.CGral.enmCategoriasFiscales.ResponsableInscripto && comprobante.Cliente.categoriaFiscal.enmCategoriaFiscal == AIT.Common.Entidades.CGral.enmCategoriasFiscales.Monotributo)
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtLeyenda"]).Text = "EL CREDITO FISCAL DISCRIMINADO EN EL PRESENTE COMPROBANTE SOLO PODRA SER COMPUTADO A EFECTOS DEL PROCEDIMIENTO PERMANENTE DE TRANSICION AL REGIMEN GENERAL - CAPITULO IV DE LA LEY N° 27618";
                    }
                    if (comprobante.compGral.Letra.ToString().ToUpper() != "A")
                    {
                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_1"]).Text = "IVA Contenido";
                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_1"]).Text = comprobante.MontoTotalIVA.ToString("N2");
                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTributo_2"]).Text = "Otros Imp. Nacionales";
                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImporteTributo_2"]).Text = comprobante.MontoTotalOtrosImp.ToString("N2");
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return reporte;
        }

        public static byte[] ImageToByte(Image img)
        {
            ImageConverter converter = new ImageConverter();
            return (byte[])converter.ConvertTo(img, typeof(byte[]));
        }

        //private static CrystalDecisions.CrystalReports.Engine.ReportDocument ObtenerReporteComprobante_OyD(_2R_IT.E_Comp.Entidades.Comprobante comprobante)
        //{
        //    CrystalDecisions.CrystalReports.Engine.ReportDocument reporte = null;

        //    string tipoComprobante = "Sin Definir";
        //    string categoriaFiscal = "CONSUMIDOR FINAL";
        //    string codigoTipoComp = "";
        //    string codigoBarras = "";
        //    string digitoVerificador = "";
        //    try
        //    {
        //        if (comprobante != null)
        //        {
        //            if (comprobante.Encabezado.LetraComprobante.Trim().ToUpper() == "A")
        //            {
        //                reporte = new rptComprobante_OyD_A();
        //            }
        //            else
        //            {
        //                reporte = new rptComprobante_OyD_BC();
        //                ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtLetra_1"]).Text = comprobante.Encabezado.LetraComprobante;
        //                ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtLetra_2"]).Text = comprobante.Encabezado.LetraComprobante;
        //            }

        //            ObtenerCodigoYTipoComprobante(comprobante.Encabezado.TipoComprobanteAFIP, out tipoComprobante, out codigoTipoComp);
        //            categoriaFiscal = ObtenerCategFiscal(comprobante.Encabezado.Cliente.CategoriaFiscal);

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTipoComp_1"]).Text = tipoComprobante;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTipoComp_2"]).Text = tipoComprobante;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCodigoTipoComp_1"]).Text = "Cód.: " + codigoTipoComp;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigoTipoComp_2"]).Text = "Cód.: " + codigoTipoComp;

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtNroComp_1"]).Text = string.Format("{0:D4}", comprobante.Encabezado.PuntoVenta) + "-"+ string.Format("{0:D8}", comprobante.Encabezado.NroComprobante_Desde);
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtNroComp_2"]).Text = string.Format("{0:D4}", comprobante.Encabezado.PuntoVenta) + "-" + string.Format("{0:D8}", comprobante.Encabezado.NroComprobante_Desde);
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtFecha_1"]).Text = comprobante.Encabezado.Fecha.ToShortDateString();
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtFecha_2"]).Text = comprobante.Encabezado.Fecha.ToShortDateString();
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCuit_Emisor_1"]).Text = Config.NroDoc_Emisor;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCuit_Emisor_2"]).Text = Config.NroDoc_Emisor;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtIngBrutos_Emisor_1"]).Text = Config.NroIngBrutos_Emisor;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtIngBrutos_Emisor_2"]).Text = Config.NroIngBrutos_Emisor;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtFechaInicioActividades_1"]).Text = Config.FechaInicioActividades_Emisor;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtFechaInicioActividades_2"]).Text = Config.FechaInicioActividades_Emisor;

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtRazonSocial_1"]).Text = comprobante.Encabezado.Cliente.RazonSocial;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtRazonSocial_2"]).Text = comprobante.Encabezado.Cliente.RazonSocial;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCategFiscal_1"]).Text = categoriaFiscal;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCategFiscal_2"]).Text = categoriaFiscal;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtDomicilio_1"]).Text = comprobante.Encabezado.Cliente.Domicilio;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtDomicilio_2"]).Text = comprobante.Encabezado.Cliente.Domicilio;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCUIT_1"]).Text = comprobante.Encabezado.Cliente.Cuit_Cuil_NroDoc.ToString();
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCUIT_2"]).Text = comprobante.Encabezado.Cliente.Cuit_Cuil_NroDoc.ToString();
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCondVenta_1"]).Text = comprobante.CondicionDeVenta;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCondVenta_2"]).Text = comprobante.CondicionDeVenta; 


        //            int i = 1;
        //            foreach (var item in comprobante.Items)
        //            {
        //                if (item.Descripcion.Trim().Length > 0 && i <= 10)
        //                {
        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCodigo_1" + i.ToString()]).Text = item.Codigo;
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigo_2" + i.ToString()]).Text = item.Codigo;

        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtDescripcion_1" + i.ToString()]).Text = item.Descripcion;
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtDescripcion_2" + i.ToString()]).Text = item.Descripcion;

        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCantidad_1" + i.ToString()]).Text = item.Cantidad.ToString("N2");
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCantidad_2" + i.ToString()]).Text = item.Cantidad.ToString("N2");

        //                    if (reporte.GetType()==typeof(rptComprobante_OyD_A))
        //                    {
        //                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtIVA_1" + i.ToString()]).Text = item.Alicuota_IVA.ToString("N2");
        //                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtIVA_2" + i.ToString()]).Text = item.Alicuota_IVA.ToString("N2");

        //                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtPrecioUnitario_1" + i.ToString()]).Text = item.PrecioUnitario_SinIVA.ToString("N2");
        //                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtPrecioUnitario_2" + i.ToString()]).Text = item.PrecioUnitario_SinIVA.ToString("N2");

        //                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtSubTotal_1" + i.ToString()]).Text = item.SubTotal_SinIVA.ToString("N2");
        //                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtSubTotal_2" + i.ToString()]).Text = item.SubTotal_SinIVA.ToString("N2");
        //                    }
        //                    else
        //                    {
        //                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtPrecioUnitario_1" + i.ToString()]).Text = item.PrecioUnitario_ConIVA.ToString("N2");
        //                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtPrecioUnitario_2" + i.ToString()]).Text = item.PrecioUnitario_ConIVA.ToString("N2");

        //                        ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtSubTotal_1" + i.ToString()]).Text = item.SubTotal_ConIVA.ToString("N2");
        //                        ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtSubTotal_2" + i.ToString()]).Text = item.SubTotal_ConIVA.ToString("N2");
        //                    }

        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtBonif_1" + i.ToString()]).Text = item.PorcentajeDescuento.ToString("N2");
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtBonif_2" + i.ToString()]).Text = item.PorcentajeDescuento.ToString("N2");

        //                    i++;
        //                }
        //            }

        //            i = 1;
        //            foreach (var imp in comprobante.listaOtrosTributos)
        //            {
        //                if (imp.Importe > 0 && i <=3 )
        //                {
        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtImpuesto_1" + i.ToString()]).Text = imp.Denominacion;
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtImpuesto_2" + i.ToString()]).Text = imp.Denominacion;

        //                    ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtMontoImpuesto_1" + i.ToString()]).Text = imp.Importe.ToString("N2");
        //                    ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtMontoImpuesto_2" + i.ToString()]).Text = imp.Importe.ToString("N2");

        //                    i++;
        //                }
        //            }

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtSubTotal_1"]).Text = comprobante.SubTotal.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtSubTotal_2"]).Text = comprobante.SubTotal.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtPorcentDtoGral_1"]).Text = comprobante.Porcentaje_Descuento_Gral.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtPorcentDtoGral_2"]).Text = comprobante.Porcentaje_Descuento_Gral.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtPorcentRgoGral_1"]).Text = comprobante.Porcentaje_Recargo_Gral.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtPorcentRgoGral_2"]).Text = comprobante.Porcentaje_Recargo_Gral.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtMontoDescuentoGral_1"]).Text = comprobante.Monto_Descuento_Gral.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtMontoDescuentoGral_2"]).Text = comprobante.Monto_Descuento_Gral.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtMontoRecargoGral_1"]).Text = comprobante.Monto_Recargo_Gral.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtMontoRecargoGral_2"]).Text = comprobante.Monto_Recargo_Gral.ToString("N2");

        //            if (reporte.GetType() == typeof(rptComprobante_OyD_A))
        //            {
        //                ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtNetoGravado_1"]).Text = comprobante.SubTotal_Neto.ToString("N2");
        //                ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtNetoGravado_2"]).Text = comprobante.SubTotal_Neto.ToString("N2");

        //                ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtNetoNoGravado_1"]).Text = comprobante.SubTotal_Neto_No_Gravado.ToString("N2");
        //                ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtNetoNoGravado_2"]).Text = comprobante.SubTotal_Neto_No_Gravado.ToString("N2");

        //                ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTotal_IVA_1"]).Text = comprobante.MontoTotal_IVA.ToString("N2");
        //                ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTotal_IVA_2"]).Text = comprobante.MontoTotal_IVA.ToString("N2");
        //            }

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTotal_OtrosTributos_1"]).Text = comprobante.MontoTotal_OtrosTributos.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTotal_OtrosTributos_2"]).Text = comprobante.MontoTotal_OtrosTributos.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTotal_1"]).Text = comprobante.MontoTotal_Comprobante.ToString("N2");
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTotal_2"]).Text = comprobante.MontoTotal_Comprobante.ToString("N2");

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtTotalEnLetras_1"]).Text = FuncionesUtiles.ConvertirMontoATexto(comprobante.MontoTotal_Comprobante, "Pesos").ToUpper() + ".-";
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtTotalEnLetras_2"]).Text = FuncionesUtiles.ConvertirMontoATexto(comprobante.MontoTotal_Comprobante, "Pesos").ToUpper() + ".-";

        //            codigoBarras = Config.NroDoc_Emisor + codigoTipoComp + string.Format("{0:D5}", comprobante.Encabezado.PuntoVenta) + comprobante.CAE + comprobante.fechaVtoCAE.Year.ToString() + string.Format("{0:D2}", comprobante.fechaVtoCAE.Month) + string.Format("{0:D2}", comprobante.fechaVtoCAE.Day);
        //            digitoVerificador = CalcularDigitoVerificador_Modulo10(codigoBarras);
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCodigoBarras_1"]).Text = codigoBarras + digitoVerificador;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigoBarras_2"]).Text = codigoBarras + digitoVerificador;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCodigoBarrasNros_1"]).Text = codigoBarras + digitoVerificador;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCodigoBarrasNros_2"]).Text = codigoBarras + digitoVerificador;

        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtCAE_1"]).Text = comprobante.CAE;
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtCAE_2"]).Text = comprobante.CAE;
        //            ((TextObject)reporte.ReportDefinition.Sections[1].ReportObjects["txtVtoCAE_1"]).Text = comprobante.fechaVtoCAE.ToShortDateString();
        //            ((TextObject)reporte.ReportDefinition.Sections[4].ReportObjects["txtVtoCAE_2"]).Text = comprobante.fechaVtoCAE.ToShortDateString();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //    return reporte;
        //}
    }
}
