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
using System.IO;
using System.Net;
using System.Net.Mail;

namespace sms_rec
{
    public partial class Form1 : Form
    {
        public string ellenor;
        public bool sim900ATL = false;
        public bool sim900Akt = false;
        public bool sim900Komm = false;
        public bool smsek = false;
        public int tesztek = 0;
        public int smsSzamlal = 1;
        int eleje;
        int szamEl;
        int szamVe; 
        int idoEl;
        int idoVe;
        int szovEl;
        int szovVe;
        int tesztUz;
        string smssorszam;
        int smssorszamSzam;
        string szam = "";
        string ido = "";
        string szov = "";
        string sovhosszusagstr;
        //string szamHex;
        byte[] szamHex = null;

        public Form1()
        {
            InitializeComponent();
            getAvaviablePort();
            
        }

        void getAvaviablePort()
        {
            String[] ports = SerialPort.GetPortNames();
            comboPort.Items.AddRange(ports);

        }

        private void portNev_Click(object sender, EventArgs e)
        {
            
        }
        private void fajlKezeles()
        {
            FileStream fajlolv = new FileStream(@"c:\smsek\sorszam.sms", FileMode.Open);
            StreamReader olvaso = new StreamReader(fajlolv);
            smssorszam = olvaso.ReadLine();
            olvaso.Close();
            fajlolv.Close();
        }


        private void smsAdatok()
        {
            if (sim900ATL == true)
            {
                sim900ATL = false;
                
                int vansms = ellenor.IndexOf("READ");
                if(vansms > 0)
                {
                    idozSmsSz.Enabled = true;
                }
                else
                {
                    idozSmsSz.Enabled = false;
                    smsSzamlal = 1;
                }
                vansms = 0;
            }
            else
            {
                //eleje = ellenor.IndexOf("READ") + "READ".Length + 4;
                szamEl = ellenor.IndexOf("\",\"") + "\",\"".Length;
                szamVe = ellenor.IndexOf("\",\"\",\"");
                idoEl = ellenor.IndexOf("\",\"\",\"") + "\",\"\",\"".Length;
                idoVe = idoEl + 20;
                szovEl = szamVe + 29;
                szovVe = ellenor.IndexOf("OK");
                szam = "";
                ido = "";
                szov = "";
                string[] szamHexTom = new string[1024];
                string[] szovHexTom = new string[1024];
                
                if (szamEl >= 0 && szamVe >= 0 && idoEl >= 0 && idoVe >= 0 && szamEl >= 0 && szovVe >= 0)
                {

                if ((szamEl > 0 && szamEl < ellenor.Length) && (szamVe > 0 && szamVe < ellenor.Length))
                {
                    szam = ellenor.Substring(szamEl, szamVe - szamEl);
                    //szamHex = StringToByteArray(szam.ToUpper());
                    //szamHex = szam;
                    int strszam = 0;
                    for (int szh = 0; szh < szam.Length; szh += 4)
                    {
                        string szamresz = szam.Substring(szh, 4);
                        szamHexTom[strszam] = szamresz;
                        strszam++;
                    }
                    foreach (String hex in szamHexTom)
                    {
                        // Convert the number expressed in base-16 to an integer.
                        int value = Convert.ToInt32(hex, 16);
                        // Get the character corresponding to the integral value.
                        string stringValue = Char.ConvertFromUtf32(value);
                        char charValue = (char)value;
                        debugAbl.Text += charValue;
                    }

                    
                }
                if ((idoEl > 0 && idoEl < ellenor.Length) && (idoVe > 0 && idoVe < ellenor.Length))
                {
                    ido = ellenor.Substring(idoEl, idoVe - idoEl);
                }
                if ((szovEl > 0 && szovEl < ellenor.Length) && (szovVe > 0 && szovVe < ellenor.Length))
                {
                    szov = ellenor.Substring(szovEl, szovVe - szovEl - 4);

                    int strszov = 0;
                    int szovhosszusag = szov.Length;
                    sovhosszusagstr = szovhosszusag.ToString();
                   // debugAbl.Text += " << " + sovhosszusagstr + " >> < --- String text:\n" + ellenor.Length + ellenor + " szamEl:" + szamEl + " szamVe:" + szamVe + " szovEl:" + szovEl + " szovVe:" + szovVe + " szam:" + szam + " ido:" + ido + " szov:" + szov + " String text END:\n" + "smssorszam" + smssorszam;

                    for (int soh = 0; soh < szov.Length ; soh += 4)
                    {
                        string szovegresz = szov.Substring(soh, 4);
                        szovHexTom[strszov] = szovegresz;
                        strszov++;
                    }
                  foreach (String hex in szovHexTom)
                    {
                        // Convert the number expressed in base-16 to an integer.
                        int value = Convert.ToInt32(hex, 16);
                        // Get the character corresponding to the integral value.
                        string stringValue = Char.ConvertFromUtf32(value);
                        char charValue = (char)value;
                        debugAbl.Text += charValue;
                    }
  
                }
                //szam = System.Text.Encoding.Unicode.ToString(szamHex);
                //szam = System.Text.Encoding.BigEndianUnicode.GetString(szam);
                debugAbl.Text += " << " + sovhosszusagstr + " >> < --- String text:\n" + ellenor.Length + ellenor + " szamEl:" + szamEl + " szamVe:" + szamVe + " szovEl:" + szovEl + " szovVe:" + szovVe + " szam:" + szam + " ido:" + ido + " szov:" + szov + " String text END:\n" + "smssorszam" + smssorszam;

                    
                    
                    

                 
                    

                   /* for (int kk = 0; kk< strszam; kk++)
                    {
                        debugAbl.Text += szamHexTom[kk] + " - ";
                    }*/

                    //string hexValues = "0124";
                    //string[] hexValuesSplit = hexValues.Split(' ');
                    //debugAbl.Text = "";

     /*               */


                    fajlKezeles();
                }
            }

                
        }

