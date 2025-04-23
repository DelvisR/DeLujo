using CajaMenu.Data;
using CajaMenu.Models;
using System.Collections;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Text;


namespace CajaMenu.Helpers
{
    public static class PrintHelper
    {

        #region Imprimir Texto Plano

        #region Clase para generar ticket

        // La clase "CreaTicket" tiene varios metodos para imprimir con diferentes formatos (izquierda, derecha, centrado, desripcion precio,etc), a
        // continuacion se muestra el metodo con ejemplo de parametro que acepta, longitud maxima y un ejemplo de como imprimira, esta clase esta 
        // basada en una impresora Epson de matriz de puntos con impresion maxima de 40 caracteres por renglon
        // METODO                                      MAX_LONG                        EJEMPLOS
        //--------------------------------------------------------------------------------------------------------------------------
        // TextoIzquierda("Empleado 1")                    40                      Empleado 1      
        // TextoDerecha("Caja 1")                          40                                                        Caja 1
        // TextoCentro("Ticket")                           40                                         Ticket   
        // TextoExtremos("Fecha 6/1/2011","Hora:13:25")     18 y 18                 Fecha 6/1/2011                Hora:13:25
        // EncabezadoVenta()                                n/a                     Articulo        Can    P.Unit    Importe
        // LineasGuion()                                    n/a                     ----------------------------------------
        // AgregaArticulo("Aspirina","2",45.25,90.5)        16,3,10,11              Aspirina          2    $45.25     $90.50
        // LineasTotales()                                  n/a                                                ----------
        // AgregaTotales("Subtotal",235.25)                 25 y 15                Subtotal                         $235.25
        // LineasAsterisco()                                n/a                     ****************************************
        // LineasIgual()                                    n/a                     ========================================
        // CortaTicket()
        // AbreCajon()
        public class CreaTicket
        {
            //public TipImpresora TipoImpresora = new TipImpresora();
            private string ticket = "";
            private string parte1, parte2;
            private string impresora = ""; // nombre exacto de la impresora como esta en el panel de control
            private int max, cort;

            private StringBuilder cadenaImpresion = new StringBuilder();

            public string TipoImpresora
            {
                get { return impresora; }
                set { impresora = value; }
            }

            public bool EnLote { get; set; }

            public string NombreDocumento { get; set; }

