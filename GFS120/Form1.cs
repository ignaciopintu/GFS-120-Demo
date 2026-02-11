using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using System.Data.SqlClient;

namespace GFS220
{
    public partial class Form1 : Form
    {
        bool autoOff = false;
        bool ready = false;
        bool contando = false;
        bool salir = false;

        string nroSlot = "0";
        byte[] conteo = new byte[24];
        int parcial_20 = 0;
        int parcial_50 = 0;
        int parcial_100 = 0;
        int parcial_200 = 0;
        int parcial_500 = 0;
        int parcial_1000 = 0;
        int parcial_2000 = 0;

        double piezas20 = 0;
        double piezas50 = 0;
        double piezas100 = 0;
        double piezas200 = 0;
        double piezas500 = 0;
        double piezas1000 = 0;
        double piezas2000 = 0;

        double totalpiezas = 0;

        double importe20 = 0;
        double importe50 = 0;
        double importe100 = 0;
        double importe200 = 0;
        double importe500 = 0;
        double importe1000 = 0;
        double importe2000 = 0;
        double totalImporte = 0;

        string serverNameSQL = "LAPTOP-A0Q8JOHT";
        string database = "casbilletes";
        string user = "casbi";
        string password = "cas1234";
        string strConexion = "";

        string usbPort = "";

        bool WAITING;
        bool COUNTING;
        bool COUNTING_START_REQUEST;
        bool ON_RESET;
        int ESTADO_MAQUINA;
        bool ACK;


        bool HOPPER;
        bool STACKER;
        bool REJECT;
        bool DISCHARGING_FAILURE;

        bool JAMING_ERROR;
        bool COUNTING_ERROR;
        bool ABNORMAL_DEVICE;

        bool REJECT_FULL;
        bool STACKER_FULL;

        bool GFS120_INICIADA;

        bool acumularConteo;
        bool conteoAcumulado;
        bool salirDelConteo;

        bool erroresConteo;

        bool cuentaIniciada;
        bool cuentaPausada;


        public Form1()
        {

            InitializeComponent();

            CheckForIllegalCrossThreadCalls = false;

            BuscarPuertos();

            //levantar configuraciones
            string archivo = Application.StartupPath.ToString() + "\\config.txt";
            System.IO.StreamReader file = new System.IO.StreamReader(archivo);
            //usbPort = file.ReadLine();
            serverNameSQL = file.ReadLine();
            database = file.ReadLine();
            user = file.ReadLine();
            password = file.ReadLine();
            file.Close();

            //inicializar y abrir el puerto
            comport.PortName = usbPort; // "COM6";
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
            catch
            {
                lblErrores.Text = "No se encuentra una Glory GFS220 disponible";
                lblErrores.BackColor = Color.FromArgb(255, 192, 192);
            }

            timerOption.Start();

        }

        // GF120 ===================================================================================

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
            byte[] buffer = new byte[27];   //27
            //"254" & "000" & "000" & "000" & "000" & "000" & "000" & "000" & "000"

            buffer[0] = 0x32;  //  "254"
            buffer[1] = 0x35;  //
            buffer[2] = 0x34;  //

            buffer[3] = 0x30;  //  "000"
            buffer[4] = 0x30;  //
            buffer[5] = 0x30;  //

            buffer[6] = 0x30;  //  "000"
            buffer[7] = 0x30;  //
            buffer[8] = 0x30;  //

            buffer[9] = 0x30;  //  "000"
            buffer[10] = 0x30;  //
            buffer[11] = 0x30;  //

            buffer[12] = 0x30;  //  "000"
            buffer[13] = 0x30;  //
            buffer[14] = 0x30;  //

            buffer[15] = 0x30;  //  "000"
            buffer[16] = 0x30;  //
            buffer[17] = 0x30;  //

            buffer[18] = 0x30;  //  "000"
            buffer[19] = 0x30;  //
            buffer[20] = 0x30;  //

            buffer[21] = 0x30;  //  "000"
            buffer[22] = 0x30;  //
            buffer[23] = 0x30;  //

            buffer[24] = 0x30;  //  "000"
            buffer[25] = 0x30;  //
            buffer[26] = 0x30;  //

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

