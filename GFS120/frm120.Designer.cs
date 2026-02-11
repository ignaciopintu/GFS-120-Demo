namespace GFS120
{
    partial class frm120
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.comport = new System.IO.Ports.SerialPort(this.components);
            this.timerOption = new System.Windows.Forms.Timer(this.components);
            this.lblErrores = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.lblSql = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.lblModoMix = new System.Windows.Forms.Label();
            this.lblOnLine = new System.Windows.Forms.Label();
            this.txtNroMaquina = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblTotalImporte = new System.Windows.Forms.Label();
            this.lblTotalPiezas = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblImporte20 = new System.Windows.Forms.Label();
            this.lblImporte50 = new System.Windows.Forms.Label();
            this.lblImporte100 = new System.Windows.Forms.Label();
            this.lblImporte200 = new System.Windows.Forms.Label();
            this.lblImporte500 = new System.Windows.Forms.Label();
            this.lblImporte1000 = new System.Windows.Forms.Label();
            this.lblImporte2000 = new System.Windows.Forms.Label();
            this.lblPiezas20 = new System.Windows.Forms.Label();
            this.lblPiezas50 = new System.Windows.Forms.Label();
            this.lblPiezas100 = new System.Windows.Forms.Label();
            this.lblPiezas200 = new System.Windows.Forms.Label();
            this.lblPiezas500 = new System.Windows.Forms.Label();
            this.lblPiezas1000 = new System.Windows.Forms.Label();
            this.lblPiezas2000 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblAtasco = new System.Windows.Forms.Label();
            this.lblContando = new System.Windows.Forms.Label();
            this.lblRechazo = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comport
            // 
            this.comport.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.DatosRecibidosComPort);
            // 
            // lblErrores
            // 
            this.lblErrores.AutoSize = true;
            this.lblErrores.Location = new System.Drawing.Point(23, 304);
            this.lblErrores.Name = "lblErrores";
            this.lblErrores.Size = new System.Drawing.Size(35, 13);
            this.lblErrores.TabIndex = 0;
            this.lblErrores.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 207);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 276;
            this.label1.Text = "Estado:";
            // 
            // lblEstado
            // 
            this.lblEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(24, 220);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(147, 22);
            this.lblEstado.TabIndex = 275;
            this.lblEstado.Text = "nuevo conteo";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(23, 166);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(78, 13);
            this.label37.TabIndex = 274;
            this.label37.Text = "Conexión SQL:";
            // 
            // lblSql
            // 
            this.lblSql.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSql.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSql.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSql.Location = new System.Drawing.Point(24, 179);
            this.lblSql.Name = "lblSql";
            this.lblSql.Size = new System.Drawing.Size(147, 22);
            this.lblSql.TabIndex = 273;
            this.lblSql.Text = "error";
            this.lblSql.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(23, 125);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(43, 13);
            this.label36.TabIndex = 272;
            this.label36.Text = "Control:";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(24, 85);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(71, 13);
            this.label35.TabIndex = 271;
            this.label35.Text = "Conexión PC:";
            // 
            // lblModoMix
            // 
            this.lblModoMix.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblModoMix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModoMix.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModoMix.Location = new System.Drawing.Point(24, 138);
            this.lblModoMix.Name = "lblModoMix";
            this.lblModoMix.Size = new System.Drawing.Size(147, 21);
            this.lblModoMix.TabIndex = 270;
            this.lblModoMix.Text = "sin modo";
            this.lblModoMix.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOnLine
            // 
            this.lblOnLine.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblOnLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOnLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOnLine.Location = new System.Drawing.Point(24, 98);
            this.lblOnLine.Name = "lblOnLine";
            this.lblOnLine.Size = new System.Drawing.Size(147, 21);
            this.lblOnLine.TabIndex = 269;
            this.lblOnLine.Text = "offline";
            this.lblOnLine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNroMaquina
            // 
            this.txtNroMaquina.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtNroMaquina.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNroMaquina.Location = new System.Drawing.Point(22, 32);
            this.txtNroMaquina.Name = "txtNroMaquina";
            this.txtNroMaquina.Size = new System.Drawing.Size(147, 35);
            this.txtNroMaquina.TabIndex = 267;
            this.txtNroMaquina.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNroMaquina.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNroMaquina_KeyPress);
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(21, 14);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(119, 13);
            this.lbl1.TabIndex = 268;
            this.lbl1.Text = "Nro. Máquina (slot):";
            // 
            // lblTotalImporte
            // 
            this.lblTotalImporte.BackColor = System.Drawing.Color.Blue;
            this.lblTotalImporte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalImporte.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotalImporte.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalImporte.Location = new System.Drawing.Point(447, 252);
            this.lblTotalImporte.Name = "lblTotalImporte";
            this.lblTotalImporte.Size = new System.Drawing.Size(98, 26);
            this.lblTotalImporte.TabIndex = 311;
            this.lblTotalImporte.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalPiezas
            // 
            this.lblTotalPiezas.BackColor = System.Drawing.Color.Blue;
            this.lblTotalPiezas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPiezas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPiezas.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotalPiezas.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalPiezas.Location = new System.Drawing.Point(334, 252);
            this.lblTotalPiezas.Name = "lblTotalPiezas";
            this.lblTotalPiezas.Size = new System.Drawing.Size(84, 26);
            this.lblTotalPiezas.TabIndex = 310;
            this.lblTotalPiezas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(257, 252);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 24);
            this.label4.TabIndex = 309;
            this.label4.Text = "Total:";
            // 
            // lblImporte20
            // 
            this.lblImporte20.BackColor = System.Drawing.Color.Black;
            this.lblImporte20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte20.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte20.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte20.Location = new System.Drawing.Point(447, 221);
            this.lblImporte20.Name = "lblImporte20";
            this.lblImporte20.Size = new System.Drawing.Size(98, 21);
            this.lblImporte20.TabIndex = 308;
            this.lblImporte20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte50
            // 
            this.lblImporte50.BackColor = System.Drawing.Color.Black;
            this.lblImporte50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte50.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte50.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte50.Location = new System.Drawing.Point(447, 195);
            this.lblImporte50.Name = "lblImporte50";
            this.lblImporte50.Size = new System.Drawing.Size(98, 21);
            this.lblImporte50.TabIndex = 307;
            this.lblImporte50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte100
            // 
            this.lblImporte100.BackColor = System.Drawing.Color.Black;
            this.lblImporte100.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte100.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte100.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte100.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte100.Location = new System.Drawing.Point(447, 169);
            this.lblImporte100.Name = "lblImporte100";
            this.lblImporte100.Size = new System.Drawing.Size(98, 21);
            this.lblImporte100.TabIndex = 306;
            this.lblImporte100.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte200
            // 
            this.lblImporte200.BackColor = System.Drawing.Color.Black;
            this.lblImporte200.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte200.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte200.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte200.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte200.Location = new System.Drawing.Point(447, 143);
            this.lblImporte200.Name = "lblImporte200";
            this.lblImporte200.Size = new System.Drawing.Size(98, 21);
            this.lblImporte200.TabIndex = 305;
            this.lblImporte200.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte500
            // 
            this.lblImporte500.BackColor = System.Drawing.Color.Black;
            this.lblImporte500.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte500.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte500.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte500.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte500.Location = new System.Drawing.Point(447, 117);
            this.lblImporte500.Name = "lblImporte500";
            this.lblImporte500.Size = new System.Drawing.Size(98, 21);
            this.lblImporte500.TabIndex = 304;
            this.lblImporte500.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte1000
            // 
            this.lblImporte1000.BackColor = System.Drawing.Color.Black;
            this.lblImporte1000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte1000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte1000.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte1000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte1000.Location = new System.Drawing.Point(447, 91);
            this.lblImporte1000.Name = "lblImporte1000";
            this.lblImporte1000.Size = new System.Drawing.Size(98, 21);
            this.lblImporte1000.TabIndex = 303;
            this.lblImporte1000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte2000
            // 
            this.lblImporte2000.BackColor = System.Drawing.Color.Black;
            this.lblImporte2000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte2000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte2000.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte2000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte2000.Location = new System.Drawing.Point(447, 65);
            this.lblImporte2000.Name = "lblImporte2000";
            this.lblImporte2000.Size = new System.Drawing.Size(98, 21);
            this.lblImporte2000.TabIndex = 302;
            this.lblImporte2000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas20
            // 
            this.lblPiezas20.BackColor = System.Drawing.Color.Black;
            this.lblPiezas20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas20.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas20.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas20.Location = new System.Drawing.Point(334, 221);
            this.lblPiezas20.Name = "lblPiezas20";
            this.lblPiezas20.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas20.TabIndex = 301;
            this.lblPiezas20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas50
            // 
            this.lblPiezas50.BackColor = System.Drawing.Color.Black;
            this.lblPiezas50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas50.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas50.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas50.Location = new System.Drawing.Point(334, 195);
            this.lblPiezas50.Name = "lblPiezas50";
            this.lblPiezas50.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas50.TabIndex = 300;
            this.lblPiezas50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas100
            // 
            this.lblPiezas100.BackColor = System.Drawing.Color.Black;
            this.lblPiezas100.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas100.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas100.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas100.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas100.Location = new System.Drawing.Point(334, 169);
            this.lblPiezas100.Name = "lblPiezas100";
            this.lblPiezas100.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas100.TabIndex = 299;
            this.lblPiezas100.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas200
            // 
            this.lblPiezas200.BackColor = System.Drawing.Color.Black;
            this.lblPiezas200.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas200.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas200.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas200.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas200.Location = new System.Drawing.Point(334, 143);
            this.lblPiezas200.Name = "lblPiezas200";
            this.lblPiezas200.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas200.TabIndex = 298;
            this.lblPiezas200.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas500
            // 
            this.lblPiezas500.BackColor = System.Drawing.Color.Black;
            this.lblPiezas500.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas500.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas500.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas500.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas500.Location = new System.Drawing.Point(334, 117);
            this.lblPiezas500.Name = "lblPiezas500";
            this.lblPiezas500.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas500.TabIndex = 297;
            this.lblPiezas500.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas1000
            // 
            this.lblPiezas1000.BackColor = System.Drawing.Color.Black;
            this.lblPiezas1000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas1000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas1000.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas1000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas1000.Location = new System.Drawing.Point(334, 91);
            this.lblPiezas1000.Name = "lblPiezas1000";
            this.lblPiezas1000.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas1000.TabIndex = 296;
            this.lblPiezas1000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas2000
            // 
            this.lblPiezas2000.BackColor = System.Drawing.Color.Black;
            this.lblPiezas2000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas2000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas2000.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas2000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas2000.Location = new System.Drawing.Point(334, 65);
            this.lblPiezas2000.Name = "lblPiezas2000";
            this.lblPiezas2000.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas2000.TabIndex = 295;
            this.lblPiezas2000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label17.Location = new System.Drawing.Point(447, 33);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(98, 32);
            this.label17.TabIndex = 294;
            this.label17.Text = "Importe";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(334, 33);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(84, 32);
            this.label16.TabIndex = 293;
            this.label16.Text = "Piezas";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(231, 222);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(18, 20);
            this.label15.TabIndex = 292;
            this.label15.Text = "$";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(231, 195);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(18, 20);
            this.label14.TabIndex = 291;
            this.label14.Text = "$";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(231, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 20);
            this.label5.TabIndex = 290;
            this.label5.Text = "$";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(231, 143);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(18, 20);
            this.label12.TabIndex = 289;
            this.label12.Text = "$";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(231, 117);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(18, 20);
            this.label11.TabIndex = 288;
            this.label11.Text = "$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(231, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(18, 20);
            this.label10.TabIndex = 287;
            this.label10.Text = "$";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(231, 65);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(18, 20);
            this.label9.TabIndex = 286;
            this.label9.Text = "$";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(277, 221);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 20);
            this.label8.TabIndex = 285;
            this.label8.Text = "20 -";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(277, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 20);
            this.label7.TabIndex = 284;
            this.label7.Text = "50 -";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(268, 169);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 20);
            this.label6.TabIndex = 283;
            this.label6.Text = "100 -";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(268, 143);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(45, 20);
            this.label18.TabIndex = 282;
            this.label18.Text = "200 -";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(268, 117);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(45, 20);
            this.label19.TabIndex = 281;
            this.label19.Text = "500 -";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(255, 91);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(58, 20);
            this.label20.TabIndex = 280;
            this.label20.Text = "1.000 -";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(255, 65);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(58, 20);
            this.label21.TabIndex = 279;
            this.label21.Text = "2.000 -";
            // 
            // lblAtasco
            // 
            this.lblAtasco.BackColor = System.Drawing.Color.Gray;
            this.lblAtasco.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAtasco.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblAtasco.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtasco.ForeColor = System.Drawing.Color.DarkGray;
            this.lblAtasco.Location = new System.Drawing.Point(202, 522);
            this.lblAtasco.Name = "lblAtasco";
            this.lblAtasco.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAtasco.Size = new System.Drawing.Size(153, 33);
            this.lblAtasco.TabIndex = 325;
            this.lblAtasco.Text = "Atasco";
            this.lblAtasco.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblContando
            // 
            this.lblContando.BackColor = System.Drawing.Color.Gray;
            this.lblContando.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblContando.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContando.ForeColor = System.Drawing.Color.DarkGray;
            this.lblContando.Location = new System.Drawing.Point(16, 522);
            this.lblContando.Name = "lblContando";
            this.lblContando.Size = new System.Drawing.Size(153, 33);
            this.lblContando.TabIndex = 324;
            this.lblContando.Text = "Contando";
            this.lblContando.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRechazo
            // 
            this.lblRechazo.BackColor = System.Drawing.Color.Gray;
            this.lblRechazo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRechazo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblRechazo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRechazo.ForeColor = System.Drawing.Color.DarkGray;
            this.lblRechazo.Location = new System.Drawing.Point(410, 522);
            this.lblRechazo.Name = "lblRechazo";
            this.lblRechazo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRechazo.Size = new System.Drawing.Size(153, 33);
            this.lblRechazo.TabIndex = 326;
            this.lblRechazo.Text = "Rechazo";
            this.lblRechazo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.LimeGreen;
            this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(410, 300);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(153, 50);
            this.btnIniciar.TabIndex = 327;
            this.btnIniciar.Text = "INICIAR";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // frm120
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 359);
            this.Controls.Add(this.lblRechazo);
            this.Controls.Add(this.lblAtasco);
            this.Controls.Add(this.lblContando);
            this.Controls.Add(this.lblTotalImporte);
            this.Controls.Add(this.lblTotalPiezas);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblImporte20);
            this.Controls.Add(this.lblImporte50);
            this.Controls.Add(this.lblImporte100);
            this.Controls.Add(this.lblImporte200);
            this.Controls.Add(this.lblImporte500);
            this.Controls.Add(this.lblImporte1000);
            this.Controls.Add(this.lblImporte2000);
            this.Controls.Add(this.lblPiezas20);
            this.Controls.Add(this.lblPiezas50);
            this.Controls.Add(this.lblPiezas100);
            this.Controls.Add(this.lblPiezas200);
            this.Controls.Add(this.lblPiezas500);
            this.Controls.Add(this.lblPiezas1000);
            this.Controls.Add(this.lblPiezas2000);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.lblSql);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.lblModoMix);
            this.Controls.Add(this.lblOnLine);
            this.Controls.Add(this.txtNroMaquina);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.lblErrores);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm120";
            this.Text = "Glory 120 v2.0";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort comport;
        private System.Windows.Forms.Timer timerOption;
        private System.Windows.Forms.Label lblErrores;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label lblSql;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lblModoMix;
        private System.Windows.Forms.Label lblOnLine;
        private System.Windows.Forms.TextBox txtNroMaquina;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblTotalImporte;
        private System.Windows.Forms.Label lblTotalPiezas;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblImporte20;
        private System.Windows.Forms.Label lblImporte50;
        private System.Windows.Forms.Label lblImporte100;
        private System.Windows.Forms.Label lblImporte200;
        private System.Windows.Forms.Label lblImporte500;
        private System.Windows.Forms.Label lblImporte1000;
        private System.Windows.Forms.Label lblImporte2000;
        private System.Windows.Forms.Label lblPiezas20;
        private System.Windows.Forms.Label lblPiezas50;
        private System.Windows.Forms.Label lblPiezas100;
        private System.Windows.Forms.Label lblPiezas200;
        private System.Windows.Forms.Label lblPiezas500;
        private System.Windows.Forms.Label lblPiezas1000;
        private System.Windows.Forms.Label lblPiezas2000;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblAtasco;
        private System.Windows.Forms.Label lblContando;
        private System.Windows.Forms.Label lblRechazo;
        private System.Windows.Forms.Button btnIniciar;
    }
}