            public void LineasGuion()
            {
                ticket = "----------------------------------------\n"; // agrega lineas separadoras -
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasCorte()
            {
                ticket = "-    -    -    -    -    -    -    -   -\n"; // agrega lineas separadoras -
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasAsterisco()
            {
                ticket = "****************************************\n"; // agrega lineas separadoras *
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasIgual()
            {
                ticket = "========================================\n"; // agrega lineas separadoras =
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasTotales()
            {
                ticket = "                             -----------\n";
                // agrega lineas de total
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasTotalesIgual()
            {
                ticket = "                             ===========\n";
                // agrega lineas de total
                SendStringToPrinter(ticket); // imprime linea
            }

            public void EncabezadoVenta()
            {
                ticket = "Producto        Can    Precio    Importe\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void EncabezadoArea()
            {
                ticket = "Producto                        Cantidad\n"; // agrega lineas de  encabezados
                //ticket = "Producto                      Cant  Llev\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void EncabezadoAreaLlevar()
            {
                ticket = "Producto                      Cant  Llev\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoIzquierda(string par1) // agrega texto a la izquierda
            {
                var cad = par1;
                while (cad.Length > 0)
                {
                    var subCad = cad.Substring(0, cad.Length > 40 ? 40 : cad.Length);
                    ticket = subCad.Trim() + "\n";
                    SendStringToPrinter(ticket); // imprime texto
                    cad = cad.Remove(0, subCad.Length);
                }
                //max = par1.Length;
                //if (max > 40) // **********
                //{
                //    cort = max - 40;
                //    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                //}
                //else
                //{
                //    parte1 = par1;
                //} // **********
                //ticket = parte1 + "\n";
                //SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoDerecha(string par1)
            {
                ticket = "";
                max = par1.Length;
                if (max > 40) // **********
                {
                    cort = max - 40;
                    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                max = 40 - par1.Length; // obtiene la cantidad de espacios para llegar a 40
                for (int i = 0; i < max; i++)
                {
                    ticket += " "; // agrega espacios para alinear a la derecha
                }
                ticket += parte1 + "\n"; //Agrega el texto
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoCentro(string par1)
            {
                ticket = "";
                max = par1.Length;
                if (max > 40) // **********
                {
                    cort = max - 40;
                    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                max = (int)(40 - parte1.Length) / 2; // saca la cantidad de espacios libres y divide entre dos
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios antes del texto a centrar
                } // **********
                ticket += parte1 + "\n";
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoExtremos(string par1, string par2)
            {
                max = par1.Length;
                if (max > 18) // **********
                {
                    cort = max - 18;
                    parte1 = par1.Remove(18, cort); // si par1 es mayor que 18 lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                ticket = parte1; // agrega el primer parametro
                max = par2.Length;
                if (max > 18) // **********
                {
                    cort = max - 18;
                    parte2 = par2.Remove(18, cort); // si par2 es mayor que 18 lo corta
                }
                else
                {
                    parte2 = par2;
                }
                max = 40 - (parte1.Length + parte2.Length);
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios para poner par2 al final
                } // **********
                ticket += parte2 + "\n"; // agrega el segundo parametro al final
                SendStringToPrinter(ticket); // imprime texto
            }

            public void AgregaTotales(string par1, double total)
            {
                max = par1.Length;
                if (max > 25) // **********
                {
                    cort = max - 25;
                    parte1 = par1.Remove(25, cort); // si es mayor que 25 lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                ticket = parte1;
                parte2 = total.ToString("$#,##0.##");
                max = 40 - (parte1.Length + parte2.Length);
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios para poner el valor de moneda al final
                } // **********
                ticket += parte2 + "\n";
                SendStringToPrinter(ticket); // imprime texto
            }

            public void AgregaArticulo(string par1, double cant, double precio, double total)
            {
                int nombreprod = 11;
                //if (cant.ToString("$#,##0.##").Trim().Length <= 6 && precio.ToString("$#,##0.##").Trim().Length <= 10 && total.ToString("$#,##0.##").Trim().Length <= 11) // valida que cant precio y total esten dentro de rango
                if (cant.ToString().Trim().Length <= 8 && precio.ToString("#,##0.##").Trim().Length <= 10)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 16 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    } // **********
                    ticket = parte1; // agrega articulo
                    max = (8 - cant.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant.ToString(); // agrega cantidad
                    max = 10 - (precio.ToString("#,##0.##").Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += precio.ToString("#,##0.##"); // agrega precio
                    max = 11 - (total.ToString("#,##0.##").Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += total.ToString("#,##0.##") + "\n"; // agrega precio
                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    // imprime texto
                    SendStringToPrinter("Error, valor fuera de rango\n");
                }
            }

            public void AgregaArticulo(string par1, double cant)
            {

                int nombreprod = 36;
                if (cant.ToString().Trim().Length <= 5)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 35 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    }
                    ticket = parte1; // agrega articulo
                    max = (4 - cant.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant + "\n"; // agrega cantidad

                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    SendStringToPrinter("Error, valor fuera de rango\n");
                    // imprime texto
                }
            }

            public void AgregaArticulo(string par1, double cant1, double cant2)
            {

                int nombreprod = 30;
                //if (cant.ToString("$#,##0.##").Trim().Length <= 6 && precio.ToString("$#,##0.##").Trim().Length <= 10 && total.ToString("$#,##0.##").Trim().Length <= 11) // valida que cant precio y total esten dentro de rango
                if (cant1.ToString().Trim().Length <= 5 && cant2.ToString().Trim().Length <= 5)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 16 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    } // **********
                    ticket = parte1; // agrega articulo
                    max = (4 - cant1.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant1.ToString(); // agrega cantidad
                    max = (6 - cant2.ToString().Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += cant2 + "\n"; // agrega precio
                    //max = 10 - (total.ToString().Length);
                    //for (int i = 0; i < max; i++)                // **********
                    //{
                    //    ticket += " ";                           // Agrega espacios
                    //}                                            // **********
                    //ticket += total.ToString("$#,##0.##") + "\n"; // agrega precio

                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    SendStringToPrinter("Error, valor fuera de rango\n");
                    // imprime texto
                }
            }

            //public void CortaTicket()
            //{
            //    string corte = "\x1B" + "m"; // caracteres de corte
            //    string avance = "\x1B" + "d" + "\x09"; // avanza 9 renglones
            //    SendStringToPrinter(avance); // avanza
            //    SendStringToPrinter(corte); // corta
            //}

            public void CortaTicket()
            {
                string corte = "\x1B" + "m"; // caracteres de corte
                string avance = "\x1B" + "d" + "\x06"; // avanza n renglones
                SendStringToPrinter(avance); // avanza
                SendStringToPrinter(corte); // corta
            }

            public void CortaTicketArea()
            {
                string corte = "\x1B" + "m"; // caracteres de corte
                string avance = "\x1B" + "d" + "\x02"; // avanza n renglones
                SendStringToPrinter(avance); // avanza
                SendStringToPrinter(corte); // corta
            }

            public void AbreCajon()
            {
                string cajon0 = "\x1B" + "p" + "\x00" + "\x0F" + "\x96"; // caracteres de apertura cajon 0
                //string cajon1 = "\x1B" + "p" + "\x01" + "\x0F" + "\x96"; // caracteres de apertura cajon 1
                SendStringToPrinter(cajon0); // abre cajon0
                //RawPrinterHelper.SendStringToPrinter(impresora, cajon1); // abre cajon1
            }

            public void SendStringToPrinter(string cadena)
            {
                if (EnLote)
                    cadenaImpresion.Append(cadena);
                else
                    Task.Factory.StartNew(() => RawPrinterHelper.SendStringToPrinter(TipoImpresora, cadena, NombreDocumento))
                        .ContinueWith(t =>
                        {
                            var msg = t.Exception.InnerException.Message + Environment.NewLine + t.Exception.InnerException.StackTrace;
                            throw new Exception(msg);
                        }, TaskContinuationOptions.OnlyOnFaulted);
            }

            public void ImprimirLote()
            {
                Task.Factory.StartNew(() => RawPrinterHelper.SendStringToPrinter(TipoImpresora, cadenaImpresion.ToString(), NombreDocumento))
                    .ContinueWith(t =>
                    {
                        var msg = t.Exception.InnerException.Message + Environment.NewLine + t.Exception.InnerException.StackTrace;
                        throw new Exception(msg);

                    }, TaskContinuationOptions.OnlyOnFaulted);
            }
        }

        #endregion

        #region Clase para enviar a impresora texto plano

        public class RawPrinterHelper
        {
            // Structure and API declarions:
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
            public class DOCINFOA
            {
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDocName;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pOutputFile;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDataType;
            }

            [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter,
                                                  IntPtr pd);

            [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool ClosePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level,
                                                      [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

            [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndDocPrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

            // SendBytesToPrinter()
            // When the function is given a printer name and an unmanaged array
            // of bytes, the function sends those bytes to the print queue.
            // Returns true on success, false on failure.
            public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount, string docName = "Caja RAW Documento")
            {
                Int32 dwWritten;
                var hPrinter = new IntPtr(0);
                var di = new DOCINFOA();
                var bSuccess = false; // Assume failure unless you specifically succeed.

                di.pDocName = docName;
                di.pDataType = "RAW";

                // Open the printer.
                if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
                {
                    // Start a document.
                    if (StartDocPrinter(hPrinter, 1, di))
                    {
                        // Start a page.
                        if (StartPagePrinter(hPrinter))
                        {
                            // Write your bytes.
                            bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                            EndPagePrinter(hPrinter);
                        }
                        EndDocPrinter(hPrinter);
                    }
                    ClosePrinter(hPrinter);
                }
                // If you did not succeed, GetLastError may give more information
                // about why not.
                if (bSuccess == false)
                {
                    //var dwError = Marshal.GetLastWin32Error();
                    //Marshal.ThrowExceptionForHR(dwError);
                    throw new Exception("Ha ocurrido un error en el proceso de Impresión del Documento: \"" + docName + "\". \n\nDetalles: \n\n" + Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error()).Message);
                }
                return bSuccess;
            }

            public static bool SendStringToPrinter(string szPrinterName, string szString, string docName = "Caja RAW Documento")
            {
                IntPtr pBytes;
                Int32 dwCount;
                // How many characters are in the string?
                dwCount = szString.Length;
                // Assume that the printer is expecting ANSI text, and then convert
                // the string to ANSI text.
                pBytes = Marshal.StringToCoTaskMemAnsi(szString);
                // Send the converted ANSI string to the printer.
                var result = SendBytesToPrinter(szPrinterName, pBytes, dwCount, docName);
                Marshal.FreeCoTaskMem(pBytes);
                return result;
            }


            public static bool SendToPrinter(string szPrinterName, string szString, string docName = "Caja RAW Documento")
            {
                IntPtr pBytes;
                Int32 dwCount;
                // How many characters are in the string?
                dwCount = szString.Length;
                // Assume that the printer is expecting ANSI text, and then convert
                // the string to ANSI text.
                pBytes = Marshal.StringToCoTaskMemAnsi(szString);
                // Send the converted ANSI string to the printer.
                var result = SendBytesToPrinter(szPrinterName, pBytes, dwCount, docName);
                Marshal.FreeCoTaskMem(pBytes);
                return result;
            }
        }

        #endregion

        #endregion

        #region Tickets usando impresión desde el Servidor. Clase System.Drawing.Printing.PrintDocument

        public class Ticket
        {
            ArrayList headerLines = new ArrayList();
            ArrayList subHeaderLines = new ArrayList();
            ArrayList items = new ArrayList();
            ArrayList totales = new ArrayList();
            ArrayList footerLines = new ArrayList();
            private Image headerImage = null;

            int count = 0;

            int maxChar = 40;
            int maxCharDescription = 25;

            int imageHeight = 0;

            float leftMargin = 0;
            float topMargin = 3;

            string fontName = "Lucida Console";
            int fontSize = 9;

            Font printFont = null;
            SolidBrush myBrush = new SolidBrush(Color.Black);

            Graphics gfx = null;

            string line;

            string nombreDocumento = "Caja Documento";

            private string _itemHeader = "CANT?DESCRIPCION?IMPORTE";

            public Ticket()
            {

            }

            public Image HeaderImage
            {
                get { return headerImage; }
                set { if (headerImage != value) headerImage = value; }
            }

            public string ItemHeader
            {
                get { return _itemHeader; }
                set { _itemHeader = value; }
            }

            public int MaxChar
            {
                get { return maxChar; }
                set { if (value != maxChar) maxChar = value; }
            }

            public int MaxCharDescription
            {
                get { return maxCharDescription; }
                set { if (value != maxCharDescription) maxCharDescription = value; }
            }

            public int FontSize
            {
                get { return fontSize; }
                set { if (value != fontSize) fontSize = value; }
            }

            public string FontName
            {
                get { return fontName; }
                set { if (value != fontName) fontName = value; }
            }

            public string NombreDocumento
            {
                get { return nombreDocumento; }
                set { nombreDocumento = value; }
            }

            public string Impresora { get; set; }

            public void AddHeaderLine(string line)
            {
                headerLines.Add(line);
            }

            public void AddSubHeaderLine(string line)
            {
                subHeaderLines.Add(line);
            }

            public void AddItem(string cantidad, string item, string price)
            {
                var newItem = new OrderItem('?');
                items.Add(newItem.GenerateItem(cantidad, item, price));
            }

            public void AddTotal(string name, string price)
            {
                var newTotal = new OrderTotal('?');
                totales.Add(newTotal.GenerateTotal(name, price));
            }

            public void AddFooterLine(string line)
            {
                footerLines.Add(line);
            }

            private string AlignRightText(int lenght)
            {
                var espacios = "";
                var spaces = maxChar - lenght;
                for (var x = 0; x < spaces; x++)
                    espacios += " ";
                return espacios;
            }

            private string DottedLine()
            {
                var dotted = "";
                for (var x = 0; x < maxChar; x++)
                    dotted += "-";
                return dotted;
            }

            public bool PrinterExists(string impresora)
            {
                return PrinterSettings.InstalledPrinters.Cast<string>().Any(strPrinter => impresora == strPrinter);
            }

            public void PrintTicketEnHilo()
            {
                Task.Factory.StartNew(PrintTicket)
                    .ContinueWith(t => throw new Exception(t.Exception?.InnerException?.Message ?? t.Exception?.Message), TaskContinuationOptions.OnlyOnFaulted);
            }

            public void PrintTicket()
            {
                printFont = new Font(fontName, fontSize, FontStyle.Regular);
                var pr = new PrintDocument { DocumentName = NombreDocumento, PrinterSettings = { PrinterName = Impresora } };
                pr.PrintPage += pr_PrintPage;
                pr.Print();
            }

            public void PrintTicket(string impresora, string nombreDocumento = "Caja Documento")
            {
                printFont = new Font(fontName, fontSize, FontStyle.Regular);
                var pr = new PrintDocument { DocumentName = nombreDocumento, PrinterSettings = { PrinterName = impresora } };
                pr.PrintPage += pr_PrintPage;
                pr.Print();


            }

            private void pr_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
            {
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                gfx = e.Graphics;

                DrawImage();
                DrawHeader();
                DrawSubHeader();
                DrawItemHeader();
                DrawItems();
                DrawTotales();
                DrawFooter();

                if (headerImage != null)
                {
                    HeaderImage.Dispose();
                    headerImage.Dispose();
                }
            }

            private float YPosition()
            {
                return topMargin + (count * printFont.GetHeight(gfx) + imageHeight);
            }

            private void DrawImage()
            {
                if (headerImage != null)
                {
                    try
                    {
                        gfx.DrawImage(headerImage, new Point((int)leftMargin, (int)YPosition()));
                        double height = ((double)headerImage.Height / 58) * 15;
                        imageHeight = (int)Math.Round(height) + 3;
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            private void DrawHeader()
            {
                foreach (string header in headerLines)
                {
                    if (header.Length > maxChar)
                    {
                        int currentChar = 0;
                        int headerLenght = header.Length;

                        while (headerLenght > maxChar)
                        {
                            line = header.Substring(currentChar, maxChar);
                            gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            headerLenght -= maxChar;
                        }
                        line = header;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = header;
                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                //DrawEspacio();
            }

            private void DrawSubHeader()
            {
                foreach (string subHeader in subHeaderLines)
                {
                    if (subHeader.Length > maxChar)
                    {
                        int currentChar = 0;
                        int subHeaderLenght = subHeader.Length;

                        while (subHeaderLenght > maxChar)
                        {
                            line = subHeader;
                            gfx.DrawString(line.Substring(currentChar, maxChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            subHeaderLenght -= maxChar;
                        }
                        line = subHeader;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = subHeader;

                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;

                        line = DottedLine();

                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                //DrawEspacio();
            }

            private void DrawItemHeader()
            {
                var itemHeaders = ItemHeader.Split('?');
                var line = itemHeaders[0].PadRight(6) + itemHeaders[1].PadRight(maxCharDescription) + itemHeaders[2].PadLeft(9);
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
                //DrawEspacio();
            }

            private void DrawItems()
            {
                var ordIt = new OrderItem('?');

                //gfx.DrawString("CANT  DESCRIPCION           IMPORTE", printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                //count++;
                //DrawEspacio();

                foreach (string item in items)
                {
                    line = ordIt.GetItemCantidad(item);

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                    line = ordIt.GetItemPrice(item);
                    line = AlignRightText(line.Length) + line;

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                    string name = ordIt.GetItemName(item);

                    leftMargin = 0;
                    if (name.Length > maxCharDescription)
                    {
                        int currentChar = 0;
                        int itemLenght = name.Length;

                        while (itemLenght > maxCharDescription)
                        {
                            line = ordIt.GetItemName(item);
                            gfx.DrawString("      " + line.Substring(currentChar, maxCharDescription), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxCharDescription;
                            itemLenght -= maxCharDescription;
                        }

                        line = ordIt.GetItemName(item);
                        gfx.DrawString("      " + line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        gfx.DrawString("      " + ordIt.GetItemName(item), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }

                leftMargin = 0;
                //DrawEspacio();
                line = DottedLine();

                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
                //DrawEspacio();
            }

            private void DrawTotales()
            {
                var ordTot = new OrderTotal('?');

                foreach (string total in totales)
                {
                    line = ordTot.GetTotalCantidad(total);
                    line = AlignRightText(line.Length) + line;

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    leftMargin = 0;

                    line = "      " + ordTot.GetTotalName(total);
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
                leftMargin = 0;
                if (totales.Count > 0) DrawEspacio();
                //DrawEspacio();
            }

            private void DrawFooter()
            {
                foreach (string footer in footerLines)
                {
                    if (footer.Length > maxChar)
                    {
                        int currentChar = 0;
                        int footerLenght = footer.Length;

                        while (footerLenght > maxChar)
                        {
                            line = footer;
                            gfx.DrawString(line.Substring(currentChar, maxChar).Trim(), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            footerLenght -= maxChar;
                        }
                        line = footer;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = footer;
                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                leftMargin = 0;
                if (footerLines.Count > 0) DrawEspacio();
            }

            private void DrawEspacio()
            {
                line = "";

                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
            }
        }

        public class OrderItem
        {
            char[] delimitador = new char[] { '?' };

            public OrderItem(char delimit)
            {
                delimitador = new char[] { delimit };
            }

            public string GetItemCantidad(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[0];
            }

            public string GetItemName(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[1];
            }

            public string GetItemPrice(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[2];
            }

            public string GenerateItem(string cantidad, string itemName, string price)
            {
                return cantidad + delimitador[0] + itemName + delimitador[0] + price;
            }
        }

        public class OrderTotal
        {
            char[] delimitador = new char[] { '?' };

            public OrderTotal(char delimit)
            {
                delimitador = new char[] { delimit };
            }

            public string GetTotalName(string totalItem)
            {
                string[] delimitado = totalItem.Split(delimitador);
                return delimitado[0];
            }

            public string GetTotalCantidad(string totalItem)
            {
                string[] delimitado = totalItem.Split(delimitador);
                return delimitado[1];
            }

            public string GenerateTotal(string totalName, string price)
            {
                return totalName + delimitador[0] + price;
            }
        }

        #endregion

        #region Otras opciones de Impresion

        public static void ImprimirVale(ApplicationDbContext dc, Movimiento vale, decimal propina,
            bool reImprimir = false, bool cobrando = false, decimal pagado = 0m, decimal vuelto = 0m,
            decimal tasaConversion = 0, string monedaConversion = "")
        {

            var configuracion = dc.Configuracion.FirstOrDefault();
            var cajero = dc.Usuario.FirstOrDefault(s => s.UsuarioId == vale.ModificadoPorUsuarioId);

            if (configuracion == null || cajero == null) return;

            if (configuracion.UsarImpresoraEnServer)
                ImprimirValeServer(configuracion, vale.Caja.ImpresoraVale, cajero.NombreUsuario, vale, propina, reImprimir, cobrando, pagado, vuelto, tasaConversion, monedaConversion);
            else
                ImprimirValeRAW(configuracion, vale.Caja.ImpresoraVale, cajero.NombreUsuario, vale, propina, reImprimir, cobrando, pagado, vuelto, tasaConversion, monedaConversion);

        }

        public static void ImprimirResumenVales(int turnoId, string fromVale, string toVale, string impresora, int[] tiposMovimientos, int userId)
        {
            using (var dc = new ApplicationDbContext())
            {
                var configuracion = dc.Configuracion.FirstOrDefault();

                if (configuracion == null) throw new Exception("No está definida la configuración");

                var user = dc.Usuario.FirstOrDefault(s => s.UsuarioId == userId);
                if (user == null) throw new Exception("Usuario no encontrado");


                var vales = dc.Movimiento.Where(s => s.TurnoId == turnoId && s.CajaId != null && s.EstadoRegistro != (byte)EstadoRegistro.Pendiente
                                                     && tiposMovimientos.Contains(s.TipoMovimientoId)).ToList()
                                         .Where(s => string.CompareOrdinal(s.NoVale, fromVale) >= 0 && string.CompareOrdinal(s.NoVale, toVale) <= 0)
                    .Where(s => s.MovimientoDetalle.GroupBy(q => q.ProductoId)
                                                   .Select(r => new { CantidadProducto = r.Sum(p => p.CantidadProducto) })
                                                   .Any(p => p.CantidadProducto > 0));

                foreach (var vale in vales)
                {
                    if (configuracion.UsarImpresoraEnServer)
                        ImprimirValeServer(configuracion, impresora, user.NombreUsuario, vale, vale.Propina, false, false, 0m, 0m, 0, "");
                    else
                        ImprimirValeRAW(configuracion, impresora, user.NombreUsuario, vale, vale.Propina, false, false, 0m, 0m, 0, "", false, false, false);
                }
            }
        }

        private static void ImprimirValeRAW(Configuracion configuracion, string tipoImpresora, string nombreCajero, Movimiento vale, decimal propina = 0m,
                                            bool reImprimir = false, bool cobrando = false, decimal pagado = 0m, decimal vuelto = 0m, decimal tasaConversion = 0,
                                            string monedaConversion = "", bool cortePapel = true, bool imprimirHora = true, bool imprimirNegativos = true)
        {
            var ticket = new CreaTicket
            {
                TipoImpresora = tipoImpresora,
                EnLote = true,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
                                                   vale.Caja.Descripcion,
                                                   vale.NoVale,
                                                   nombreCajero,
                                                   vale.Documento.Trim())
            };

            //if (!reImprimir) ticket.AbreCajon();  //abre el cajon
            var prodParaImprimir = vale.MovimientoDetalle
                .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
                .GroupBy(o => new { o.Producto, o.Precio })
                .Select(s => new
                {
                    s.Key.Producto,
                    s.Key.Precio,
                    CantidadProducto = s.Sum(p => p.CantidadProducto)
                })
                .Where(s => s.CantidadProducto != 0)
                .Where(s => imprimirNegativos || s.CantidadProducto > 0)
                .ToArray();

            if (!string.IsNullOrEmpty(configuracion.NombreCentro))
                ticket.TextoCentro(configuracion.NombreCentro);
            if (!string.IsNullOrEmpty(configuracion.Lema))
                ticket.TextoCentro(configuracion.Lema);
            ticket.TextoExtremos(vale.Documento.Trim(), "Cajero: " + nombreCajero);

            if (vale.TipoMovimiento.AlCosto)
                ticket.TextoCentro("<< " + vale.TipoMovimiento.Abreviatura + " >>");

            if (reImprimir)
                ticket.TextoCentro("<<< REIMPRESO >>>");

            ticket.LineasGuion(); // imprime una linea de guiones
            ticket.EncabezadoVenta(); // imprime encabezados
            double total = 0;
            foreach (var prod in prodParaImprimir)
            {
                ticket.AgregaArticulo(/*prod.Producto.Codigo + ' ' + */prod.Producto.Abreviatura, Convert.ToDouble(prod.CantidadProducto), Convert.ToDouble(prod.Precio), Convert.ToDouble(prod.CantidadProducto * prod.Precio)); //imprime una linea de descripcion
                total += Convert.ToDouble(prod.CantidadProducto * prod.Precio);
            }

            if (propina > 0)
            {
                //Ticket1.AgregaArticulo("--- Propina ---", 1, propina, propina); //imprime propina
                ticket.TextoExtremos(configuracion.NombreRecargo + " (" + vale.Caja.PorcientoPropina.ToString("##0.##") + "%) ---", propina.ToString("#,##0.##"));
                total += Convert.ToDouble(propina);
            }

            ticket.LineasTotales(); // imprime linea 
            ticket.AgregaTotales("A Pagar", total); // imprime linea con total

            if (vale.Caja.ImporteCobrarMultimonedaEnVale && tasaConversion != 0)
            {
                var totalConvertido = ((decimal)(total - Convert.ToDouble(vale.Descuento)) / tasaConversion).Redondear(configuracion.RedondearOtraMoneda);
                ticket.AgregaTotales("  En " + monedaConversion, Convert.ToDouble(totalConvertido)); // imprime linea con total
            }

            if (vale.Descuento != 0)
            {
                ticket.AgregaTotales("Descuento", Convert.ToDouble(vale.Descuento));
                ticket.AgregaTotales("Total", total - Convert.ToDouble(vale.Descuento)); // imprime linea con total
            }

            if (cobrando)
            {
                ticket.AgregaTotales("Pagado", Convert.ToDouble(pagado)); // imprime linea con total
                ticket.AgregaTotales("Vuelto", Convert.ToDouble(vuelto)); // imprime linea con total
            }
            ticket.LineasGuion(); // imprime una linea de guiones
            if (!string.IsNullOrEmpty(configuracion.PieVale))
                ticket.TextoCentro(configuracion.PieVale);
            //Ticket1.TextoCentro(" ");

            var fecha = imprimirHora ? vale.FechaModificado.ToString("d/MM/yyyy h:mm t") : vale.FechaModificado.ToString("d/MM/yyyy");

            ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, fecha);

            if (cortePapel)
                ticket.CortaTicket(); // corta el ticket
            else
                ticket.LineasCorte();

            ticket.ImprimirLote();
        }

        private static void ImprimirValeServer(Configuracion configuracion, string tipoImpresora, string nombreCajero, Movimiento vale, decimal propina, bool reImprimir, bool cobrando, decimal pagado, decimal vuelto, decimal tasaConversion, string monedaConversion)
        {
            var ticket = new Ticket
            {
                Impresora = tipoImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
                                                   vale.Caja.Descripcion,
                                                   vale.NoVale,
                                                   nombreCajero,
                                                   vale.Documento.Trim()),
                MaxChar = configuracion.CaracteresPorRenglon,
                MaxCharDescription = configuracion.CaracteresPorRenglon - 15

            };

            //if (!reImprimir) ticket.AbreCajon();  //abre el cajon
            var prodParaImprimir = vale.MovimientoDetalle
               .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
               .GroupBy(o => new { o.Producto, o.Precio })
               .Select(s => new
               {
                   s.Key.Producto,
                   s.Key.Precio,
                   CantidadProducto = s.Sum(p => p.CantidadProducto)
               })
               .Where(s => s.CantidadProducto != 0)
               .ToArray();

            if (configuracion.LogoTicket != null)
                ticket.HeaderImage = ImagenHelper.GetImageFromBytes(configuracion.LogoTicket); //esta propiedad no es obligatoria

            if (!string.IsNullOrEmpty(configuracion.NombreCentro))
                ticket.AddHeaderLine(configuracion.NombreCentro.PadLeft((configuracion.CaracteresPorRenglon + configuracion.NombreCentro.Length) / 2)); //centrado

            if (!string.IsNullOrEmpty(configuracion.Lema))
                ticket.AddHeaderLine(configuracion.Lema.PadLeft((configuracion.CaracteresPorRenglon + configuracion.Lema.Length) / 2)); //centrado

            if (vale.TipoMovimiento.AlCosto)
            {
                var line = "<< " + vale.TipoMovimiento.Abreviatura + " >>";
                ticket.AddHeaderLine(line.PadLeft((configuracion.CaracteresPorRenglon + line.Length) / 2)); //centrado
            }

            if (reImprimir)
                ticket.AddHeaderLine("<<< REIMPRESO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            var valeCajero = vale.Documento.Trim();
            valeCajero = valeCajero + ("Cajero: " + nombreCajero).PadLeft(configuracion.CaracteresPorRenglon - valeCajero.Length);
            ticket.AddSubHeaderLine(valeCajero); //extremos

            decimal total = 0;
            foreach (var prod in prodParaImprimir)
            {
                ticket.AddItem(prod.CantidadProducto.ToString("0"), prod.Producto.Abreviatura, (prod.CantidadProducto * prod.Precio).ToString("#,##0.##")); //imprime una linea de descripcion
                total += prod.CantidadProducto * prod.Precio;
            }

            if (propina > 0)
            {
                ticket.AddItem("", configuracion.NombreRecargo + " (" + vale.Caja.PorcientoPropina.ToString("##0.##") + "%)", propina.ToString("#,##0.##"));
                total += propina;
            }

            ticket.AddTotal("A Pagar", total.ToString("#,##0.##")); // imprime linea con total

            if (vale.Caja.ImporteCobrarMultimonedaEnVale && tasaConversion != 0)
            {
                var totalConvertido = ((total - vale.Descuento) / tasaConversion).Redondear(configuracion.RedondearOtraMoneda);
                ticket.AddTotal("  En " + monedaConversion, totalConvertido.ToString("#,##0.##")); // imprime linea con total
            }

            if (vale.Descuento != 0)
            {
                ticket.AddTotal("Descuento", vale.Descuento.ToString("#,##0.##"));
                ticket.AddTotal("Total", (total - vale.Descuento).ToString("#,##0.##")); // imprime linea con total
            }

            if (cobrando)
            {
                ticket.AddTotal("Pagado", pagado.ToString("#,##0.##")); // imprime linea con total
                ticket.AddTotal("Vuelto", vuelto.ToString("#,##0.##")); // imprime linea con total
            }

            if (!string.IsNullOrEmpty(configuracion.PieVale))
                ticket.AddFooterLine(configuracion.PieVale.PadLeft((configuracion.CaracteresPorRenglon + configuracion.PieVale.Length) / 2)); //centrado

            //ticket.AddFooterLine("".PadRight(configuracion.CaracteresPorRenglon, '-')); //agrego una linea

            var valeFecha = configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty;
            valeFecha = valeFecha + vale.FechaModificado.ToString("d/MM/yyyy h:mm t").PadLeft(configuracion.CaracteresPorRenglon - valeFecha.Length);
            ticket.AddFooterLine(valeFecha);

            ticket.PrintTicketEnHilo();
        }


        struct ProductoAImprimir
        {
            public Producto Producto { get; set; }
            public decimal Cantidad { get; set; }
            public decimal CantidadEmpaque { get; set; }
        }

        public static void ImprimirPorArea(ApplicationDbContext dc, Movimiento vale, bool cancelando = false)
        {
            //var ticket = new PrintHelper.CreaTicket{EnLote = true};

            var configuracion = dc.Configuracion.FirstOrDefault();

            if (configuracion == null) return;

            var prodParaImprimir = vale.MovimientoDetalle
                .Where(m => (cancelando && (m.EstadoRegistro == (byte)EstadoRegistro.Activo || m.EstadoRegistro == (byte)EstadoRegistro.Modificado))
                             || (!cancelando && m.EstadoRegistro == (byte)EstadoRegistro.Pendiente))
                .OrderBy(o => o.FechaModificado)
                .GroupBy(g => new
                {
                    Area = g.AreaSolicitud,
                    g.Producto

                })
                .Select(s => new
                {
                    s.Key.Area,
                    s.Key.Producto,
                    canProd = s.Sum(c => c.CantidadProducto),
                    canLlevar = s.Sum(c => c.CantidadEmpaque)
                }).ToArray();

            if (!prodParaImprimir.Any()) return;

            foreach (var area in prodParaImprimir.Select(s => s.Area).Distinct())
            {
                var productos = prodParaImprimir.Where(s => s.Area.AreaId == area.AreaId)
                                                .Select(s => new ProductoAImprimir { Producto = s.Producto, Cantidad = s.canProd, CantidadEmpaque = s.canLlevar });

                if (configuracion.UsarImpresoraEnServer)
                    ImprimirPorAreaServer(configuracion, area, vale, productos, cancelando);
                else
                    ImprimirPorAreaRAW(configuracion, area, vale, productos, cancelando);
            }

            foreach (var prod in vale.MovimientoDetalle.Where(m => m.Area.ImprimeVale && m.EstadoRegistro == (byte)EstadoRegistro.Pendiente))
            {
                prod.EstadoRegistro = (byte)EstadoRegistro.Activo;
            }

            dc.SaveChanges();
        }

        public static void ImprimirProductoEnArea(ApplicationDbContext dc, MovimientoDetalle movimientoDetalle)
        {
            var configuracion = dc.Configuracion.FirstOrDefault();

            if (configuracion == null) return;

            var productos = new List<ProductoAImprimir>
            {
                new ProductoAImprimir
                {
                    Cantidad = movimientoDetalle.CantidadProducto,
                    CantidadEmpaque = movimientoDetalle.CantidadEmpaque,
                    Producto = movimientoDetalle.Producto
                }
            };

            if (configuracion.UsarImpresoraEnServer)
                ImprimirPorAreaServer(configuracion, movimientoDetalle.AreaSolicitud, movimientoDetalle.Movimiento, productos, false, movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado);
            else
                ImprimirPorAreaRAW(configuracion, movimientoDetalle.AreaSolicitud, movimientoDetalle.Movimiento, productos, false, movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado);

            //var ticket = new PrintHelper.CreaTicket
            //{
            //    TipoImpresora = movimientoDetalle.AreaSolicitud.NombreImpresora,
            //    EnLote = true,
            //    NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
            //                                          movimientoDetalle.Movimiento.Caja.Descripcion,
            //                                          valeActual.NoVale,
            //                                          movimientoDetalle.AreaSolicitud.NombreArea,
            //                                          valeActual.Documento)
            //};

            //ticket.TextoDerecha("Caja # " + Globales.NoCaja.NoCaja + " (" + Globales.NoCaja.Descripcion + " )");
            //ticket.TextoCentro(movimientoDetalle.AreaSolicitud.NombreArea.ToUpper());
            //ticket.TextoExtremos("Entregar a:", valeActual.Documento.ToUpper());
            //if (movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado) //Se está reimprimiendo
            //    ticket.TextoCentro("<<< REIMPRESO >>>");
            //ticket.LineasGuion();
            //if (movimientoDetalle.Movimiento.Caja.PermiteLlevar)
            ////Si permite llevar imprimo una columna con la cantidad a llevar
            //{
            //    ticket.EncabezadoAreaLlevar(); // imprime encabezados
            //    ticket.AgregaArticulo(movimientoDetalle.Producto.Codigo + ' ' + movimientoDetalle.Producto.Abreviatura,
            //                            Convert.ToDouble(movimientoDetalle.CantidadProducto),
            //                            Convert.ToDouble(movimientoDetalle.CantidadEmpaque)); //imprime una linea de descripcion
            //}
            //else
            //{
            //    ticket.EncabezadoArea(); // imprime encabezados
            //    ticket.AgregaArticulo(movimientoDetalle.Producto.Codigo + ' ' + movimientoDetalle.Producto.Abreviatura,
            //                            Convert.ToDouble(movimientoDetalle.CantidadProducto)); //imprime una linea de descripcion
            //}
            //if (!String.IsNullOrEmpty(valeActual.Notas))
            //{
            //    ticket.TextoIzquierda(" ");
            //    ticket.TextoIzquierda("Nota: " + valeActual.Notas.Trim());
            //}
            //ticket.LineasGuion();
            //ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + valeActual.NoVale : string.Empty, valeActual.FechaModificado.ToString("d/MM/yyyy h:mm t"));
            //ticket.CortaTicket(); // corta el ticket

            //ticket.ImprimirLote();
        }

        private static void ImprimirPorAreaRAW(Configuracion configuracion, Area area, Movimiento vale, IEnumerable<ProductoAImprimir> productos, bool cancelando = false, bool reimprimiendo = false)
        {
            var ticket = new CreaTicket
            {
                EnLote = true,
                TipoImpresora = area.NombreImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
                                                  vale.Caja.Descripcion,
                                                  vale.NoVale,
                                                  area.NombreArea,
                                                  vale.Documento)
            };
            ticket.TextoDerecha("Caja # " + vale.Caja.NoCaja + " (" + vale.Caja.Descripcion + ")");
            ticket.TextoCentro(area.NombreArea.ToUpper());
            ticket.TextoExtremos("Entregar a:", vale.Documento.ToUpper());
            if (cancelando)
                ticket.TextoCentro("<<< CANCELADO >>>");
            if (cancelando) //Se está reimprimiendo
                ticket.TextoCentro("<<< REIMPRESO >>>");
            ticket.LineasGuion();
            if (vale.Caja.PermiteLlevar)
                ticket.EncabezadoAreaLlevar(); // imprime encabezados
            else
                ticket.EncabezadoArea();

            foreach (var prod in productos)
            {
                if (vale.Caja.PermiteLlevar)
                    ticket.AgregaArticulo(prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura, Convert.ToDouble(prod.Cantidad), Convert.ToDouble(prod.CantidadEmpaque));
                else
                    ticket.AgregaArticulo(prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura, Convert.ToDouble(prod.Cantidad));
            }

            if (!string.IsNullOrEmpty(vale.Notas))
            {
                ticket.TextoIzquierda(" ");
                ticket.TextoIzquierda("Notas: " + vale.Notas.Trim());
            }
            ticket.LineasGuion();
            ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, vale.FechaModificado.ToString("d/MM/yyyy h:mm t"));
            ticket.CortaTicket(); // corta el ticket

            ticket.ImprimirLote();
        }

        private static void ImprimirPorAreaServer(Configuracion configuracion, Area area, Movimiento vale, IEnumerable<ProductoAImprimir> productos, bool cancelando = false, bool reimprimiendo = false)
        {
            var ticket = new Ticket
            {
                Impresora = area.NombreImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
                                                  vale.Caja.Descripcion,
                                                  vale.NoVale,
                                                  area.NombreArea,
                                                  vale.Documento),
                MaxChar = configuracion.CaracteresPorRenglon,
                MaxCharDescription = configuracion.CaracteresPorRenglon - (vale.Caja.PermiteLlevar ? 15 : 6)
            };

            ticket.AddHeaderLine(("Caja # " + vale.Caja.NoCaja + " (" + vale.Caja.Descripcion + ")").PadLeft(configuracion.CaracteresPorRenglon)); //a la derecha
            ticket.AddHeaderLine(area.NombreArea.ToUpper().PadLeft((configuracion.CaracteresPorRenglon + area.NombreArea.Length) / 2)); //centrado

            var line = "Entregar a: ";
            line = line + vale.Documento.ToUpper().PadLeft(configuracion.CaracteresPorRenglon - line.Length);
            ticket.AddSubHeaderLine(line); //en los extremos

            if (cancelando)
                ticket.AddSubHeaderLine("<<< CANCELADO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            if (reimprimiendo)
                ticket.AddSubHeaderLine("<<< REIMPRESO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            ticket.ItemHeader = vale.Caja.PermiteLlevar ? "CANT?PRODUCTO?LLEVAR" : "CANT?PRODUCTO?";

            foreach (var prod in productos)
                ticket.AddItem(prod.Cantidad.ToString("0"), prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura,
                                vale.Caja.PermiteLlevar ? prod.CantidadEmpaque.ToString("0") : "");

            if (!string.IsNullOrEmpty(vale.Notas))
            {
                ticket.AddFooterLine("");
                ticket.AddFooterLine("Notas: " + vale.Notas.Trim());
                ticket.AddFooterLine("");
            }

            //ticket.AddFooterLine("".PadRight(configuracion.CaracteresPorRenglon, '-')); //agrego una linea
            line = configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty;
            line = line + vale.FechaModificado.ToString("d/MM/yyyy h:mm t").PadLeft(configuracion.CaracteresPorRenglon - line.Length);
            ticket.AddFooterLine(line);
            //ticket.CortaTicket(); // corta el ticket

            ticket.PrintTicketEnHilo();
        }

        #endregion

    }
}
