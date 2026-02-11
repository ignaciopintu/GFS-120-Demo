using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO.Ports;
using System.Threading;

namespace GFS120
{
    public partial class Form : System.Windows.Forms.Form
    {
            string nroSlot = "0";
            byte[] conteo = new byte[100];
            int parcial_2 = 0;
            int parcial_5 = 0;
            int parcial_10 = 0;
            int parcial_20 = 0;
            int parcial_50 = 0;
            int parcial_100 = 0;
            int parcial_200 = 0;
            int parcial_500 = 0;
            int parcial_1000 = 0;
            int parcial_2000 = 0;
            int intentos = 0;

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


            public Form()
            {

                InitializeComponent();

                CheckForIllegalCrossThreadCalls = false;

                BuscarPuertos();

                //levantar configuraciones
                string archivo = Application.StartupPath.ToString() + "\\config.txt";
                System.IO.StreamReader file = new System.IO.StreamReader(archivo);
                serverNameSQL = file.ReadLine();
                database = file.ReadLine();
                user = file.ReadLine();
                password = file.ReadLine();
                usbPort = file.ReadLine();
                file.Close();

                //inicializar y abrir el puerto
                
                comport.PortName = usbPort;
                comport.BaudRate = 2400;
                comport.DataBits = 7;
                comport.Parity = Parity.Even;
                comport.StopBits = StopBits.One;
                comport.Handshake = Handshake.None;
                comport.ReadTimeout = 800;
                comport.WriteTimeout = 800;
                try
                {
                    comport.Open();
                    ACK = false;
                    //ver si la gfs120 responde
                    for (intentos = 0; intentos < 4; intentos++)
                    {
                        SendReset();
                        Thread.Sleep(200);
                        if (ACK)
                            break;
                    }
                    if (intentos == 4)
                    {    //no respondio
                        lblOnLine.Text = "offline";
                        lblOnLine.BackColor = Color.FromArgb(255, 192, 192);
                        lblErrores.Text = "No se encuentra una Glory GFS120 disponible";
                        // lblErrores.BackColor = Color.FromArgb(255, 192, 192);
                    }
                    else
                    {   //respondio ok
                        lblOnLine.Text = "online";
                        lblOnLine.BackColor = Color.FromArgb(255, 255, 192);
                        //ver si se pone en modo mix
                        for (intentos = 0; intentos < 4; intentos++)
                        {
                            ModeMIX();
                            Thread.Sleep(200);
                            if (ACK)
                                break;
                        }
                        if (intentos == 4)
                        {   //no responde al comando
                            lblModoMix.Text = "ERROR";
                            lblModoMix.BackColor = Color.FromArgb(255, 192, 192);
                        }
                        else
                        {   //respuesta ok
                            lblModoMix.Text = "modo MIX iniciado";
                            lblModoMix.BackColor = Color.FromArgb(255, 255, 192);
                            GFS120_INICIADA = true;
                        }
                    }
                }
                catch
                {
                    lblErrores.Text = "No se encuentra una Glory GFS120 disponible";
                    //lblErrores.BackColor = Color.FromArgb(255, 192, 192);
                }

                //comprobar conexion sql
                strConexion = "Data Source= " + serverNameSQL + "; Initial Catalog = " + database + "; User Id = " + user + "; Password = " + password;
                SqlConnection sqlConexion = new SqlConnection(strConexion);
                try
                {
                    sqlConexion.Open();
                    lblSql.Text = "OK";
                    lblSql.BackColor = Color.FromArgb(255, 255, 192);
                }
                catch
                {
                    lblSql.Text = "error";
                    lblSql.BackColor = Color.FromArgb(255, 192, 192);
                }
                finally
                {
                    sqlConexion.Close();
                }

                //lblErrores.Text = "";

            }

