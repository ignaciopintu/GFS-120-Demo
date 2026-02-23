using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net; // Para el servidor web
// Mejor manual para no depender de referencias extrañas en proyectos viejos

namespace GFS120
{
    public partial class frm120 : Form
    {

        string nroMesa = "0";
        byte[] conteo = new byte[100];
        //int parcial_2 = 0;
        //int parcial_5 = 0;
        //int parcial_10 = 0;

        int intentos = 0;

        int snapPiezas20 = 0;
        int snapPiezas50 = 0;
        int snapPiezas100 = 0;
        int snapPiezas200 = 0;
        int snapPiezas500 = 0;
        int snapPiezas1000 = 0;
        int snapPiezas2000 = 0;
        int snapPiezas10000 = 0;
        int snapPiezas20000 = 0;

        double parcial_20 = 0;
        double parcial_50 = 0;
        double parcial_100 = 0;
        double parcial_200 = 0;
        double parcial_500 = 0;
        double parcial_1000 = 0;
        double parcial_2000 = 0;
        double parcial_10000 = 0;
        double parcial_20000 = 0;


        double piezas2 = 0;
        double piezas5 = 0;
        double piezas10 = 0;
        double piezas20 = 0;
        double piezas50 = 0;
        double piezas100 = 0;
        double piezas200 = 0;
        double piezas500 = 0;
        double piezas1000 = 0;
        double piezas2000 = 0;
        double piezas10000 = 0;
        double piezas20000 = 0;
        double totalpiezas = 0;

        double importe2 = 0;
        double importe5 = 0;
        double importe10 = 0;
        double importe20 = 0;
        double importe50 = 0;
        double importe100 = 0;
        double importe200 = 0;
        double importe500 = 0;
        double importe1000 = 0;
        double importe2000 = 0;
        double importe10000 = 0;
        double importe20000 = 0;
        double totalImporte = 0;

        byte[] lastPacket = new byte[100]; // Para debug: último paquete recibido
        int lastPacketLength = 0;

        string serverNameSQL = "";
        string database = "";
        string user = "";
        string password = "";
        string indexMoneda = "";
        public string moneda = "";
        string outputPath;
        string strConexion = "";

        string usbPort = "";

        bool WAITING;
        bool COUNTING;
        bool COUNTING_START_REQUEST;
        //bool ON_RESET;
        int ESTADO_MAQUINA;
        bool ACK;


        bool HOPPER;
        bool STACKER;
        bool REJECT;
        bool DISCHARGING_FAILURE;

        bool JAMING_ERROR;
        bool COUNTING_ERROR;
        bool ABNORMAL_DEVICE;
        bool GFS120_INICIADA;
        bool REJECT_FULL;
        bool STACKER_FULL;

        bool cancelarlConteo;
        bool conteoIniciado;
        bool depositando;
        bool hayGlory;
        int vecesEnPausa = 0;



        public frm120()
        {
            InitializeComponent();

            CheckForIllegalCrossThreadCalls = false;


            // Configuración manual para prueba rápida
            usbPort = "COM6";
            serverNameSQL = "localhost"; // Dummy
            database = "test"; // Dummy


            //inicializar y abrir el puerto
            comport.PortName = "COM6"; // Forzado a COM6 como pediste
            comport.BaudRate = 2400;
            comport.DataBits = 7;
            comport.Parity = Parity.Even;
            comport.StopBits = StopBits.One;
            comport.Handshake = Handshake.None;
            comport.ReadTimeout = 500;
            comport.WriteTimeout = 500;

            try
            {
                comport.Open();
            }
            catch (Exception ex)
            {
                lblErrores.Text = "Puerto " + usbPort + " abierto. Presione INICIAR.";
            }

            timerOption.Tick += TimerPolling_Tick;
            timerOption.Interval = 200; // 200 milisegundos de sondeo
            

            ACK = false;
            //ver si la gfs120 responde


            //lblErrores.Text = "";

            if (webServer == null)
            {
                // Iniciar conexión y web automáticamente
                // Forzamos la ejecución del botón INICIAR
                this.Shown += (s, e) => { 
                    btnIniciar_Click(null, null); 
                    this.Hide(); 
                };
                
                // Configuración para ocultar ventana
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
                this.Opacity = 0; 
            }
        }