        private void ModeDD()
        {
            byte[] buffer = new byte[3];
            buffer[0] = 0x30;  //  "011"
            buffer[1] = 0x31;  // 
            buffer[2] = 0x31;  //  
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


        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ObtenerConteoParcial()
        {
            parcial_20 = (conteo[18] - 48) * 100 + (conteo[19] - 48) * 10 + (conteo[20] - 48);
            parcial_50 = (conteo[15] - 48) * 100 + (conteo[16] - 48) * 10 + (conteo[17] - 48);
            parcial_100 = (conteo[12] - 48) * 100 + (conteo[13] - 48) * 10 + (conteo[14] - 48);
            parcial_200 = (conteo[9] - 48) * 100 + (conteo[10] - 48) * 10 + (conteo[11] - 48);
            parcial_500 = (conteo[6] - 48) * 100 + (conteo[7] - 48) * 10 + (conteo[8] - 48);
            parcial_1000 = ((conteo[3] - 48) * 100) + ((conteo[4] - 48) * 10) + (conteo[5] - 48);
            parcial_2000 = ((conteo[0] - 48) * 100) + ((conteo[1] - 48) * 10) + (conteo[2] - 48);
        }

        private void AcumularConteo()
        {
            lblPiezas20.Text = "";
            lblPiezas50.Text = "";
            lblPiezas100.Text = "";
            lblPiezas200.Text = "";
            lblPiezas500.Text = "";
            lblPiezas1000.Text = "";
            lblPiezas2000.Text = "";

            piezas20 = piezas20 + parcial_20;
            piezas50 = piezas50 + parcial_50;
            piezas100 = piezas100 + parcial_100;
            piezas200 = piezas200 + parcial_200;
            piezas500 = piezas500 + parcial_500;
            piezas1000 = piezas1000 + parcial_1000;
            piezas2000 = piezas2000 + parcial_2000;

            importe20 = piezas20 * 20;
            importe50 = piezas50 * 50;
            importe100 = piezas100 * 100;
            importe200 = piezas200 * 200;
            importe500 = piezas500 * 500;
            importe1000 = piezas1000 * 1000;
            importe2000 = piezas2000 * 2000;

            if (piezas20 > 0)
                lblPiezas20.Text = piezas20.ToString();
            if (piezas50 > 0)
                lblPiezas50.Text = piezas50.ToString();
            if (piezas100 > 0)
                lblPiezas100.Text = piezas100.ToString();
            if (piezas200 > 0)
                lblPiezas200.Text = piezas200.ToString();
            if (piezas500 > 0)
                lblPiezas500.Text = piezas500.ToString();
            if (piezas1000 > 0)
                lblPiezas1000.Text = piezas1000.ToString();
            if (piezas2000 > 0)
                lblPiezas2000.Text = piezas2000.ToString();
            totalpiezas = piezas20 + piezas50 + piezas100 + piezas200 + piezas500 + piezas1000 + piezas2000;
            lblTotalPiezas.Text = totalpiezas.ToString();

            if (importe20 > 0)
                lblImporte20.Text = importe20.ToString();
            if (importe50 > 0)
                lblImporte50.Text = importe50.ToString();
            if (importe100 > 0)
                lblImporte100.Text = importe100.ToString();
            if (importe200 > 0)
                lblImporte200.Text = importe200.ToString();
            if (importe500 > 0)
                lblImporte500.Text = importe500.ToString();
            if (importe1000 > 0)
                lblImporte1000.Text = importe1000.ToString();
            if (importe2000 > 0)
                lblImporte2000.Text = importe2000.ToString();
            lblTotalImporte.Text = (importe20 + importe50 + importe100 + importe200 + importe500 + importe1000 + importe2000).ToString();
            totalImporte = importe20 + importe50 + importe100 + importe200 + importe500 + importe1000 + importe2000;
            conteoAcumulado = true;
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
                Thread.Sleep(200);
                while (comport.BytesToRead > 0)
                {
                    datosRecibidos.Add((byte)comport.ReadByte());
                }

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
                            GFS120_INICIADA = false;
                            break;
                        case 5:
                            ON_RESET = true;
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
                    for (i = 0; i < 24; i++)
                        conteo[i] = datosRecibidos[i + 7];
                }

            }
            catch (Exception ex)
            {
                lblErrores.Text = ex.Message.ToString();
                //EventLog.save(ex.Message.ToString(), "DatosRecibidosComPort");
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


        private void CerrarLote()
        {
            //// grabar en el txt de visitas                                
            //string archivo = Application.StartupPath.ToString() + "\\Recuento.txt";
            //System.IO.StreamWriter sw = new System.IO.StreamWriter(archivo, true);
            //string texto = DateTime.Now.ToString() + "," + nroSlot + "," + piezas2000.ToString() + "," + piezas1000.ToString()
            //+ "," + piezas500.ToString() + "," + piezas200.ToString() + "," + piezas100.ToString() + "," + piezas50.ToString() + "," + piezas20.ToString()
            //+ "," + importe2000.ToString() + "," + importe1000.ToString() + "," + importe500.ToString() + "," + importe200.ToString()
            //+ "," + importe100.ToString() + "," + importe50.ToString() + "," + importe20.ToString() + "," + totalpiezas.ToString() + "," + totalImporte.ToString();
            //sw.WriteLine(texto);
            //sw.Close();



            ////insertar el registro de conteo en la BD
            //string queryInsert = "INSERT INTO recuento_billetes_glory (Numero, C2000, C1000, C500, C200, C100, C50, C20, Lote, Fecha, TotalImporteC, TotalPiezasC, erroresConteo) " +
            //   "VALUES (@Numero, @C2000, @C1000, @C500, @C200, @C100, @C50, @C20, @Lote, @Fecha, @TotalImporteC, @TotalPiezasC, 0)";

            //SqlCommand oComando = new SqlCommand(queryInsert, oConexion);
            //oComando.Parameters.AddWithValue("@Numero", numeroConteo);
            //oComando.Parameters.AddWithValue("@C2000", piezas2000);
            //oComando.Parameters.AddWithValue("@C1000", piezas1000);
            //oComando.Parameters.AddWithValue("@C500", piezas500);
            //oComando.Parameters.AddWithValue("@C200", piezas200);
            //oComando.Parameters.AddWithValue("@C100", piezas100);
            //oComando.Parameters.AddWithValue("@C50", piezas50);
            //oComando.Parameters.AddWithValue("@C20", piezas20);
            //oComando.Parameters.AddWithValue("@Lote", numeroConteo);
            //oComando.Parameters.AddWithValue("@Fecha", DateTime.Now);
            //oComando.Parameters.AddWithValue("@TotalImporteC", totalImporte);
            //oComando.Parameters.AddWithValue("@TotalPiezasC", totalpiezas);

        }

        private void OpcionSeleccionada(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.NumPad1)
            {
                salirDelConteo = false;

                iniciarDeposito();
                //if (depositando)
                //{
                //    while (!MEI.Idling_Bit)
                //    {
                //        aceptaBillete();
                //    }
                //    depositando = false;
                //    timer2.Enabled = false;
                //    timer2.Stop();
                //    puedePolear = false;
                //    label2.Text = "1 - Depositar";
                //    txtOpcion.Focus();
                //    txtOpcion.Text = "";
                //    lblErrores.Text = "";

                //    //grabar en la SQL
                //    grabarDeposito();

                //    txtID.Text = "";
                //    MEI.Clear();
                //    listViewDepo.Items.Clear();
                //    listViewTotales.Items.Clear();
                //    lblBillete.Text = "$";
                //    lblUsuario.Text = "";
                //}
                //else
                //{
                //    lblUsuario.Text = "Usuario:";
                //    lblErrores.Text = "";
                //    depositando = true;
                //    txtOpcion.Focus();
                //    txtOpcion.Text = "";
                //    txtID.Focus();
                //    txtID.Text = "";
                //}
            }
            if (e.KeyCode == Keys.NumPad2)
            {
                //grabar();
                salirDelConteo = true;
            }

                //if (e.KeyCode == Keys.NumPad2 && !depositando)
                //{
                //    //lblErrores.Text = "";
                //    //lblUsuario.Text = "Usuario:";
                //    //recaudando = true;
                //    //depositando = false;
                //    //txtOpcion.Focus();
                //    //txtOpcion.Text = "";
                //    //txtID.Focus();
                //    //txtID.Text = "";
                //}

                //if (e.KeyCode == Keys.NumPad3 && !depositando && !recaudando)
                //{
                //    Application.Exit();
                //}

                if (e.KeyCode != Keys.NumPad1 && e.KeyCode != Keys.NumPad2 && e.KeyCode != Keys.NumPad3)
            {
                txtOpcion.Focus();
                txtOpcion.Text = "";
            }
        }

