using System;
using System.Drawing;
using System.Speech.Recognition; 
using System.Windows.Forms;


namespace NTP_SpeechToText
{
    public partial class Form1 : Form
    {
        
        private SpeechRecognitionEngine recEngine;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                
                var culture = new System.Globalization.CultureInfo("en-US");
                recEngine = new SpeechRecognitionEngine(culture);

                
                Grammar dictationGrammar = new DictationGrammar();
                recEngine.LoadGrammar(dictationGrammar);

                
                recEngine.SetInputToDefaultAudioDevice();

                
                recEngine.SpeechRecognized += recEngine_SpeechRecognized;

               
                lblDurum.Text = "Hazır. 'Başlat'a bas.";
                btnDurdur.Enabled = false;
                txtSonuc.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading speech engine: " + ex.Message +
                    "\n\nEnsure 'en-US' speech pack is installed.");
                btnBaslat.Enabled = false;
                btnDurdur.Enabled = false;
            }
        }

    
        private void recEngine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
           
            this.Invoke((MethodInvoker)delegate
            {
                txtSonuc.Text += e.Result.Text + " ";
                lblDurum.Text = "Speech detected...";
            });
        }

      
        public void btnBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                recEngine.RecognizeAsync(RecognizeMode.Multiple);
                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
                lblDurum.Text = "Dinliyor... Lütfen konuşunuz";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting recognition: " + ex.Message);
            }
        }

        
        public void btnDurdur_Click(object sender, EventArgs e)
        {
            if (recEngine != null)
            {
                recEngine.RecognizeAsyncStop();
            }
            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
            lblDurum.Text = "Durduruldu ve Hazır.";
        }

        
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (recEngine != null)
            {
                recEngine.RecognizeAsyncStop();
                recEngine.Dispose();
            }
        }

        private void lblDurum_Click(object sender, EventArgs e)
        {

        }
    }
}