        private void depositar()
        {

            cancelarlConteo = false;

            WAITING = false;
            COUNTING = false;
            COUNTING_START_REQUEST = false;
            //ON_RESET = false;
            HOPPER = false;
            STACKER = false;
            REJECT = false;
            DISCHARGING_FAILURE = false;
            JAMING_ERROR = false;
            COUNTING_ERROR = false;
            ABNORMAL_DEVICE = false;
            REJECT_FULL = false;
            STACKER_FULL = false;

            ACK = false;
            while (!ACK)
            {
                SendReset();
                Thread.Sleep(200);
            }

            ACK = false;
            while (!ACK)
            {
                ModeMIX();
                Thread.Sleep(200);
            }

            conteoIniciado = true;

            do
            {
                Thread.Sleep(500);
                if (true)
                {

                    if (depositando)
                    {
                        ObtenerEstadoCuenta();
                    }

                    if (WAITING)  //"P"
                    {
                        lblEstado.Text = "Coloque billetes en la tolva";
                    }

                    if (COUNTING_START_REQUEST && !HOPPER) //"R"
                    {
                        lblEstado.Text = "en pausa...";

                       // vecesEnPausa++;
                        ObtenerConteoParcial();
                        PresentarConteo();
                        Thread.Sleep(100);


                        //if (vecesEnPausa == 30)
                        //{
                        //    ObtenerEstadoCuenta();
                        //    ObtenerConteoParcial();
                        //    PresentarConteo();
                        //    cancelarlConteo = true;
                        //    grabarDeposito();
                        //    lblErrores.Text = "";
                        //    vecesEnPausa = 0;
                        //}

                    }

                    if (HOPPER)
                    {
                        lblEstado.Text = "Contando";
                        lblEstado.Refresh();
                        lblContando.BackColor = Color.LimeGreen;
                        lblContando.ForeColor = Color.White;
                        lblContando.Refresh();
                        vecesEnPausa = 0;
                    }


                    if (COUNTING) //"Q"
                    {
                        lblContando.BackColor = Color.LimeGreen;
                        lblContando.ForeColor = Color.White;
                        if (!cancelarlConteo)
                        {
                            ObtenerConteoParcial();
                            PresentarConteo();
                        }

                    }
                    else
                    {
                        lblContando.BackColor = Color.Gray;
                        lblContando.ForeColor = Color.DarkGray;
                    }
                    lblContando.Refresh();

                    if (REJECT) //"Q"
                    {
                        lblRechazo.Visible = true;
                    }
                    else
                    {
                        lblRechazo.Visible = false;
                    }
                    lblRechazo.Refresh();

                    if (DISCHARGING_FAILURE || ABNORMAL_DEVICE)
                    {
                        lblAtasco.BackColor = Color.Red;
                        lblAtasco.ForeColor = Color.White;
                        lblAtasco.Refresh();
                        lblErrores.Text = "Posibles errores en la Glory";
                    }
                    if (COUNTING_START_REQUEST) //"R"
                    {
                        Thread.Sleep(100);
                        SendStartCount();
                    }

                    Application.DoEvents();

                    if (cancelarlConteo)
                    {
                        lblContando.BackColor = Color.Gray;
                        lblContando.ForeColor = Color.DarkGray;
                        lblContando.Refresh();
                        break;
                    }

                }
                Application.DoEvents();
            } while (true);
            borrar();
            Application.DoEvents();

        }


        private void ObtenerConteoParcial()
        {
            // DEBUG: Mostrar array conteo completo
            string debugConteo = "CONTEO: ";
            for(int i = 0; i < conteo.Length; i++) {
                debugConteo += "[" + i + "]=" + conteo[i].ToString("D3") + " ";
            }
            lblErrores.Text = debugConteo;
            
            // DESHABILITADO: Estas líneas parseaban desde posiciones incorrectas del array conteo[]
            // Ahora parseamos directamente desde datosRecibidos[] con las posiciones correctas (líneas 576-586)
            /*
            snapPiezas20 = (conteo[18] - 48) * 100 + (conteo[19] - 48) * 10 + (conteo[20] - 48);
            snapPiezas50 = (conteo[15] - 48) * 100 + (conteo[16] - 48) * 10 + (conteo[17] - 48);
            snapPiezas100 = (conteo[12] - 48) * 100 + (conteo[13] - 48) * 10 + (conteo[14] - 48);
            snapPiezas200 = (conteo[9] - 48) * 100 + (conteo[10] - 48) * 10 + (conteo[11] - 48);
            snapPiezas500 = (conteo[6] - 48) * 100 + (conteo[7] - 48) * 10 + (conteo[8] - 48);
            snapPiezas1000 = ((conteo[3] - 48) * 100) + ((conteo[4] - 48) * 10) + (conteo[5] - 48);
            snapPiezas2000 = ((conteo[0] - 48) * 100) + ((conteo[1] - 48) * 10) + (conteo[2] - 48);
            snapPiezas10000 = ((conteo[21] - 48) * 100) + ((conteo[22] - 48) * 10) + (conteo[23] - 48);
            snapPiezas20000 = 0; // TODO: Verificar posicion en array conteo cuando maquina lo soporte
            */


            // ver si comenzo un conteo nuevo
            if ((snapPiezas20 == 0) && (snapPiezas50 == 0) && (snapPiezas100 == 0) && (snapPiezas200 == 0) &&
                (snapPiezas500 == 0) && (snapPiezas1000 == 0) && (snapPiezas2000 == 0) && (snapPiezas10000 == 0) && (snapPiezas20000 == 0))
            {
                parcial_20 = piezas20;
                parcial_50 = piezas50;
                parcial_100 = piezas100;
                parcial_200 = piezas200;
                parcial_500 = piezas500;
                parcial_1000 = piezas1000;
                parcial_2000 = piezas2000;
                parcial_10000 = piezas10000;
                parcial_20000 = piezas20000;

            }

            piezas20 = parcial_20 + snapPiezas20;
            piezas50 = parcial_50 + snapPiezas50;
            piezas100 = parcial_100 + snapPiezas100;
            piezas200 = parcial_200 + snapPiezas200;
            piezas500 = parcial_500 + snapPiezas500;
            piezas1000 = parcial_1000 + snapPiezas1000;
            piezas2000 = parcial_2000 + snapPiezas2000;
            piezas10000 = parcial_10000 + snapPiezas10000;
            piezas20000 = parcial_20000 + snapPiezas20000;

        }

