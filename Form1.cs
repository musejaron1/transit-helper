using System;
using System.Drawing;
using System.Windows.Forms;

namespace StationDashboardUtility
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show Language Selection Dialog First
            using (LanguageSelectorForm langForm = new LanguageSelectorForm())
            {
                if (langForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new MainForm(langForm.SelectedLanguage));
                }
            }
        }
    }

    // --- LANGUAGE SELECTOR DIALOG ---
    public class LanguageSelectorForm : Form
    {
        public string SelectedLanguage { get; private set; }

        private Button btnFrench;
        private Button btnEnglish;
        private Label lblTitle;

        public LanguageSelectorForm()
        {
            SelectedLanguage = "FR"; // Safe initialization for C# 4.0

            this.Text = "SNCF Station Hub - Select Language";
            this.Size = new Size(380, 220);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(218, 230, 242); // Aero Glass Blue Tint
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            lblTitle = new Label();
            lblTitle.Text = "Choisissez votre langue / Choose language:";
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 50, 70);
            lblTitle.Location = new Point(30, 30);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // French Button
            btnFrench = new Button();
            btnFrench.Text = "Français";
            btnFrench.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFrench.Location = new Point(30, 85);
            btnFrench.Size = new Size(140, 45);
            btnFrench.FlatStyle = FlatStyle.System;
            btnFrench.Click += new EventHandler(btnFrench_Click);
            this.Controls.Add(btnFrench);

            // English Button
            btnEnglish = new Button();
            btnEnglish.Text = "English";
            btnEnglish.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEnglish.Location = new Point(190, 85);
            btnEnglish.Size = new Size(140, 45);
            btnEnglish.FlatStyle = FlatStyle.System;
            btnEnglish.Click += new EventHandler(btnEnglish_Click);
            this.Controls.Add(btnEnglish);
        }

        private void btnFrench_Click(object sender, EventArgs e)
        {
            SelectedLanguage = "FR";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnEnglish_Click(object sender, EventArgs e)
        {
            SelectedLanguage = "EN";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // --- MAIN SNCF TRANSIT BOARD ---
    public partial class MainForm : Form
    {
        private Panel panelDepartures;
        private Panel panelArrivals;
        private Label lblClock;
        private ListBox lstDepartures;
        private ListBox lstArrivals;
        private Button btnAddSample;
        private Timer liveTimer;
        private string currentLang;

        public MainForm(string lang)
        {
            currentLang = lang;
            InitializeComponentCustom();
        }

        private void InitializeComponentCustom()
        {
            this.Text = currentLang == "FR" ? "SNCF - Tableau de Bord" : "SNCF - Station Operations Hub";
            this.Size = new Size(840, 530);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(218, 230, 242); // Aero Glass Tint
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            lblClock = new Label();
            lblClock.Text = "--:--";
            lblClock.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(30, 50, 70);
            lblClock.Location = new Point(735, 12);
            lblClock.AutoSize = true;
            this.Controls.Add(lblClock);

            // --- DÉPARTS (Blue Board) ---
            panelDepartures = new Panel();
            panelDepartures.Location = new Point(15, 45);
            panelDepartures.Size = new Size(395, 410);
            panelDepartures.BackColor = Color.FromArgb(0, 51, 153);
            this.Controls.Add(panelDepartures);

            Label lblDepTitle = new Label();
            lblDepTitle.Text = currentLang == "FR" ? "Départs" : "Departures";
            lblDepTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDepTitle.ForeColor = Color.White;
            lblDepTitle.Location = new Point(10, 10);
            lblDepTitle.AutoSize = true;
            panelDepartures.Controls.Add(lblDepTitle);

            lstDepartures = new ListBox();
            lstDepartures.Location = new Point(10, 38);
            lstDepartures.Size = new Size(375, 355);
            lstDepartures.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lstDepartures.BackColor = Color.FromArgb(0, 41, 133);
            lstDepartures.ForeColor = Color.White;
            panelDepartures.Controls.Add(lstDepartures);

            // --- ARRIVÉES (Green Board) ---
            panelArrivals = new Panel();
            panelArrivals.Location = new Point(425, 45);
            panelArrivals.Size = new Size(395, 410);
            panelArrivals.BackColor = Color.FromArgb(0, 128, 64);
            this.Controls.Add(panelArrivals);

            Label lblArrTitle = new Label();
            lblArrTitle.Text = currentLang == "FR" ? "Arrivées Grandes Lignes" : "Mainline Arrivals";
            lblArrTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblArrTitle.ForeColor = Color.White;
            lblArrTitle.Location = new Point(10, 10);
            lblArrTitle.AutoSize = true;
            panelArrivals.Controls.Add(lblArrTitle);

            lstArrivals = new ListBox();
            lstArrivals.Location = new Point(10, 38);
            lstArrivals.Size = new Size(375, 355);
            lstArrivals.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lstArrivals.BackColor = Color.FromArgb(0, 110, 55);
            lstArrivals.ForeColor = Color.White;
            panelArrivals.Controls.Add(lstArrivals);

            // Action Button
            btnAddSample = new Button();
            btnAddSample.Text = currentLang == "FR" ? "Ajouter un train" : "Test Board Entry";
            btnAddSample.Location = new Point(15, 465);
            btnAddSample.Size = new Size(150, 28);
            btnAddSample.FlatStyle = FlatStyle.System;
            btnAddSample.Click += new EventHandler(btnAddSample_Click);
            this.Controls.Add(btnAddSample);

            liveTimer = new Timer();
            liveTimer.Interval = 1000;
            liveTimer.Tick += new EventHandler(liveTimer_Tick);
            liveTimer.Start();
        }

        private void liveTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm");
        }

        private void btnAddSample_Click(object sender, EventArgs e)
        {
            lstDepartures.Items.Add("TGV 0000   15:00   Exemple / Sample       6");
        }
    }
}
  
   