     /*   private string StringToByteArray(string p)
        {
          //  throw new NotImplementedException();

            string hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }*/

            

        private void kuldGm_Click(object sender, EventArgs e)
        {
            try
            {
                if(serialPort1.IsOpen)
                {
                    serialPort1.WriteLine(kuldSzov.Text + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fogadosDob_Enter(object sender, EventArgs e)
        {

        }

        private void portNyit_Click(object sender, EventArgs e)
        {
            try
            {
                if(comboPort.Text==""||comboBaud.Text=="")
                {
                    fogadSzov.Text = "Végezz Porteállítást!";
                }
                else
                {
                    try
                    {
                        serialPort1.PortName = comboPort.Text;
                        serialPort1.BaudRate = Convert.ToInt32(comboBaud.Text);
                        serialPort1.Open();
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    progressBar1.Value = 100;
                    kuldSzov.Enabled = true;
                    kuldGm.Enabled = true;
                    portNyit.Enabled = false;
                    portZar.Enabled = true;
                    idozOlv.Enabled = true;
                }
            }
            catch(UnauthorizedAccessException)
            {
                fogadSzov.Text = "Unauthorized Access Exception";
            }

        }


        private void portZar_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            progressBar1.Value = 0;
            kuldSzov.Enabled = false;
            kuldGm.Enabled = false;
            portNyit.Enabled = true;
            portZar.Enabled = false;
            idozOlv.Enabled = false;
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
       //     string[] ports = SerialPort.GetPortNames();
       //     comboPort.Items.AddRange(ports);
            comboPort.SelectedIndex = 0;
            comboBaud.SelectedIndex = 0;
            portZar.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();
        }

        private void idozOlv_Tick(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    ellenor = serialPort1.ReadExisting();
                    fogadSzov.Text += ellenor;
                    tesztUz = ellenor.IndexOf("OK");
                    smsAdatok();
   
                    if (tesztUz >= 0)
                    {
                        smsTeszt.Text = "Kommunikáció renden";
                        tesztek = 0;
                        sim900Komm = true;
                    }
                    else
                    {
                        tesztek += 1;
                    }
                    if (tesztek >= 100)
                    {
                        smsTeszt.Text = "Nincs Válasza modultól";
                        sim900Komm = false;

                    }
                                     
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void atGmb_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.WriteLine("AT" + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                if (serialPort1.IsOpen)
                {
                    ellenor = serialPort1.ReadExisting();
                    fogadSzov.Text += ellenor;                    
                    int eleje = ellenor.IndexOf("CMGL") + "CMGL".Length;
                    int vege = ellenor.IndexOf("OK");
                    debugAbl.Text = "String text:\n" + ellenor + "eleje:" + eleje + " vege:" + vege + " String text END:\n";
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }

        private void smslistGmb_Click(object sender, EventArgs e)
        {
            
                try
                {
                    if (serialPort1.IsOpen)
                    {
                        serialPort1.WriteLine("AT+CMGL=\"ALL\"" + Environment.NewLine);
                        
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                try
                {
                    if (serialPort1.IsOpen)
                    {
                        
                        ellenor = serialPort1.ReadExisting();
                        fogadSzov.Text += ellenor;
                        

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(idozTeszt.Enabled == false)
            {
                smsKezelGmb.Text = "STOP";
                idozTeszt.Enabled = true;
                idozSms.Enabled = true;
            }
            else
            {
                smsKezelGmb.Text = "START";
                idozTeszt.Enabled = false;
                idozSms.Enabled = false;
            }

        }

        private void idozTeszt_Tick(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    //serialPort1.WriteLine("AT" + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void tesztEllenor()
        {

        }

        private void idozTesztOlv_Tick(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    //serialPort1.WriteLine("AT+CMGL=\"ALL\"" + Environment.NewLine);
                    //sim900ATL = true;
                    idozSmsSz.Enabled = true;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void idozSmsSz_Tick(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.WriteLine("AT+CMGR=" + smsSzamlal + Environment.NewLine);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            smsSzamlal += 1;
          //  sim900ATL = true;
            if (smsSzamlal == 11)
            {
                idozSmsSz.Enabled = false;
                smsSzamlal = 1;
            }
        }

        private void smsKuldGmb_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    //byte spac = (char)31;
                    //char spac = (char)31;
                    //char caRe = (char)13;
                    //char suBt = (char)26;
                    //char cayArray = new char[]{ spac , caRe };
                    //char suyArray = new char[] { spac , suBt };
                    //serialPort1.WriteLine("AT+CMGF=1" + Environment.NewLine);

                    serialPort1.Write("AT+CMGS=\"002B00330036003700300032003300320033003200310036\"" + char.ConvertFromUtf32(13));
//                    serialPort1.Write("AT+CMGS=\"+36702323216\"" + char.ConvertFromUtf32(13));
                    
                    //serialPort1.Write(13, 0, 1);
                    //serialPort1.WriteLine("tesztek SMS" + suBt);
                    //serialPort1.WriteLine(suyArray, 0, suyArray);
                    //serialPort1.WriteLine(13);
                    

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            timerSMSkuld.Enabled = true;
            /*VĂˇlasz SMS
          if (true == stV0.equals("BE")) {
            sen[3] = true;
            sim900.flush();
            ria = "Bekapcsolva";
            sim900.print("AT+CMGF=1\r\n");
            delay(500);
            sim900.print("AT+CMGS=\"+36703922273\"");
            sim900.write(13);
            delay(1000);
            sim900.print("Riasztas: ");
            sim900.print(ria);
            sim900.write(26);
            delay(5000);
         

        */
        }

        private void timerSMSkuld_Tick(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {

                    serialPort1.WriteLine("00C000C100C200C300C400C500C600C700C000D20200" + char.ConvertFromUtf32(26));
           
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            timerSMSkuld.Enabled = false;
        }

        private void strtohexGmb_Click(object sender, EventArgs e)
        {
            string forditas = szovTelszam.Text;
            char[] erkekek = forditas.ToCharArray();
            szovKuldszov.Text = "";
            //szovKuldszov.Text = forditas;
            foreach (char betu in erkekek)
            {
                int erktek = Convert.ToInt32(betu);
                string hexOutput = String.Format("{0:X}", erktek);
                
                switch(hexOutput.Length)
                {
                    case 1:
                        szovKuldszov.Text += "000";
                        break;
                    case 2:
                        szovKuldszov.Text += "00";
                        break;
                    case 3:
                        szovKuldszov.Text += "0";
                    break;
                }
                szovKuldszov.Text += hexOutput;

            }
            

        }

        private void fajlBeKuld_Click(object sender, EventArgs e)
        {

            string[] files = Directory.GetFiles(@"C:\smsek\ki\", "*.sms");

            string[] filePaths = Directory.GetFiles(@"c:\smsek\hiba\", "*.sms", SearchOption.AllDirectories);


            //szovKuldszov.Text += filePaths.ToString();
            //szovKuldszov.Text += files.ToString();
            //szovKuldszov.Text += files[0];
            //szovKuldszov.Text += files[1];
            //szovKuldszov.Text += files[2];
            //szovKuldszov.Text += files[3];
            szovKuldszov.Text += ":szam:";
            szovKuldszov.Text += files.Length;

           


        }

        private void emailSend_Click(object sender, EventArgs e)
        {


            var fromAddress = new MailAddress("borsosbalazs1979@gmail.com", "From Name");
            var toAddress = new MailAddress("hiba@adataim.eu", "To Name");
            const string fromPassword = "BBT3ster";
            const string subject = "test";
            const string body = "Hey now!!";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
               // Port = 25,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
                Timeout = 20000
            };
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
        /*
         * 
         * 
         *  FileStream fajlolv = new FileStream(@"c:\smsek\ki\sorszamki.sms", FileMode.Open);
            StreamReader olvaso = new StreamReader(fajlolv);
            string smsSorszamSt = olvaso.ReadLine();
            smssorszamSzam = Int32.Parse(smsSorszamSt);
            olvaso.Close();
            fajlolv.Close();
            
         * 
         * 
         * 
         * 
         * 
        FileStream fajlolv = new FileStream(@"c:\smsek\sorszam.sms", FileMode.Open);
            StreamReader olvaso = new StreamReader(fajlolv);
            string smsSorszamSt = olvaso.ReadLine();
            smssorszam = Int32.Parse(smsSorszamSt);
            olvaso.Close();
            fajlolv.Close();
            
            FileStream fajliro = new FileStream(@"c:\smsek\" + smsSorszamSt + ".sms", FileMode.Create);
            StreamWriter iro = new StreamWriter(fajliro, Encoding.UTF8);
            iro.WriteLine(szamKi);
            iro.WriteLine(ido);
            iro.WriteLine(szovKi);
            iro.Close();
            fajliro.Close();
            smssorszam += 1;
            
            FileStream fajliroszam = new FileStream(@"c:\smsek\sorszam.sms", FileMode.Create);
            StreamWriter iroszam = new StreamWriter(fajliroszam);
            iroszam.WriteLine(smssorszam);
            iroszam.Close();
            fajliroszam.Close();
        */


        /*
                public static ArrayList DirSearch(string sDir)
                {
                    try
                    {
                        foreach (string d in Directory.GetDirectories(sDir))
                        {
                            foreach (string f in Directory.GetFiles(d, "*.xml"))
                            {
                                string extension = Path.GetExtension(f);
                                if (extension != null && (extension.Equals(".xml")))
                                {
                                    fileList.Add(f);
                                }
                            }
                            DirSearch(d);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    return fileList;
                }
        */

        /*
        private void DirSearch(string sDir)
        {
            try
            {
                foreach (string d in Directory.GetDirectories(sDir))
                {
                    foreach (string f in Directory.GetFiles(d, txtFile.Text))
                    {
                        lstFilesFound.Items.Add(f);
                    }
                    DirSearch(d);
                }
            }
            catch (System.Exception excpt)
            {
                Console.WriteLine(excpt.Message);
            }
        }*/

        
    }
}