        public void PresentarConteo()
        {

            importe2 = piezas2 * 2;
            importe5 = piezas5 * 5;
            importe10 = piezas10 * 10;

            importe20 = piezas20 * 20;
            importe50 = piezas50 * 50;
            importe100 = piezas100 * 100;
            importe200 = piezas200 * 200;
            importe500 = piezas500 * 500;
            importe1000 = piezas1000 * 1000;
            importe2000 = piezas2000 * 2000;
            importe10000 = piezas10000 * 10000;
            importe20000 = piezas20000 * 20000;

            if (importe20 > 0)
            {
                lblPiezas20.Text = piezas20.ToString();
                lblImporte20.Text = (piezas20 * 20).ToString();
            }
            else lblPiezas20.Text = "";

            if (importe50 > 0)
            {
                lblPiezas50.Text = piezas50.ToString();
                lblImporte50.Text = (piezas50 * 50).ToString();
            }
            else lblPiezas50.Text = "";

            if (importe100 > 0)
            {
                lblPiezas100.Text = piezas100.ToString();
                lblImporte100.Text = (piezas100 * 100).ToString();
            }
            else lblPiezas100.Text = "";

            if (importe200 > 0)
            {
                lblPiezas200.Text = piezas200.ToString();
                lblImporte200.Text = (piezas200 * 200).ToString();
            }
            else lblPiezas200.Text = "";

            if (importe500 > 0)
            {
                lblPiezas500.Text = piezas500.ToString();
                lblImporte500.Text = (piezas500 * 500).ToString();
            }
            else lblPiezas500.Text = "";

            if (importe1000 > 0)
            {
                lblPiezas1000.Text = piezas1000.ToString();
                lblImporte1000.Text = (piezas1000 * 1000).ToString();
            }
            else lblPiezas1000.Text = "";

            if (importe2000 > 0)
            {
                lblPiezas2000.Text = piezas2000.ToString();
                lblImporte2000.Text = (piezas2000 * 2000).ToString();
            }
            else lblPiezas2000.Text = "";



            totalpiezas = piezas2 + piezas5 + piezas10 + piezas20 + piezas50 + piezas100 + piezas200 + piezas500 + piezas1000 + piezas2000 + piezas10000 + piezas20000;
            lblTotalPiezas.Text = totalpiezas.ToString();

            totalImporte = importe2 + importe5 + importe10 + importe20 + importe50 + importe100 + importe200 + importe500 + importe1000 + importe2000 + importe10000 + importe20000;
            lblTotalImporte.Text = totalImporte.ToString("N0");

            lblTotalPiezas.Refresh();
            lblTotalImporte.Refresh();
            Application.DoEvents();


        }

        private void EnviarPuertoSerie(byte[] Datos)
        {
            byte[] buffer = new byte[Datos.Length + 3];
            byte lrc = 0;
            int i;

            buffer[0] = 0x02;  // STX (Protocol Start 1)
            buffer[buffer.Length - 2] = 0x03; //  ETX
            //Cargar buffer comando
            for (i = 0; i < Datos.Length; i++)
            {
                buffer[i + 1] = Datos[i];
            }

            //Calcular LRC
            for (i = 1; i < buffer.Length - 1; i++)
            {
                lrc ^= buffer[i];
            }

            buffer[buffer.Length - 1] = lrc;  //ETX

            //EnviarPuertoSerie(buffer);
            try
            {
                if ((comport != null))
                {
                    comport.Write(buffer, 0, buffer.Length);
                }
                Thread.Sleep(400);

            }
            catch (Exception ex)
            {
                lblErrores.Text = ex.Message.ToString();
            }

        }