        private void iniciarDeposito()
        {

            WAITING = false;
            COUNTING = false;
            COUNTING_START_REQUEST = false;
            ON_RESET = false;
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

            btnGrabar.Enabled = true;

            do
            {
                ObtenerEstadoCuenta();

                if (WAITING)  //"P"
                {
                    lblErrores.Text = "Coloque billetes en la tolva";
                    ObtenerConteoParcial();
                }
                if (!COUNTING)
                {
                    acumularConteo = true;
                    for (int i = 0; i < 24; i++)
                    {
                        if (conteo[i] > 48)
                        {
                            acumularConteo = false;
                            conteoAcumulado = false;
                        }
                    }
                    if (acumularConteo && !conteoAcumulado)
                    {
                        AcumularConteo();
                    }
                    else
                    {
                        ObtenerConteoParcial();
                    }
                }
                if (COUNTING && !HOPPER && !conteoAcumulado)
                {
                    ObtenerConteoParcial();
                    AcumularConteo();
                }

                if (COUNTING) //"Q"
                {
                    lblErrores.Text = "Contando...";
                    ObtenerConteoParcial();
                    acumularConteo = true;
                    conteoAcumulado = false;
                    for (int i = 0; i < 24; i++)
                    {
                        if (conteo[i] > 48)
                        {
                            acumularConteo = false;
                            conteoAcumulado = true;
                        }
                    }
                }

                if (DISCHARGING_FAILURE || ABNORMAL_DEVICE)
                {
                    SendReset();
                    ModeMIX();
                }
                if (COUNTING_START_REQUEST) //"R"
                {
                    SendStartCount();
                }

                Application.DoEvents();
                if (salirDelConteo)
                {
                    borrar();
                    break;
                }
                    

            } while (true);
        }

