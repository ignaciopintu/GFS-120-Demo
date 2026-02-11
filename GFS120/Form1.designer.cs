namespace GFS220
{
    partial class Form1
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
            this.btnGrabar = new System.Windows.Forms.Button();
            this.label38 = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.lblSql = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.lblAutomatico = new System.Windows.Forms.Label();
            this.lblOnLine = new System.Windows.Forms.Label();
            this.lblTotalImporte = new System.Windows.Forms.Label();
            this.lblTotalPiezas = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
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
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblErrores = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.rdb_HOPPER = new System.Windows.Forms.RadioButton();
            this.rdb_REJECT = new System.Windows.Forms.RadioButton();
            this.rdb_STACKER = new System.Windows.Forms.RadioButton();
            this.rdb_DISCHARGING_FAILURE = new System.Windows.Forms.RadioButton();
            this.rdb_REJECT_FULL = new System.Windows.Forms.RadioButton();
            this.rdb_STACKER_FULL = new System.Windows.Forms.RadioButton();
            this.rdb_JAMING_ERROR = new System.Windows.Forms.RadioButton();
            this.rdb_COUNTING_ERROR = new System.Windows.Forms.RadioButton();
            this.rdb_ABNORMAL_DEVICE = new System.Windows.Forms.RadioButton();
            this.rdb_ON_RESET = new System.Windows.Forms.RadioButton();
            this.rdb_COUNTING_START_REQUEST = new System.Windows.Forms.RadioButton();
            this.rdb_COUNTING = new System.Windows.Forms.RadioButton();
            this.rdb_WAITING = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtOpcion = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // comport
            // 
            this.comport.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.DatosRecibidosComPort);
            // 
            // timerOption
            // 
            this.timerOption.Enabled = true;
            this.timerOption.Interval = 1000;
            this.timerOption.Tick += new System.EventHandler(this.timerOption_Tick);
            // 
            // btnGrabar
            // 
            this.btnGrabar.Enabled = false;
            this.btnGrabar.Location = new System.Drawing.Point(327, 302);
            this.btnGrabar.Name = "btnGrabar";
            this.btnGrabar.Size = new System.Drawing.Size(211, 23);
            this.btnGrabar.TabIndex = 96;
            this.btnGrabar.Text = "Grabar";
            this.btnGrabar.UseVisualStyleBackColor = true;
            this.btnGrabar.Click += new System.EventHandler(this.btnGrabar_Click);
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(960, 297);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(43, 13);
            this.label38.TabIndex = 95;
            this.label38.Text = "Estado:";
            // 
            // lblEstado
            // 
            this.lblEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(961, 310);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(147, 22);
            this.lblEstado.TabIndex = 94;
            this.lblEstado.Text = "en pausa";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(960, 262);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(78, 13);
            this.label37.TabIndex = 93;
            this.label37.Text = "Conexión SQL:";
            // 
            // lblSql
            // 
            this.lblSql.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSql.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSql.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSql.Location = new System.Drawing.Point(961, 275);
            this.lblSql.Name = "lblSql";
            this.lblSql.Size = new System.Drawing.Size(147, 22);
            this.lblSql.TabIndex = 92;
            this.lblSql.Text = "error";
            this.lblSql.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(960, 228);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(43, 13);
            this.label36.TabIndex = 91;
            this.label36.Text = "Control:";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(960, 194);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(71, 13);
            this.label35.TabIndex = 90;
            this.label35.Text = "Conexión PC:";
            // 
            // lblAutomatico
            // 
            this.lblAutomatico.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAutomatico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAutomatico.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutomatico.Location = new System.Drawing.Point(961, 241);
            this.lblAutomatico.Name = "lblAutomatico";
            this.lblAutomatico.Size = new System.Drawing.Size(146, 21);
            this.lblAutomatico.TabIndex = 89;
            this.lblAutomatico.Text = "manual";
            this.lblAutomatico.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOnLine
            // 
            this.lblOnLine.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblOnLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOnLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOnLine.Location = new System.Drawing.Point(961, 207);
            this.lblOnLine.Name = "lblOnLine";
            this.lblOnLine.Size = new System.Drawing.Size(147, 21);
            this.lblOnLine.TabIndex = 88;
            this.lblOnLine.Text = "offline";
            this.lblOnLine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalImporte
            // 
            this.lblTotalImporte.BackColor = System.Drawing.Color.Blue;
            this.lblTotalImporte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalImporte.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotalImporte.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalImporte.Location = new System.Drawing.Point(440, 263);
            this.lblTotalImporte.Name = "lblTotalImporte";
            this.lblTotalImporte.Size = new System.Drawing.Size(98, 26);
            this.lblTotalImporte.TabIndex = 87;
            this.lblTotalImporte.Text = "0";
            this.lblTotalImporte.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalPiezas
            // 
            this.lblTotalPiezas.BackColor = System.Drawing.Color.Blue;
            this.lblTotalPiezas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPiezas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPiezas.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotalPiezas.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalPiezas.Location = new System.Drawing.Point(327, 263);
            this.lblTotalPiezas.Name = "lblTotalPiezas";
            this.lblTotalPiezas.Size = new System.Drawing.Size(84, 26);
            this.lblTotalPiezas.TabIndex = 86;
            this.lblTotalPiezas.Text = "0";
            this.lblTotalPiezas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(250, 263);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(56, 24);
            this.label34.TabIndex = 85;
            this.label34.Text = "Total:";
            // 
            // lblImporte20
            // 
            this.lblImporte20.BackColor = System.Drawing.Color.Black;
            this.lblImporte20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte20.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte20.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte20.Location = new System.Drawing.Point(440, 230);
            this.lblImporte20.Name = "lblImporte20";
            this.lblImporte20.Size = new System.Drawing.Size(98, 21);
            this.lblImporte20.TabIndex = 84;
            this.lblImporte20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte50
            // 
            this.lblImporte50.BackColor = System.Drawing.Color.Black;
            this.lblImporte50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte50.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte50.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte50.Location = new System.Drawing.Point(440, 200);
            this.lblImporte50.Name = "lblImporte50";
            this.lblImporte50.Size = new System.Drawing.Size(98, 21);
            this.lblImporte50.TabIndex = 83;
            this.lblImporte50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte100
            // 
            this.lblImporte100.BackColor = System.Drawing.Color.Black;
            this.lblImporte100.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte100.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte100.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte100.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte100.Location = new System.Drawing.Point(440, 171);
            this.lblImporte100.Name = "lblImporte100";
            this.lblImporte100.Size = new System.Drawing.Size(98, 21);
            this.lblImporte100.TabIndex = 82;
            this.lblImporte100.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte200
            // 
            this.lblImporte200.BackColor = System.Drawing.Color.Black;
            this.lblImporte200.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte200.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte200.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte200.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte200.Location = new System.Drawing.Point(440, 141);
            this.lblImporte200.Name = "lblImporte200";
            this.lblImporte200.Size = new System.Drawing.Size(98, 21);
            this.lblImporte200.TabIndex = 81;
            this.lblImporte200.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte500
            // 
            this.lblImporte500.BackColor = System.Drawing.Color.Black;
            this.lblImporte500.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte500.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte500.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte500.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte500.Location = new System.Drawing.Point(440, 110);
            this.lblImporte500.Name = "lblImporte500";
            this.lblImporte500.Size = new System.Drawing.Size(98, 21);
            this.lblImporte500.TabIndex = 80;
            this.lblImporte500.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte1000
            // 
            this.lblImporte1000.BackColor = System.Drawing.Color.Black;
            this.lblImporte1000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte1000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte1000.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte1000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte1000.Location = new System.Drawing.Point(440, 80);
            this.lblImporte1000.Name = "lblImporte1000";
            this.lblImporte1000.Size = new System.Drawing.Size(98, 21);
            this.lblImporte1000.TabIndex = 79;
            this.lblImporte1000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImporte2000
            // 
            this.lblImporte2000.BackColor = System.Drawing.Color.Black;
            this.lblImporte2000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImporte2000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte2000.ForeColor = System.Drawing.Color.Yellow;
            this.lblImporte2000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporte2000.Location = new System.Drawing.Point(440, 50);
            this.lblImporte2000.Name = "lblImporte2000";
            this.lblImporte2000.Size = new System.Drawing.Size(98, 21);
            this.lblImporte2000.TabIndex = 78;
            this.lblImporte2000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas20
            // 
            this.lblPiezas20.BackColor = System.Drawing.Color.Black;
            this.lblPiezas20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas20.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas20.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas20.Location = new System.Drawing.Point(327, 230);
            this.lblPiezas20.Name = "lblPiezas20";
            this.lblPiezas20.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas20.TabIndex = 77;
            this.lblPiezas20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas50
            // 
            this.lblPiezas50.BackColor = System.Drawing.Color.Black;
            this.lblPiezas50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas50.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas50.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas50.Location = new System.Drawing.Point(327, 200);
            this.lblPiezas50.Name = "lblPiezas50";
            this.lblPiezas50.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas50.TabIndex = 76;
            this.lblPiezas50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas100
            // 
            this.lblPiezas100.BackColor = System.Drawing.Color.Black;
            this.lblPiezas100.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas100.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas100.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas100.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas100.Location = new System.Drawing.Point(327, 171);
            this.lblPiezas100.Name = "lblPiezas100";
            this.lblPiezas100.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas100.TabIndex = 75;
            this.lblPiezas100.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas200
            // 
            this.lblPiezas200.BackColor = System.Drawing.Color.Black;
            this.lblPiezas200.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas200.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas200.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas200.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas200.Location = new System.Drawing.Point(327, 141);
            this.lblPiezas200.Name = "lblPiezas200";
            this.lblPiezas200.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas200.TabIndex = 74;
            this.lblPiezas200.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas500
            // 
            this.lblPiezas500.BackColor = System.Drawing.Color.Black;
            this.lblPiezas500.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas500.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas500.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas500.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas500.Location = new System.Drawing.Point(327, 110);
            this.lblPiezas500.Name = "lblPiezas500";
            this.lblPiezas500.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas500.TabIndex = 73;
            this.lblPiezas500.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas1000
            // 
            this.lblPiezas1000.BackColor = System.Drawing.Color.Black;
            this.lblPiezas1000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas1000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas1000.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas1000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas1000.Location = new System.Drawing.Point(327, 80);
            this.lblPiezas1000.Name = "lblPiezas1000";
            this.lblPiezas1000.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas1000.TabIndex = 72;
            this.lblPiezas1000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPiezas2000
            // 
            this.lblPiezas2000.BackColor = System.Drawing.Color.Black;
            this.lblPiezas2000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPiezas2000.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPiezas2000.ForeColor = System.Drawing.Color.Yellow;
            this.lblPiezas2000.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPiezas2000.Location = new System.Drawing.Point(327, 50);
            this.lblPiezas2000.Name = "lblPiezas2000";
            this.lblPiezas2000.Size = new System.Drawing.Size(84, 21);
            this.lblPiezas2000.TabIndex = 71;
            this.lblPiezas2000.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label17.Location = new System.Drawing.Point(440, 18);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(98, 32);
            this.label17.TabIndex = 70;
            this.label17.Text = "Importe";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(327, 18);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(84, 32);
            this.label16.TabIndex = 69;
            this.label16.Text = "Piezas";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(226, 230);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(18, 20);
            this.label15.TabIndex = 68;
            this.label15.Text = "$";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(226, 200);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(18, 20);
            this.label14.TabIndex = 67;
            this.label14.Text = "$";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(226, 171);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(18, 20);
            this.label13.TabIndex = 66;
            this.label13.Text = "$";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(226, 139);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(18, 20);
            this.label12.TabIndex = 65;
            this.label12.Text = "$";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(226, 110);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(18, 20);
            this.label11.TabIndex = 64;
            this.label11.Text = "$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(226, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(18, 20);
            this.label10.TabIndex = 63;
            this.label10.Text = "$";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(226, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(18, 20);
            this.label9.TabIndex = 62;
            this.label9.Text = "$";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(272, 230);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 20);
            this.label8.TabIndex = 61;
            this.label8.Text = "20 -";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(272, 200);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 20);
            this.label7.TabIndex = 60;
            this.label7.Text = "50 - ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(263, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 20);
            this.label6.TabIndex = 59;
            this.label6.Text = "100 - ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(263, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 20);
            this.label5.TabIndex = 58;
            this.label5.Text = "200 - ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(263, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 20);
            this.label4.TabIndex = 57;
            this.label4.Text = "500 - ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(250, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 56;
            this.label3.Text = "1.000 -";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(250, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 55;
            this.label2.Text = "2.000 - ";
            // 
            // lblErrores
            // 
            this.lblErrores.AutoSize = true;
            this.lblErrores.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblErrores.Location = new System.Drawing.Point(9, 319);
            this.lblErrores.Name = "lblErrores";
            this.lblErrores.Size = new System.Drawing.Size(55, 13);
            this.lblErrores.TabIndex = 97;
            this.lblErrores.Text = "Mensajes:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(83, 263);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 98;
            this.button1.Text = "SendComand";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(7, 263);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 100;
            this.button3.Text = "Salir";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // rdb_HOPPER
            // 
            this.rdb_HOPPER.AutoSize = true;
            this.rdb_HOPPER.Location = new System.Drawing.Point(941, 40);
            this.rdb_HOPPER.Name = "rdb_HOPPER";
            this.rdb_HOPPER.Size = new System.Drawing.Size(70, 17);
            this.rdb_HOPPER.TabIndex = 101;
            this.rdb_HOPPER.Text = "HOPPER";
            this.rdb_HOPPER.UseVisualStyleBackColor = true;
            // 
            // rdb_REJECT
            // 
            this.rdb_REJECT.AutoSize = true;
            this.rdb_REJECT.Location = new System.Drawing.Point(941, 63);
            this.rdb_REJECT.Name = "rdb_REJECT";
            this.rdb_REJECT.Size = new System.Drawing.Size(66, 17);
            this.rdb_REJECT.TabIndex = 102;
            this.rdb_REJECT.Text = "REJECT";
            this.rdb_REJECT.UseVisualStyleBackColor = true;
            // 
            // rdb_STACKER
            // 
            this.rdb_STACKER.AutoSize = true;
            this.rdb_STACKER.Location = new System.Drawing.Point(941, 86);
            this.rdb_STACKER.Name = "rdb_STACKER";
            this.rdb_STACKER.Size = new System.Drawing.Size(75, 17);
            this.rdb_STACKER.TabIndex = 103;
            this.rdb_STACKER.Text = "STACKER";
            this.rdb_STACKER.UseVisualStyleBackColor = true;
            // 
            // rdb_DISCHARGING_FAILURE
            // 
            this.rdb_DISCHARGING_FAILURE.AutoSize = true;
            this.rdb_DISCHARGING_FAILURE.Location = new System.Drawing.Point(941, 109);
            this.rdb_DISCHARGING_FAILURE.Name = "rdb_DISCHARGING_FAILURE";
            this.rdb_DISCHARGING_FAILURE.Size = new System.Drawing.Size(151, 17);
            this.rdb_DISCHARGING_FAILURE.TabIndex = 104;
            this.rdb_DISCHARGING_FAILURE.Text = "DISCHARGING_FAILURE";
            this.rdb_DISCHARGING_FAILURE.UseVisualStyleBackColor = true;
            // 
            // rdb_REJECT_FULL
            // 
            this.rdb_REJECT_FULL.AutoSize = true;
            this.rdb_REJECT_FULL.Location = new System.Drawing.Point(941, 131);
            this.rdb_REJECT_FULL.Name = "rdb_REJECT_FULL";
            this.rdb_REJECT_FULL.Size = new System.Drawing.Size(98, 17);
            this.rdb_REJECT_FULL.TabIndex = 105;
            this.rdb_REJECT_FULL.Text = "REJECT_FULL";
            this.rdb_REJECT_FULL.UseVisualStyleBackColor = true;
            // 
            // rdb_STACKER_FULL
            // 
            this.rdb_STACKER_FULL.AutoSize = true;
            this.rdb_STACKER_FULL.Location = new System.Drawing.Point(941, 153);
            this.rdb_STACKER_FULL.Name = "rdb_STACKER_FULL";
            this.rdb_STACKER_FULL.Size = new System.Drawing.Size(107, 17);
            this.rdb_STACKER_FULL.TabIndex = 106;
            this.rdb_STACKER_FULL.Text = "STACKER_FULL";
            this.rdb_STACKER_FULL.UseVisualStyleBackColor = true;
            // 
            // rdb_JAMING_ERROR
            // 
            this.rdb_JAMING_ERROR.AutoSize = true;
            this.rdb_JAMING_ERROR.Location = new System.Drawing.Point(756, 175);
            this.rdb_JAMING_ERROR.Name = "rdb_JAMING_ERROR";
            this.rdb_JAMING_ERROR.Size = new System.Drawing.Size(110, 17);
            this.rdb_JAMING_ERROR.TabIndex = 107;
            this.rdb_JAMING_ERROR.Text = "JAMING_ERROR";
            this.rdb_JAMING_ERROR.UseVisualStyleBackColor = true;
            // 
            // rdb_COUNTING_ERROR
            // 
            this.rdb_COUNTING_ERROR.AutoSize = true;
            this.rdb_COUNTING_ERROR.Location = new System.Drawing.Point(756, 198);
            this.rdb_COUNTING_ERROR.Name = "rdb_COUNTING_ERROR";
            this.rdb_COUNTING_ERROR.Size = new System.Drawing.Size(127, 17);
            this.rdb_COUNTING_ERROR.TabIndex = 108;
            this.rdb_COUNTING_ERROR.Text = "COUNTING_ERROR";
            this.rdb_COUNTING_ERROR.UseVisualStyleBackColor = true;
            // 
            // rdb_ABNORMAL_DEVICE
            // 
            this.rdb_ABNORMAL_DEVICE.AutoSize = true;
            this.rdb_ABNORMAL_DEVICE.Location = new System.Drawing.Point(756, 222);
            this.rdb_ABNORMAL_DEVICE.Name = "rdb_ABNORMAL_DEVICE";
            this.rdb_ABNORMAL_DEVICE.Size = new System.Drawing.Size(130, 17);
            this.rdb_ABNORMAL_DEVICE.TabIndex = 109;
            this.rdb_ABNORMAL_DEVICE.Text = "ABNORMAL_DEVICE";
            this.rdb_ABNORMAL_DEVICE.UseVisualStyleBackColor = true;
            // 
            // rdb_ON_RESET
            // 
            this.rdb_ON_RESET.AutoSize = true;
            this.rdb_ON_RESET.Location = new System.Drawing.Point(756, 112);
            this.rdb_ON_RESET.Name = "rdb_ON_RESET";
            this.rdb_ON_RESET.Size = new System.Drawing.Size(83, 17);
            this.rdb_ON_RESET.TabIndex = 113;
            this.rdb_ON_RESET.Text = "ON_RESET";
            this.rdb_ON_RESET.UseVisualStyleBackColor = true;
            // 
            // rdb_COUNTING_START_REQUEST
            // 
            this.rdb_COUNTING_START_REQUEST.AutoSize = true;
            this.rdb_COUNTING_START_REQUEST.Location = new System.Drawing.Point(756, 89);
            this.rdb_COUNTING_START_REQUEST.Name = "rdb_COUNTING_START_REQUEST";
            this.rdb_COUNTING_START_REQUEST.Size = new System.Drawing.Size(182, 17);
            this.rdb_COUNTING_START_REQUEST.TabIndex = 112;
            this.rdb_COUNTING_START_REQUEST.Text = "COUNTING_START_REQUEST";
            this.rdb_COUNTING_START_REQUEST.UseVisualStyleBackColor = true;
            // 
            // rdb_COUNTING
            // 
            this.rdb_COUNTING.AutoSize = true;
            this.rdb_COUNTING.Location = new System.Drawing.Point(756, 66);
            this.rdb_COUNTING.Name = "rdb_COUNTING";
            this.rdb_COUNTING.Size = new System.Drawing.Size(82, 17);
            this.rdb_COUNTING.TabIndex = 111;
            this.rdb_COUNTING.Text = "COUNTING";
            this.rdb_COUNTING.UseVisualStyleBackColor = true;
            // 
            // rdb_WAITING
            // 
            this.rdb_WAITING.AutoSize = true;
            this.rdb_WAITING.Location = new System.Drawing.Point(756, 43);
            this.rdb_WAITING.Name = "rdb_WAITING";
            this.rdb_WAITING.Size = new System.Drawing.Size(72, 17);
            this.rdb_WAITING.TabIndex = 110;
            this.rdb_WAITING.Text = "WAITING";
            this.rdb_WAITING.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.Window;
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 21);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(192, 186);
            this.groupBox2.TabIndex = 114;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opciones:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(124, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "4 - Salir";
            this.label1.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(16, 62);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(125, 20);
            this.label18.TabIndex = 11;
            this.label18.Text = "2 - Recaudación";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(16, 32);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(95, 20);
            this.label19.TabIndex = 10;
            this.label19.Text = "1 - Depósito";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(16, 91);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(89, 20);
            this.label20.TabIndex = 14;
            this.label20.Text = "3 - Moneda";
            // 
            // txtOpcion
            // 
            this.txtOpcion.Location = new System.Drawing.Point(625, 305);
            this.txtOpcion.Name = "txtOpcion";
            this.txtOpcion.Size = new System.Drawing.Size(100, 20);
            this.txtOpcion.TabIndex = 115;
            this.txtOpcion.TextChanged += new System.EventHandler(this.txtOpcion_TextChanged);
            this.txtOpcion.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OpcionSeleccionada);
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(586, 263);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(126, 26);
            this.txtID.TabIndex = 116;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1124, 353);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.txtOpcion);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.rdb_ON_RESET);
            this.Controls.Add(this.rdb_COUNTING_START_REQUEST);
            this.Controls.Add(this.rdb_COUNTING);
            this.Controls.Add(this.rdb_WAITING);
            this.Controls.Add(this.rdb_ABNORMAL_DEVICE);
            this.Controls.Add(this.rdb_COUNTING_ERROR);
            this.Controls.Add(this.rdb_JAMING_ERROR);
            this.Controls.Add(this.rdb_STACKER_FULL);
            this.Controls.Add(this.rdb_REJECT_FULL);
            this.Controls.Add(this.rdb_DISCHARGING_FAILURE);
            this.Controls.Add(this.rdb_STACKER);
            this.Controls.Add(this.rdb_REJECT);
            this.Controls.Add(this.rdb_HOPPER);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblErrores);
            this.Controls.Add(this.btnGrabar);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.lblSql);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.lblAutomatico);
            this.Controls.Add(this.lblOnLine);
            this.Controls.Add(this.lblTotalImporte);
            this.Controls.Add(this.lblTotalPiezas);
            this.Controls.Add(this.label34);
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
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort comport;
        private System.Windows.Forms.Timer timerOption;
        private System.Windows.Forms.Button btnGrabar;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label lblSql;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lblAutomatico;
        private System.Windows.Forms.Label lblOnLine;
        private System.Windows.Forms.Label lblTotalImporte;
        private System.Windows.Forms.Label lblTotalPiezas;
        private System.Windows.Forms.Label label34;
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
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblErrores;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.RadioButton rdb_HOPPER;
        private System.Windows.Forms.RadioButton rdb_REJECT;
        private System.Windows.Forms.RadioButton rdb_STACKER;
        private System.Windows.Forms.RadioButton rdb_DISCHARGING_FAILURE;
        private System.Windows.Forms.RadioButton rdb_REJECT_FULL;
        private System.Windows.Forms.RadioButton rdb_STACKER_FULL;
        private System.Windows.Forms.RadioButton rdb_JAMING_ERROR;
        private System.Windows.Forms.RadioButton rdb_COUNTING_ERROR;
        private System.Windows.Forms.RadioButton rdb_ABNORMAL_DEVICE;
        private System.Windows.Forms.RadioButton rdb_ON_RESET;
        private System.Windows.Forms.RadioButton rdb_COUNTING_START_REQUEST;
        private System.Windows.Forms.RadioButton rdb_COUNTING;
        private System.Windows.Forms.RadioButton rdb_WAITING;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtOpcion;
        private System.Windows.Forms.TextBox txtID;
    }
}