        private void DatosRecibidosComPort(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            List<byte> datosRecibidos = new List<byte>();
            byte lrc = 0;
            int i;

            try
            {
                Thread.Sleep(300);
                do
                {
                    datosRecibidos.Add((byte)comport.ReadByte());
                } while (comport.BytesToRead > 0);

                if (datosRecibidos.Count == 0)
                    return;

                if (datosRecibidos.Count == 1)
                {
                    if (datosRecibidos[0] == 6)
                    {
                        ACK = true;
                    }
                    else
                    {
                        ACK = false;
                    }
                    return;
                }

                // calcular el LRC -------------------------------------------
                for (i = 1; i < datosRecibidos.Count - 1; i++)
                {
                    lrc ^= datosRecibidos[i];
                }


                if (datosRecibidos[i] == lrc)
                {
                    //'Posiciones  N   N  SR1 SR2 SR3 SR4
                    //'           [1] [2] [3] [4] [5] [6]
                    //'SR1: Informacion de estado maquina
                    //'SR2: Informacion de estado fin de conteo
                    //'SR3: Estado de los sensores
                    //'SR4: Estado de errores

                    //Estado maquina
                    ESTADO_MAQUINA = datosRecibidos[3];// & 0x07;
                    switch (ESTADO_MAQUINA)
                    {
                        case 80:     //"P"
                            WAITING = true;
                            break;
                        case 81:     //"Q"
                            COUNTING = true;
                            break;
                        case 82:     //"R"
                            COUNTING_START_REQUEST = true;
                            break;
                        case 64:     //"@"
                            //GFS120_INICIADA = false;
                            break;
                        case 5:
                            //ON_RESET = true;
                            break;
                    }

                    //Sensores
                    HOPPER = Convert.ToBoolean(datosRecibidos[5] & 0x01);
                    REJECT = Convert.ToBoolean(datosRecibidos[5] & 0x04);
                    STACKER = Convert.ToBoolean(datosRecibidos[5] & 0x02);
                    DISCHARGING_FAILURE = Convert.ToBoolean(datosRecibidos[5] & 0x08); //'no pasaron los billetes
                    REJECT_FULL = Convert.ToBoolean(datosRecibidos[5] & 0x10);
                    STACKER_FULL = Convert.ToBoolean(datosRecibidos[5] & 0x20);

                    //erroresConteo;
                    JAMING_ERROR = Convert.ToBoolean(datosRecibidos[6] & 0x01); //'billetes torcidos
                    COUNTING_ERROR = Convert.ToBoolean(datosRecibidos[6] & 0x02);
                    ABNORMAL_DEVICE = Convert.ToBoolean(datosRecibidos[6] & 0x04); //'billete sospechoso
                    
                    // Guardar paquete para debug
                    lastPacketLength = Math.Min(datosRecibidos.Count, 100);
                    for (i = 0; i < lastPacketLength; i++)
                        lastPacket[i] = datosRecibidos[i];
                    
                    // Parseo directo de denominaciones (denomination:16, paquete 72 bytes)
                    // Las posiciones son fijas según el mapeo realizado
                    // CRITICAL: Validar que tenemos suficientes bytes antes de acceder
                    if (datosRecibidos.Count >= 72)
                    {
                        snapPiezas100 = (datosRecibidos[45] - 48);
                        snapPiezas200 = (datosRecibidos[42] - 48);
                        snapPiezas500 = (datosRecibidos[39] - 48);
                        snapPiezas1000 = (datosRecibidos[36] - 48);
                        snapPiezas2000 = (datosRecibidos[33] - 48);
                        snapPiezas10000 = (datosRecibidos[30] - 48);
                        snapPiezas20000 = (datosRecibidos[27] - 48);
                        
                        // Mantener array conteo para compatibilidad con debug
                        for (i = 0; i < 24 && (i + 7) < datosRecibidos.Count; i++)
                            conteo[i] = datosRecibidos[i + 7];
                    }
                    else
                    {
                        // Paquete incompleto, ignorar y esperar el siguiente
                        lblErrores.Text = $"Paquete incompleto: {datosRecibidos.Count} bytes (esperado: 72)";
                    }
                }

            }
            catch (Exception ex)
            {
                lblErrores.Text = ex.Message.ToString();
            }
        }

        private void BuscarPuertos()
        {
            string[] puertosDisponibles = SerialPort.GetPortNames();

            foreach (string puerto in puertosDisponibles)
            {
                usbPort = puerto;
            }
        }

        private void borrar()
        {
            piezas2 = 0;
            piezas5 = 0;
            piezas10 = 0;
            piezas20 = 0;
            piezas50 = 0;
            piezas100 = 0;
            piezas200 = 0;
            piezas500 = 0;
            piezas1000 = 0;
            piezas2000 = 0;
            piezas10000 = 0;
            piezas20000 = 0;


            importe2 = 0;
            importe5 = 0;
            importe10 = 0;
            importe20 = 0;
            importe50 = 0;
            importe100 = 0;
            importe200 = 0;
            importe500 = 0;
            importe1000 = 0;
            importe2000 = 0;

            totalpiezas = 0;
            totalImporte = 0;

            lblPiezas20.Text = "";
            lblPiezas50.Text = "";
            lblPiezas100.Text = "";
            lblPiezas200.Text = "";
            lblPiezas500.Text = "";
            lblPiezas1000.Text = "";
            lblPiezas2000.Text = "";

            lblImporte20.Text = "";
            lblImporte50.Text = "";
            lblImporte100.Text = "";
            lblImporte200.Text = "";
            lblImporte500.Text = "";
            lblImporte1000.Text = "";
            lblImporte2000.Text = "";

            lblTotalImporte.Text = "0";
            lblTotalPiezas.Text = "0";
            lblErrores.Text = "";
            lblEstado.Text = "Puede depositar";
            depositando = false;
            txtNroMaquina.Text = "";
        }