        private void borrar()
        {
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

            piezas20 = 0;
            piezas50 = 0;
            piezas100 = 0;
            piezas200 = 0;
            piezas500 = 0;
            piezas1000 = 0;
            piezas2000 = 0;

            importe20 = 0;
            importe50 = 0;
            importe100 = 0;
            importe200 = 0;
            importe500 = 0;
            importe1000 = 0;
            importe2000 = 0;

            totalpiezas = 0;
            lblTotalPiezas.Text = "";

            lblTotalImporte.Text = "";
            totalImporte = 0;
            lblErrores.Text = "";
        }

        private void txtOpcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            salirDelConteo = true;
        }

        private void timerOption_Tick(object sender, EventArgs e)
        {
            txtOpcion.Focus();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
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

            do
            {
                ObtenerEstadoCuenta();

                if (WAITING)  //"P"
                {
                    lblErrores.Text = "Coloque billetes en la tolva";
                    ObtenerConteoParcial();
                }
                if (!COUNTING)
                {
                    acumularConteo = true;
                    for (int i = 0; i < 24; i++)
                    {
                        if (conteo[i] > 48)
                        {
                            acumularConteo = false;
                            conteoAcumulado = false;
                        }
                    }
                    if (acumularConteo && !conteoAcumulado)
                    {
                        AcumularConteo();
                    }
                    else
                    {
                        ObtenerConteoParcial();
                    }
                }
                if (COUNTING && !HOPPER && !conteoAcumulado)
                {
                    ObtenerConteoParcial();
                    AcumularConteo();
                }

                if (COUNTING) //"Q"
                {
                    lblErrores.Text = "Contando...";
                    ObtenerConteoParcial();
                    acumularConteo = true;
                    conteoAcumulado = false;
                    for (int i = 0; i < 24; i++)
                    {
                        if (conteo[i] > 48)
                        {
                            acumularConteo = false;
                            conteoAcumulado = true;
                        }
                    }
                }

                if (DISCHARGING_FAILURE || ABNORMAL_DEVICE)
                {
                    SendReset();
                    ModeMIX();
                }
                if (COUNTING_START_REQUEST) //"R"
                {
                    SendStartCount();
                }

                Application.DoEvents();

            } while (true);


        }

    }
}