            private void txtNroMaquina_KeyPress(object sender, KeyPressEventArgs e)
            {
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
                    btnCancelar.Enabled = true;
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
                        }
                        if (COUNTING_START_REQUEST && !HOPPER) //"R"
                        {
                            lblEstado.Text = "en pausa...";
                        }
                        if (COUNTING_START_REQUEST && !HOPPER && !STACKER)
                        {
                            //por si sacan los billetes muy rapido vuelvo a perdir el conteo
                            ObtenerConteoParcial();
                            PresentarConteo();
                            grabarDeposito();
                            break;
                        }
                        if (HOPPER)
                        {
                            lblEstado.Text = "Contando";
                            lblEstado.Refresh();
                        }

                        if (COUNTING) //"Q"
                        {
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
                            Thread.Sleep(300);
                        }

                        Application.DoEvents();

                        if (cancelarlConteo)
                            break;

                    } while (true);

                    borrar();
                    btnCancelar.Enabled = false;
                }

            }

            private void ObtenerConteoParcial()
            {
                int snapPiezas2 = 0;
                int snapPiezas5 = 0;
                int snapPiezas10 = 0;
                int snapPiezas20 = 0;
                int snapPiezas50 = 0;
                int snapPiezas100 = 0;
                int snapPiezas200 = 0;
                int snapPiezas500 = 0;
                int snapPiezas1000 = 0;
                int snapPiezas2000 = 0;

                snapPiezas2 = (conteo[45] - 48) * 100 + (conteo[46] - 48) * 10 + (conteo[47] - 48);
                snapPiezas5 = (conteo[42] - 48) * 100 + (conteo[43] - 48) * 10 + (conteo[44] - 48);
                snapPiezas10 = (conteo[39] - 48) * 100 + (conteo[40] - 48) * 10 + (conteo[41] - 48);
                snapPiezas20 = (conteo[36] - 48) * 100 + (conteo[37] - 48) * 10 + (conteo[38] - 48);
                snapPiezas50 = (conteo[33] - 48) * 100 + (conteo[34] - 48) * 10 + (conteo[35] - 48);
                snapPiezas100 = (conteo[30] - 48) * 100 + (conteo[31] - 48) * 10 + (conteo[32] - 48);
                snapPiezas200 = (conteo[27] - 48) * 100 + (conteo[28] - 48) * 10 + (conteo[29] - 48);
                snapPiezas500 = (conteo[24] - 48) * 100 + (conteo[25] - 48) * 10 + (conteo[26] - 48);
                snapPiezas1000 = ((conteo[21] - 48) * 100) + ((conteo[22] - 48) * 10) + (conteo[23] - 48);
                snapPiezas2000 = ((conteo[18] - 48) * 100) + ((conteo[19] - 48) * 10) + (conteo[20] - 48);

                if (snapPiezas2 == 0)
                    parcial_2 = 0;

                if (snapPiezas5 == 0)
                    parcial_5 = 0;

                if (snapPiezas10 == 0)
                    parcial_10 = 0;

                if (snapPiezas20 == 0)
                    parcial_20 = 0;

                if (snapPiezas50 == 0)
                    parcial_50 = 0;

                if (snapPiezas100 == 0)
                    parcial_100 = 0;

                if (snapPiezas200 == 0)
                    parcial_200 = 0;

                if (snapPiezas500 == 0)
                    parcial_500 = 0;

                if (snapPiezas1000 == 0)
                    parcial_1000 = 0;

                if (snapPiezas2000 == 0)
                    parcial_2000 = 0;

                if (snapPiezas2 > parcial_2)
                {
                    piezas2 += snapPiezas2 - parcial_2;
                    parcial_2 = snapPiezas2;
                }
                if (snapPiezas5 > parcial_5)
                {
                    piezas5 += snapPiezas5 - parcial_5;
                    parcial_5 = snapPiezas5;
                }
                if (snapPiezas10 > parcial_10)
                {
                    piezas10 += snapPiezas10 - parcial_10;
                    parcial_10 = snapPiezas10;
                }
                if (snapPiezas20 > parcial_20)
                {
                    piezas20 += snapPiezas20 - parcial_20;
                    parcial_20 = snapPiezas20;
                }
                if (snapPiezas50 > parcial_50)
                {
                    piezas50 += snapPiezas50 - parcial_50;
                    parcial_50 = snapPiezas50;
                }
                if (snapPiezas100 > parcial_100)
                {
                    piezas100 += snapPiezas100 - parcial_100;
                    parcial_100 = snapPiezas100;
                }
                if (snapPiezas200 > parcial_200)
                {
                    piezas200 += snapPiezas200 - parcial_200;
                    parcial_200 = snapPiezas200;
                }
                if (snapPiezas500 > parcial_500)
                {
                    piezas500 += snapPiezas500 - parcial_500;
                    parcial_500 = snapPiezas500;
                }
                if (snapPiezas1000 > parcial_1000)
                {
                    piezas1000 += snapPiezas1000 - parcial_1000;
                    parcial_1000 = snapPiezas1000;
                }
                if (snapPiezas2000 > parcial_2000)
                {
                    piezas2000 += snapPiezas2000 - parcial_2000;
                    parcial_2000 = snapPiezas2000;
                }

            }

            private void PresentarConteo()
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

                if (piezas2 > 0)
                {
                    lblPiezas2.Text = piezas2.ToString();
                    lblImporte2.Text = (piezas2 * 2).ToString();
                }
                if (piezas5 > 0)
                {
                    lblPiezas5.Text = piezas5.ToString();
                    lblImporte5.Text = (piezas5 * 5).ToString();
                }
                if (piezas10 > 0)
                {
                    lblPiezas10.Text = piezas10.ToString();
                    lblImporte10.Text = (piezas10 * 10).ToString();
                }
                if (piezas20 > 0)
                {
                    lblPiezas20.Text = piezas20.ToString();
                    lblImporte20.Text = (piezas20 * 20).ToString();
                }
                if (piezas50 > 0)
                {
                    lblPiezas50.Text = piezas50.ToString();
                    lblImporte50.Text = (piezas50 * 50).ToString();
                }
                if (piezas100 > 0)
                {
                    lblPiezas100.Text = piezas100.ToString();
                    lblImporte100.Text = (piezas100 * 100).ToString();
                }
                if (piezas200 > 0)
                {
                    lblPiezas200.Text = piezas200.ToString();
                    lblImporte200.Text = (piezas200 * 200).ToString();
                }
                if (piezas500 > 0)
                {
                    lblPiezas500.Text = piezas500.ToString();
                    lblImporte500.Text = (piezas500 * 500).ToString();
                }
                if (piezas1000 > 0)
                {
                    lblPiezas1000.Text = piezas1000.ToString();
                    lblImporte1000.Text = (piezas1000 * 1000).ToString();
                }
                if (piezas2000 > 0)
                {
                    lblPiezas2000.Text = piezas2000.ToString();
                    lblImporte2000.Text = (piezas2000 * 2000).ToString();
                }

                totalpiezas = piezas2 + piezas5 + piezas10 + piezas20 + piezas50 + piezas100 + piezas200 + piezas500 + piezas1000 + piezas2000;
                lblTotalPiezas.Text = totalpiezas.ToString();

                totalImporte = importe2 + importe5 + importe10 + importe20 + importe50 + importe100 + importe200 + importe500 + importe1000 + importe2000;
                lblTotalImporte.Text = totalImporte.ToString();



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

                lblPiezas2.Text = "";
                lblPiezas5.Text = "";
                lblPiezas10.Text = "";
                lblPiezas20.Text = "";
                lblPiezas50.Text = "";
                lblPiezas100.Text = "";
                lblPiezas200.Text = "";
                lblPiezas500.Text = "";
                lblPiezas1000.Text = "";
                lblPiezas2000.Text = "";

                lblImporte2.Text = "";
                lblImporte5.Text = "";
                lblImporte10.Text = "";
                lblImporte20.Text = "";
                lblImporte50.Text = "";
                lblImporte100.Text = "";
                lblImporte200.Text = "";
                lblImporte500.Text = "";
                lblImporte1000.Text = "";
                lblImporte2000.Text = "";

                lblTotalImporte.Text = "";
                lblTotalPiezas.Text = "";
                lblErrores.Text = "";
                lblEstado.Text = "nuevo conteo";
                txtNroMaquina.Text = "";
                timerOption.Start();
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
                byte[] buffer = new byte[3];   //27

                buffer[0] = 0x30;  //  "254"    0x34
                buffer[1] = 0x31;  //           0x39
                buffer[2] = 0x34;  //           0x34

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

            private void ModeMIX()
            {
                byte[] buffer = new byte[3];
                buffer[0] = 0x30;  //  "012"
                buffer[1] = 0x31;  // 
                buffer[2] = 0x32;  //  
                EnviarPuertoSerie(buffer);
            }

            private void btnGrabar_Click(object sender, EventArgs e)
            {
                cancelarlConteo = true;
            }

            private void timerOption_Tick(object sender, EventArgs e)
            {
                txtNroMaquina.Focus();
            }

            private void grabarDeposito()
            {
                try
                {

                    // grabar en el txt de visitas                                
                    string archivo = Application.StartupPath.ToString() + "\\Recuento.txt";
                    System.IO.StreamWriter sw = new System.IO.StreamWriter(archivo, true);
                    string texto = DateTime.Now.ToString() + "," + nroSlot + "," + piezas2000.ToString() + "," + piezas1000.ToString()
                    + "," + piezas500.ToString() + "," + piezas200.ToString() + "," + piezas100.ToString() + "," + piezas50.ToString() + "," + piezas20.ToString()
                    + "," + importe2000.ToString() + "," + importe1000.ToString() + "," + importe500.ToString() + "," + importe200.ToString()
                    + "," + importe100.ToString() + "," + importe50.ToString() + "," + importe20.ToString() + "," + totalpiezas.ToString() + "," + totalImporte.ToString();
                    sw.WriteLine(texto);
                    sw.Close();

                    string _cnn = "Data Source = " + serverNameSQL + "; Initial Catalog = casbilletes; user id = " + user + "; password = " + password;
                    SqlConnection conexion = new SqlConnection(_cnn);

                    //obtener el ultimo valor de linea insertada
                    string queryInsert = "SELECT max(Numero) as maximo FROM [recuento_billetes_glory]";
                    SqlCommand comando = new SqlCommand(queryInsert, conexion);

                    //conecto a la bd
                    conexion.Open();

                    //ejecuto consulta
                    SqlDataReader _lector = comando.ExecuteReader();
                    int ultimoDepo = 0;
                    //verifico si hay resultado
                    if (_lector.HasRows)
                    {
                        _lector.Read();
                        ultimoDepo = (int)_lector["maximo"];
                        ultimoDepo++;
                    }
                    conexion.Close();

                    //insertar el registro de conteo en la BD
                    queryInsert = "INSERT INTO recuento_billetes_glory (Numero, C2000, C1000, C500, C200, C100, C50, C20, Lote, Fecha, TotalImporteC, TotalPiezasC, erroresConteo) " +
                       "VALUES (@Numero, @C2000, @C1000, @C500, @C200, @C100, @C50, @C20, @Lote, @Fecha, @TotalImporteC, @TotalPiezasC, 0)";

                    SqlCommand oComando = new SqlCommand(queryInsert, conexion);
                    oComando.Parameters.AddWithValue("@Numero", ultimoDepo);  //numero secuencial que no es necesario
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

            private void timerOption_Tick_1(object sender, EventArgs e)
            {
                txtNroMaquina.Focus();
            }

            private void btnCancelar_Click(object sender, EventArgs e)
            {
                cancelarlConteo = true;
            }
        }

    
}