        private void SendReset()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "010"
            buffer[1] = 0x31;  //
            buffer[2] = 0x30;  //  
            EnviarPuertoSerie(buffer);
        }

        private void SendStartCount()
        {
            // Con length:3, enviar respuesta simple de 3 bytes para confirmar inicio
            // Basado en protocolo GFS120: responder a COUNTING_START_REQUEST
            byte[] buffer = new byte[3];
            
            buffer[0] = 0x30;  // '0'
            buffer[1] = 0x31;  // '1' 
            buffer[2] = 0x34;  // '4' - comando 014 (Start/ACK)
            
            EnviarPuertoSerie(buffer);
        }

        private void SendRemoteCancel()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "010"
            buffer[1] = 0x31;  //
            buffer[2] = 0x33;  //  
            EnviarPuertoSerie(buffer);
        }


        private void ObtenerEstadoCuenta()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "016"
            buffer[1] = 0x31;  // 
            buffer[2] = 0x36;  //  
            EnviarPuertoSerie(buffer);
        }
        private void SetCurrency()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "012"
            buffer[1] = 0x31;  // 
            buffer[2] = 0x32;  //  
            EnviarPuertoSerie(buffer);
        }

        private void ModeMIX()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "012"
            buffer[1] = 0x31;  // 
            buffer[2] = 0x32;  //  
            EnviarPuertoSerie(buffer);
        }
        private void ModeCNT()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "012"
            buffer[1] = 0x31;  // 
            buffer[2] = 0x37;  //  
            EnviarPuertoSerie(buffer);
        }
        private void grabarDeposito()
        {
            try
            {

                // grabar en el txt de visitas                                
                string archivo = Application.StartupPath.ToString() + "\\Recuento.txt";
                System.IO.StreamWriter sw = new System.IO.StreamWriter(archivo, true);
                string texto = DateTime.Now.ToString() + "," + txtNroMaquina.Text + "," + piezas2000.ToString() + "," + piezas1000.ToString()
                + "," + piezas500.ToString() + "," + piezas200.ToString() + "," + piezas100.ToString() + "," + piezas50.ToString() + "," + piezas20.ToString()
                + "," + importe2000.ToString() + "," + importe1000.ToString() + "," + importe500.ToString() + "," + importe200.ToString()
                + "," + importe100.ToString() + "," + importe50.ToString() + "," + importe20.ToString() + "," + totalpiezas.ToString() + "," + totalImporte.ToString();
                sw.WriteLine(texto);
                sw.Close();

                string _cnn = "Data Source= " + serverNameSQL + "; Initial Catalog = " + database + "; User Id = " + user + "; Password = " + password + ";Encrypt=True;TrustServerCertificate=True;Integrated Security=False";
                SqlConnection conexion = new SqlConnection(_cnn);

                ////obtener el ultimo valor de linea insertada
                //string queryInsert = "SELECT max(Numero) as maximo FROM [recuento_billetes_glory]";
                //SqlCommand comando = new SqlCommand(queryInsert, conexion);

                ////conecto a la bd
                //conexion.Open();

                ////ejecuto consulta
                //SqlDataReader _lector = comando.ExecuteReader();
                //int ultimoDepo = 0;
                ////verifico si hay resultado
                //if (_lector.HasRows)
                //{
                //    _lector.Read();
                //    ultimoDepo = (int)_lector["maximo"];
                //    ultimoDepo++;
                //}
                //conexion.Close();

                //insertar el registro de conteo en la BD
                string queryInsert = "INSERT INTO recuento_billetes_glory (Numero, C2000, C1000, C500, C200, C100, C50, C20, Lote, Fecha, TotalImporteC, TotalPiezasC, ErroresConteo) " +
                   "VALUES (@Numero, @C2000, @C1000, @C500, @C200, @C100, @C50, @C20, @Lote, @Fecha, @TotalImporteC, @TotalPiezasC, 0)";

                SqlCommand oComando = new SqlCommand(queryInsert, conexion);
                oComando.Parameters.AddWithValue("@Numero", 1);  //numero secuencial que no es necesario
                oComando.Parameters.AddWithValue("@C2000", piezas2000);
                oComando.Parameters.AddWithValue("@C1000", piezas1000);
                oComando.Parameters.AddWithValue("@C500", piezas500);
                oComando.Parameters.AddWithValue("@C200", piezas200);
                oComando.Parameters.AddWithValue("@C100", piezas100);
                oComando.Parameters.AddWithValue("@C50", piezas50);
                oComando.Parameters.AddWithValue("@C20", piezas20);
                oComando.Parameters.AddWithValue("@Lote", txtNroMaquina.Text);  //nro de cashbox
                oComando.Parameters.AddWithValue("@Fecha", DateTime.Now);
                oComando.Parameters.AddWithValue("@TotalImporteC", Convert.ToDecimal(totalImporte));
                oComando.Parameters.AddWithValue("@TotalPiezasC", Convert.ToInt16(totalpiezas));

                try
                {
                    //conecto a la bd
                    conexion.Open();
                    //ejecuto el comando
                    oComando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conexion.Close();
                }
                lblErrores.Text = "";
            }
            catch (Exception ex)
            {
                lblErrores.Text = ex.Message;
            }
        }

        private void txtNroMaquina_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool cuentaIniciada = false;

            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                //comprobar si se puede iniciar el conteo
                lblErrores.Text = "";
                if (txtNroMaquina.Text == "")
                {
                    lblErrores.Text = "Ingrese un dato válido";
                    return;
                }
                if (!GFS120_INICIADA)
                {
                    lblErrores.Text = "No hay una Glory GFS120 inicializada correctamente";
                    return;
                }
                cancelarlConteo = false;

                timerOption.Stop();
                WAITING = false;
                COUNTING = false;
                COUNTING_START_REQUEST = false;
                //ON_RESET = false;
                HOPPER = false;
                STACKER = false;
                REJECT = false;
                DISCHARGING_FAILURE = false;
                JAMING_ERROR = false;
                COUNTING_ERROR = false;
                ABNORMAL_DEVICE = false;
                REJECT_FULL = false;
                STACKER_FULL = false;

                //ACK = false;
                //while (!ACK)
                //{
                //    SendReset();
                //    Thread.Sleep(200);
                //}

                //ACK = false;
                //while (!ACK)
                //{
                //    ModeMIX();
                //    Thread.Sleep(200);
                //}

                do
                {
                    //Thread.Sleep(100);

                    ObtenerEstadoCuenta();

                    if (WAITING)  //"P"
                    {
                        lblErrores.Text = "Coloque billetes en la tolva";
                    }
                    if (cuentaIniciada && !HOPPER) //"R"
                    {
                        lblEstado.Text = "en pausa...";
                        ObtenerConteoParcial();
                        PresentarConteo();
                        //Thread.Sleep(500);
                        //ObtenerEstadoCuenta();

                    }
                    if (cuentaIniciada && !HOPPER && !STACKER)
                    {
                        //por si sacan los billetes muy rapido vuelvo a perdir el conteo
                        Thread.Sleep(200);
                        ObtenerConteoParcial();
                        PresentarConteo();
                        grabarDeposito();
                        cuentaIniciada = false;
                        break;
                    }
                    if (HOPPER)
                    {
                        lblEstado.Text = "Contando";
                        lblEstado.Refresh();
                    }

                    if (COUNTING) //"Q"
                    {
                        cuentaIniciada = true;
                        ObtenerConteoParcial();
                        PresentarConteo();
                    }

                    if (DISCHARGING_FAILURE || ABNORMAL_DEVICE)
                    {
                        MessageBox.Show("Errores durante el conteo, se debe descartar", "Error");
                        break;
                    }
                    if (COUNTING_START_REQUEST) //"R"
                    {
                        SendStartCount();
                        //Thread.Sleep(300);
                    }

                    Application.DoEvents();

                    if (cancelarlConteo)
                        break;

                } while (true);

                borrar();
            }

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // 1. Asegurar puerto abierto
            try 
            {
                if (!comport.IsOpen) comport.Open();
                lblErrores.Text = "Conectado al puerto COM";
            }
            catch { lblErrores.Text = "Error abriendo puerto"; return; }

            // 2. Enviar Reset
            SendReset();
            Thread.Sleep(200); // Pequeña pausa para que procese

            // 3. Poner en Modo Mix
            ModeMIX();
            Thread.Sleep(200);

            // 4. FORZAR INICIO
            SendStartCount();
            
            // 5. Iniciar el "reloj" que pregunta constantemente
            timerOption.Enabled = true; 
            timerOption.Start();
            
            lblEstado.Text = "Enviando orden de inicio...";
            lblOnLine.Text = "Iniciando...";
            lblContando.BackColor = Color.Lime;
            lblContando.Text = "ACTIVO";

            // 6. Arrancar Servidor Web
            if (webServer == null)
            {
                IniciarServidorWeb();
            }
        }

        // ==========================================
        //         SERVIDOR WEB INTEGRADO
        // ==========================================
        HttpListener webServer;
        
        private void IniciarServidorWeb()
        {
            try
            {
                webServer = new HttpListener();
                webServer.Prefixes.Add("http://*:8080/"); // Escuchar en todas las IPs puerto 8080
                webServer.Start();
                webServer.BeginGetContext(new AsyncCallback(WebRequestCallback), webServer);
                lblErrores.Text = "WEB: http://localhost:8080/";
            }
            catch (Exception ex)
            {
                lblErrores.Text = "Error Web: " + ex.Message;
                // Si falla por permisos, intentar solo localhost
                try {
                    webServer = new HttpListener();
                    webServer.Prefixes.Add("http://localhost:8080/");
                    webServer.Start();
                    webServer.BeginGetContext(new AsyncCallback(WebRequestCallback), webServer);
                    lblErrores.Text = "WEB (Solo Local): http://localhost:8080/";
                } catch { }
            }
        }

        private void WebRequestCallback(IAsyncResult result)
        {
            if (webServer == null || !webServer.IsListening) return;

            HttpListenerContext context = webServer.EndGetContext(result);
            webServer.BeginGetContext(new AsyncCallback(WebRequestCallback), webServer); // Escuchar siguiente

            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            string responseString = "";
            string jsonResponse = "";

            // RUTAS
            if (request.Url.AbsolutePath == "/api/status")
            {
                // Devolver estado en JSON
                response.ContentType = "application/json";
                // Construir JSON manualmente para evitar dependencias
                jsonResponse = "{";
                jsonResponse += "\"estado\": \"" + lblEstado.Text + "\",";
                jsonResponse += "\"total\": \"" + totalImporte.ToString("N0") + "\",";
                jsonResponse += "\"piezas\": \"" + totalpiezas.ToString() + "\",";
                
                // Detalle
                jsonResponse += "\"detalles\": [";
                jsonResponse += "{\"den\": \"10000\", \"cant\": " + piezas10000 + ", \"imp\": " + importe10000 + "},";
                jsonResponse += "{\"den\": \"20000\", \"cant\": " + piezas20000 + ", \"imp\": " + importe20000 + "},";
                jsonResponse += "{\"den\": \"2000\", \"cant\": " + piezas2000 + ", \"imp\": " + importe2000 + "},";
                jsonResponse += "{\"den\": \"1000\", \"cant\": " + piezas1000 + ", \"imp\": " + importe1000 + "},";
                jsonResponse += "{\"den\": \"500\", \"cant\": " + piezas500 + ", \"imp\": " + importe500 + "},";
                jsonResponse += "{\"den\": \"200\", \"cant\": " + piezas200 + ", \"imp\": " + importe200 + "},";
                jsonResponse += "{\"den\": \"100\", \"cant\": " + piezas100 + ", \"imp\": " + importe100 + "},";
                jsonResponse += "{\"den\": \"50\", \"cant\": " + piezas50 + ", \"imp\": " + importe50 + "},";
                jsonResponse += "{\"den\": \"20\", \"cant\": " + piezas20 + ", \"imp\": " + importe20 + "}";
                jsonResponse += "]";
                
                jsonResponse += "}";
                responseString = jsonResponse;
            }
            else if (request.Url.AbsolutePath == "/api/debug-packet")
            {
                // DEBUG: Retornar paquete RAW completo
                response.ContentType = "application/json";
                try {
                    jsonResponse = "{\"packet\": [";
                    for(int i = 0; i < lastPacketLength; i++) {
                        if(i > 0) jsonResponse += ",";
                        string asciiChar = "";
                        if(lastPacket[i] >= 32 && lastPacket[i] <= 126) {
                            asciiChar = ((char)lastPacket[i]).ToString();
                        } else {
                            asciiChar = "?";
                        }
                        jsonResponse += "{\"index\": " + i + ", \"valor\": " + lastPacket[i] + ", \"ascii\": \"" + asciiChar + "\"}";
                    }
                    jsonResponse += "], \"length\": " + lastPacketLength + "}";
                    responseString = jsonResponse;
                } catch(Exception ex) {
                    responseString = "{\"error\": \"" + ex.Message + "\"}";
                }
            }
            else if (request.Url.AbsolutePath == "/api/debug-conteo")
            {
                // DEBUG: Retornar array conteo completo con índices
                response.ContentType = "application/json";
                try {
                    jsonResponse = "{\"conteo\": [";
                    for(int i = 0; i < conteo.Length; i++) {
                        if(i > 0) jsonResponse += ",";
                        // Escapar caracteres especiales para JSON
                        string asciiChar = "";
                        if(conteo[i] >= 32 && conteo[i] <= 126) {
                            asciiChar = ((char)conteo[i]).ToString();
                        } else {
                            asciiChar = "?";
                        }
                        jsonResponse += "{\"index\": " + i + ", \"valor\": " + conteo[i] + ", \"ascii\": \"" + asciiChar + "\"}";
                    }
                    jsonResponse += "]}";
                    responseString = jsonResponse;
                } catch(Exception ex) {
                    responseString = "{\"error\": \"" + ex.Message + "\"}";
                }
            }
            else if (request.Url.AbsolutePath == "/api/start")
            {
                // Acción INICIAR
                this.Invoke((MethodInvoker)delegate {
                    SendStartCount();
                    lblEstado.Text = "Iniciando desde WEB...";
                });
                responseString = "{\"status\": \"OK\"}";
            }
            else if (request.Url.AbsolutePath == "/api/reset")
            {
                // Acción RESET
                this.Invoke((MethodInvoker)delegate {
                    SendReset();
                    ModeMIX(); // Reenviar modo por si acaso
                    
                    // CLEAR LOGIC ADDED HERE
                    piezas2 = 0; piezas5 = 0; piezas10 = 0;
                    piezas20 = 0; piezas50 = 0; piezas100 = 0;
                    piezas200 = 0; piezas500 = 0; piezas1000 = 0; piezas2000 = 0; piezas10000 = 0; piezas20000 = 0;
                    
                    importe2 = 0; importe5 = 0; importe10 = 0;
                    importe20 = 0; importe50 = 0; importe100 = 0;
                    importe200 = 0; importe500 = 0; importe1000 = 0; importe2000 = 0; importe10000 = 0; importe20000 = 0;
                    
                    totalpiezas = 0;
                    totalImporte = 0;

                    lblEstado.Text = "Reseteando y Borrando...";
                });
                responseString = "{\"status\": \"OK\"}";
            }
            else if (request.Url.AbsolutePath == "/api/mode-mix")
            {
                // Cambiar a modo MIX (discrimina denominaciones)
                this.Invoke((MethodInvoker)delegate {
                    ModeMIX();
                    lblEstado.Text = "Cambiando a modo MIX...";
                });
                responseString = "{\"status\": \"OK\", \"mode\": \"MIX\"}";
            }
            else if (request.Url.AbsolutePath == "/api/mode-cnt")
            {
                // Cambiar a modo COUNT (solo cuenta piezas)
                this.Invoke((MethodInvoker)delegate {
                    ModeCNT();
                    lblEstado.Text = "Cambiando a modo COUNT...";
                });
                responseString = "{\"status\": \"OK\", \"mode\": \"CNT\"}";
            }
            else if (request.Url.AbsolutePath == "/api/clear")
            {
                // Acción BORRAR / CERRAR LOTE
                this.Invoke((MethodInvoker)delegate {
                    // 1. Mandar orden a la máquina para que se ponga en cero
                    SendClearMachine();
                    
                    // 2. Resetear variables de PC
                    piezas2 = 0; piezas5 = 0; piezas10 = 0;
                    piezas20 = 0; piezas50 = 0; piezas100 = 0;
                    piezas200 = 0; piezas500 = 0; piezas1000 = 0; piezas2000 = 0; piezas10000 = 0; piezas20000 = 0;
                    
                    importe2 = 0; importe5 = 0; importe10 = 0;
                    importe20 = 0; importe50 = 0; importe100 = 0;
                    importe200 = 0; importe500 = 0; importe1000 = 0; importe2000 = 0; importe10000 = 0; importe20000 = 0;
                    
                    totalpiezas = 0;
                    totalImporte = 0;
                    
                    lblEstado.Text = "Lote cerrado / Máquina borrada";
                });
                responseString = "{\"status\": \"OK\"}";
            }
            else
            {
                // Servir HTML (Frontend)
                responseString = GetHtmlInterface();
            }

            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }

        // COMANDO PARA BORRAR LA MÁQUINA (Usamos RESET "010" que funcionó)
        private void SendClearMachine()
        {
            byte[] buffer = new byte[3]; 
            buffer[0] = 0x30;  // '0'
            buffer[1] = 0x31;  // '1'
            buffer[2] = 0x30;  // '0' -> Comando "010" (Reset General)
            EnviarPuertoSerie(buffer);
        }



        private string GetHtmlInterface()
        {
            // Leer archivo HTML externo para evitar problemas de encoding
            string htmlPath = System.IO.Path.Combine(Application.StartupPath, "index.html");
            if (System.IO.File.Exists(htmlPath))
            {
                return System.IO.File.ReadAllText(htmlPath, System.Text.Encoding.UTF8);
            }
            else
            {
                // Fallback simple si no encuentra el archivo
                return "<html><body><h1>Error: index.html not found</h1></body></html>";
            }
        }


        private void TimerPolling_Tick(object sender, EventArgs e)
        {
            // Este método se ejecuta cada 200ms automáticamente
            
            // A. Preguntar estado a la máquina (Polling)
            ObtenerEstadoCuenta(); 

            // B. Revisar banderas (flags) que se actualizan en DatosRecibidosComPort
            if (ACK) 
            {
                lblOnLine.Text = "Conectado";
                lblOnLine.BackColor = Color.LightGreen;
            }

            if (WAITING) // "P" - 80
            {
                lblEstado.Text = "Esperando billetes...";
            }
            
            
            // AUTO-START DESHABILITADO - Ahora solo funciona con el botón "INICIAR MÁQUINA"
            // Si hay billetes (HOPPER) y no está contando, ESPERAR al botón
            // if ( (COUNTING_START_REQUEST) || (HOPPER && !COUNTING) )
            // {
            //     lblEstado.Text = "Iniciando conteo (Forzado)...";
            //     SendStartCount(); 
            // }


            if (COUNTING) // "Q" - 81
            {
                lblEstado.Text = "Contando...";
                lblContando.BackColor = Color.LimeGreen;
                lblContando.ForeColor = Color.White;
                // Actualizar pantalla con los números parciales
                ObtenerConteoParcial();
                PresentarConteo();
            }

            // C. Errores
            if (DISCHARGING_FAILURE  || ABNORMAL_DEVICE || JAMING_ERROR)
            {
                lblEstado.Text = "ERROR / ATASCO";
                lblAtasco.BackColor = Color.Red;
            }
            else
            {
                lblAtasco.BackColor = Color.Gray;
            }
        }

    }
}
