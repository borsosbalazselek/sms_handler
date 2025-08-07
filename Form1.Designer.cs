namespace sms_rec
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
            this.comboPort = new System.Windows.Forms.ComboBox();
            this.comboBaud = new System.Windows.Forms.ComboBox();
            this.portNev = new System.Windows.Forms.Label();
            this.baudRate = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.kuldesDob = new System.Windows.Forms.GroupBox();
            this.kuldGm = new System.Windows.Forms.Button();
            this.kuldSzov = new System.Windows.Forms.TextBox();
            this.fogadosDob = new System.Windows.Forms.GroupBox();
            this.fogadSzov = new System.Windows.Forms.TextBox();
            this.portNyit = new System.Windows.Forms.Button();
            this.portZar = new System.Windows.Forms.Button();
            this.statusz = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.idozOlv = new System.Windows.Forms.Timer(this.components);
            this.debugAbl = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.fajlBeKuld = new System.Windows.Forms.Button();
            this.strtohexGmb = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.szovKuldszov = new System.Windows.Forms.TextBox();
            this.szovTelszam = new System.Windows.Forms.TextBox();
            this.smsTeszt = new System.Windows.Forms.TextBox();
            this.smsKezelGmb = new System.Windows.Forms.Button();
            this.smsKuldGmb = new System.Windows.Forms.Button();
            this.smslistGmb = new System.Windows.Forms.Button();
            this.atGmb = new System.Windows.Forms.Button();
            this.idozTeszt = new System.Windows.Forms.Timer(this.components);
            this.idozSms = new System.Windows.Forms.Timer(this.components);
            this.idozSmsSz = new System.Windows.Forms.Timer(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.timerSMSkuld = new System.Windows.Forms.Timer(this.components);
            this.emailSend = new System.Windows.Forms.Button();
            this.kuldesDob.SuspendLayout();
            this.fogadosDob.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboPort
            // 
            this.comboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPort.FormattingEnabled = true;
            this.comboPort.Location = new System.Drawing.Point(67, 17);
            this.comboPort.Name = "comboPort";
            this.comboPort.Size = new System.Drawing.Size(82, 21);
            this.comboPort.TabIndex = 0;
            // 
            // comboBaud
            // 
            this.comboBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBaud.FormattingEnabled = true;
            this.comboBaud.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.comboBaud.Location = new System.Drawing.Point(67, 44);
            this.comboBaud.Name = "comboBaud";
            this.comboBaud.Size = new System.Drawing.Size(82, 21);
            this.comboBaud.TabIndex = 1;
            // 
            // portNev
            // 
            this.portNev.AutoSize = true;
            this.portNev.Location = new System.Drawing.Point(12, 20);
            this.portNev.Name = "portNev";
            this.portNev.Size = new System.Drawing.Size(52, 13);
            this.portNev.TabIndex = 2;
            this.portNev.Text = "Port Név:";
            this.portNev.Click += new System.EventHandler(this.portNev_Click);
            // 
            // baudRate
            // 
            this.baudRate.AutoSize = true;
            this.baudRate.Location = new System.Drawing.Point(22, 47);
            this.baudRate.Name = "baudRate";
            this.baudRate.Size = new System.Drawing.Size(35, 13);
            this.baudRate.TabIndex = 3;
            this.baudRate.Text = "Baud:";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(286, 38);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(48, 23);
            this.progressBar1.TabIndex = 4;
            // 
            // kuldesDob
            // 
            this.kuldesDob.Controls.Add(this.kuldGm);
            this.kuldesDob.Controls.Add(this.kuldSzov);
            this.kuldesDob.Location = new System.Drawing.Point(5, 81);
            this.kuldesDob.Name = "kuldesDob";
            this.kuldesDob.Size = new System.Drawing.Size(462, 55);
            this.kuldesDob.TabIndex = 5;
            this.kuldesDob.TabStop = false;
            this.kuldesDob.Text = "Kűldés";
            // 
            // kuldGm
            // 
            this.kuldGm.Enabled = false;
            this.kuldGm.Location = new System.Drawing.Point(404, 19);
            this.kuldGm.Name = "kuldGm";
            this.kuldGm.Size = new System.Drawing.Size(52, 22);
            this.kuldGm.TabIndex = 1;
            this.kuldGm.Text = "Küld";
            this.kuldGm.UseVisualStyleBackColor = true;
            this.kuldGm.Click += new System.EventHandler(this.kuldGm_Click);
            // 
            // kuldSzov
            // 
            this.kuldSzov.Enabled = false;
            this.kuldSzov.Location = new System.Drawing.Point(7, 19);
            this.kuldSzov.Multiline = true;
            this.kuldSzov.Name = "kuldSzov";
            this.kuldSzov.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.kuldSzov.Size = new System.Drawing.Size(391, 22);
            this.kuldSzov.TabIndex = 0;
            // 
            // fogadosDob
            // 
            this.fogadosDob.Controls.Add(this.fogadSzov);
            this.fogadosDob.Location = new System.Drawing.Point(5, 142);
            this.fogadosDob.Name = "fogadosDob";
            this.fogadosDob.Size = new System.Drawing.Size(462, 425);
            this.fogadosDob.TabIndex = 5;
            this.fogadosDob.TabStop = false;
            this.fogadosDob.Text = "Fogadás";
            this.fogadosDob.Enter += new System.EventHandler(this.fogadosDob_Enter);
            // 
            // fogadSzov
            // 
            this.fogadSzov.Location = new System.Drawing.Point(6, 19);
            this.fogadSzov.Multiline = true;
            this.fogadSzov.Name = "fogadSzov";
            this.fogadSzov.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.fogadSzov.Size = new System.Drawing.Size(446, 400);
            this.fogadSzov.TabIndex = 0;
            // 
            // portNyit
            // 
            this.portNyit.Location = new System.Drawing.Point(174, 17);
            this.portNyit.Name = "portNyit";
            this.portNyit.Size = new System.Drawing.Size(81, 21);
            this.portNyit.TabIndex = 6;
            this.portNyit.Text = "Port Nyit";
            this.portNyit.UseVisualStyleBackColor = true;
            this.portNyit.Click += new System.EventHandler(this.portNyit_Click);
            // 
            // portZar
            // 
            this.portZar.Enabled = false;
            this.portZar.Location = new System.Drawing.Point(174, 44);
            this.portZar.Name = "portZar";
            this.portZar.Size = new System.Drawing.Size(81, 21);
            this.portZar.TabIndex = 6;
            this.portZar.Text = "Port Zár";
            this.portZar.UseVisualStyleBackColor = true;
            this.portZar.Click += new System.EventHandler(this.portZar_Click);
            // 
            // statusz
            // 
            this.statusz.AutoSize = true;
            this.statusz.Location = new System.Drawing.Point(289, 19);
            this.statusz.Name = "statusz";
            this.statusz.Size = new System.Drawing.Size(42, 13);
            this.statusz.TabIndex = 7;
            this.statusz.Text = "Státusz";
            // 
            // idozOlv
            // 
            this.idozOlv.Enabled = true;
            this.idozOlv.Interval = 1500;
            this.idozOlv.Tick += new System.EventHandler(this.idozOlv_Tick);
            // 
            // debugAbl
            // 
            this.debugAbl.Location = new System.Drawing.Point(6, 213);
            this.debugAbl.Multiline = true;
            this.debugAbl.Name = "debugAbl";
            this.debugAbl.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugAbl.Size = new System.Drawing.Size(454, 329);
            this.debugAbl.TabIndex = 8;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.emailSend);
            this.groupBox1.Controls.Add(this.fajlBeKuld);
            this.groupBox1.Controls.Add(this.strtohexGmb);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.szovKuldszov);
            this.groupBox1.Controls.Add(this.szovTelszam);
            this.groupBox1.Controls.Add(this.smsTeszt);
            this.groupBox1.Controls.Add(this.smsKezelGmb);
            this.groupBox1.Controls.Add(this.smsKuldGmb);
            this.groupBox1.Controls.Add(this.smslistGmb);
            this.groupBox1.Controls.Add(this.atGmb);
            this.groupBox1.Controls.Add(this.debugAbl);
            this.groupBox1.Location = new System.Drawing.Point(473, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(466, 548);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SMS kezelés";
            // 
            // fajlBeKuld
            // 
            this.fajlBeKuld.Location = new System.Drawing.Point(385, 105);
            this.fajlBeKuld.Name = "fajlBeKuld";
            this.fajlBeKuld.Size = new System.Drawing.Size(75, 23);
            this.fajlBeKuld.TabIndex = 19;
            this.fajlBeKuld.Text = "Fájl Beolvas";
            this.fajlBeKuld.UseVisualStyleBackColor = true;
            this.fajlBeKuld.Click += new System.EventHandler(this.fajlBeKuld_Click);
            // 
            // strtohexGmb
            // 
            this.strtohexGmb.Location = new System.Drawing.Point(385, 134);
            this.strtohexGmb.Name = "strtohexGmb";
            this.strtohexGmb.Size = new System.Drawing.Size(75, 23);
            this.strtohexGmb.TabIndex = 18;
            this.strtohexGmb.Text = "str->hex";
            this.strtohexGmb.UseVisualStyleBackColor = true;
            this.strtohexGmb.Click += new System.EventHandler(this.strtohexGmb_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Küldendő szöveg:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Telefonszám:";
            // 
            // szovKuldszov
            // 
            this.szovKuldszov.Location = new System.Drawing.Point(7, 143);
            this.szovKuldszov.Multiline = true;
            this.szovKuldszov.Name = "szovKuldszov";
            this.szovKuldszov.Size = new System.Drawing.Size(275, 64);
            this.szovKuldszov.TabIndex = 15;
            // 
            // szovTelszam
            // 
            this.szovTelszam.Location = new System.Drawing.Point(7, 97);
            this.szovTelszam.Name = "szovTelszam";
            this.szovTelszam.Size = new System.Drawing.Size(275, 20);
            this.szovTelszam.TabIndex = 14;
            // 
            // smsTeszt
            // 
            this.smsTeszt.Location = new System.Drawing.Point(115, 20);
            this.smsTeszt.Multiline = true;
            this.smsTeszt.Name = "smsTeszt";
            this.smsTeszt.Size = new System.Drawing.Size(248, 33);
            this.smsTeszt.TabIndex = 13;
            // 
            // smsKezelGmb
            // 
            this.smsKezelGmb.Location = new System.Drawing.Point(6, 19);
            this.smsKezelGmb.Name = "smsKezelGmb";
            this.smsKezelGmb.Size = new System.Drawing.Size(92, 34);
            this.smsKezelGmb.TabIndex = 12;
            this.smsKezelGmb.Text = "START";
            this.smsKezelGmb.UseVisualStyleBackColor = true;
            this.smsKezelGmb.Click += new System.EventHandler(this.button1_Click);
            // 
            // smsKuldGmb
            // 
            this.smsKuldGmb.Location = new System.Drawing.Point(385, 77);
            this.smsKuldGmb.Name = "smsKuldGmb";
            this.smsKuldGmb.Size = new System.Drawing.Size(75, 23);
            this.smsKuldGmb.TabIndex = 11;
            this.smsKuldGmb.Text = "SMS küld";
            this.smsKuldGmb.UseVisualStyleBackColor = true;
            this.smsKuldGmb.Click += new System.EventHandler(this.smsKuldGmb_Click);
            // 
            // smslistGmb
            // 
            this.smslistGmb.Location = new System.Drawing.Point(385, 48);
            this.smslistGmb.Name = "smslistGmb";
            this.smslistGmb.Size = new System.Drawing.Size(75, 23);
            this.smslistGmb.TabIndex = 10;
            this.smslistGmb.Text = "SMSek";
            this.smslistGmb.UseVisualStyleBackColor = true;
            this.smslistGmb.Click += new System.EventHandler(this.smslistGmb_Click);
            // 
            // atGmb
            // 
            this.atGmb.Location = new System.Drawing.Point(385, 19);
            this.atGmb.Name = "atGmb";
            this.atGmb.Size = new System.Drawing.Size(75, 23);
            this.atGmb.TabIndex = 9;
            this.atGmb.Text = "AT teszt";
            this.atGmb.UseVisualStyleBackColor = true;
            this.atGmb.Click += new System.EventHandler(this.atGmb_Click);
            // 
            // idozTeszt
            // 
            this.idozTeszt.Interval = 6000;
            this.idozTeszt.Tick += new System.EventHandler(this.idozTeszt_Tick);
            // 
            // idozSms
            // 
            this.idozSms.Interval = 30000;
            this.idozSms.Tick += new System.EventHandler(this.idozTesztOlv_Tick);
            // 
            // idozSmsSz
            // 
            this.idozSmsSz.Interval = 2000;
            this.idozSmsSz.Tick += new System.EventHandler(this.idozSmsSz_Tick);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // timerSMSkuld
            // 
            this.timerSMSkuld.Interval = 1000;
            this.timerSMSkuld.Tick += new System.EventHandler(this.timerSMSkuld_Tick);
            // 
            // emailSend
            // 
            this.emailSend.Location = new System.Drawing.Point(304, 77);
            this.emailSend.Name = "emailSend";
            this.emailSend.Size = new System.Drawing.Size(75, 23);
            this.emailSend.TabIndex = 20;
            this.emailSend.Text = "E-mail";
            this.emailSend.UseVisualStyleBackColor = true;
            this.emailSend.Click += new System.EventHandler(this.emailSend_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(951, 579);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusz);
            this.Controls.Add(this.portZar);
            this.Controls.Add(this.fogadosDob);
            this.Controls.Add(this.portNyit);
            this.Controls.Add(this.kuldesDob);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.baudRate);
            this.Controls.Add(this.portNev);
            this.Controls.Add(this.comboBaud);
            this.Controls.Add(this.comboPort);
            this.Name = "Form1";
            this.Text = "Szériál Monitor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.kuldesDob.ResumeLayout(false);
            this.kuldesDob.PerformLayout();
            this.fogadosDob.ResumeLayout(false);
            this.fogadosDob.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboPort;
        private System.Windows.Forms.ComboBox comboBaud;
        private System.Windows.Forms.Label portNev;
        private System.Windows.Forms.Label baudRate;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.GroupBox kuldesDob;
        private System.Windows.Forms.Button kuldGm;
        private System.Windows.Forms.TextBox kuldSzov;
        private System.Windows.Forms.GroupBox fogadosDob;
        private System.Windows.Forms.TextBox fogadSzov;
        private System.Windows.Forms.Button portNyit;
        private System.Windows.Forms.Button portZar;
        private System.Windows.Forms.Label statusz;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Timer idozOlv;
        private System.Windows.Forms.TextBox debugAbl;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button smsKuldGmb;
        private System.Windows.Forms.Button smslistGmb;
        private System.Windows.Forms.Button atGmb;
        private System.Windows.Forms.Button smsKezelGmb;
        private System.Windows.Forms.Timer idozTeszt;
        private System.Windows.Forms.TextBox smsTeszt;
        private System.Windows.Forms.Timer idozSms;
        private System.Windows.Forms.Timer idozSmsSz;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox szovKuldszov;
        private System.Windows.Forms.TextBox szovTelszam;
        private System.Windows.Forms.Timer timerSMSkuld;
        private System.Windows.Forms.Button strtohexGmb;
        private System.Windows.Forms.Button fajlBeKuld;
        private System.Windows.Forms.Button emailSend;
    }
}

