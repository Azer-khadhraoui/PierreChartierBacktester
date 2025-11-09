using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using System.IO;

namespace PierreChartierBacktester
{
    public partial class Form1 : Form
    {
        // --- Éléments de l'interface ---
        private PictureBox pictureBoxBackground;
        private PictureBox pictureBoxPierre;
        private PictureBox pictureBoxBulle;
        private Label labelQuote;
        private PictureBox buttonBacktest;
        private PictureBox buttonOptimize;
        private PictureBox buttonMonteCarlo;
        private TextBox textBoxResults;

        // --- Variables pour l'animation du TEXTE ---
        private Timer _textAnimationTimer;
        private string[] _wordsToAnimate;
        private int _currentWordIndex = 0;
        private readonly string _fullQuote = "Hi I'm Pierre Chartier X2007 Head of Vol & Hybride";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // --- Configuration de la fenêtre ---
            this.Text = "Pierre Chartier Backtester";
            this.ClientSize = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            CreerInterfaceUtilisateur();
            DemarrerSequenceIntroduction();
        }

        private void CreerInterfaceUtilisateur()
        {
            // --- 1. Fond d'écran ---
            pictureBoxBackground = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.StretchImage };
            this.Controls.Add(pictureBoxBackground);

            // --- 2. Pierre Chartier (Conteneur principal) ---
            pictureBoxPierre = new PictureBox
            {
                Size = new Size(350, 350),
                Location = new Point(275, 150),
                SizeMode = PictureBoxSizeMode.Zoom,
            };
            this.Controls.Add(pictureBoxPierre);

            // --- 3. Bulle et Label (Enfants de Pierre) ---
            pictureBoxBulle = new PictureBox
            {
                Size = new Size(450, 120),
                Location = new Point(-50, -130),
                SizeMode = PictureBoxSizeMode.Zoom,
            };
            // On l'ajoute AUSSI à la form, puis on change son parent
            this.Controls.Add(pictureBoxBulle);
            pictureBoxBulle.Parent = pictureBoxPierre;

            labelQuote = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = false,
                Size = new Size(420, 90),
                Location = new Point(15, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };
            // On l'ajoute AUSSI à la form, puis on change son parent
            this.Controls.Add(labelQuote);
            labelQuote.Parent = pictureBoxBulle;

            // --- 4. Boutons Pixelisés ---
            buttonBacktest = CreatePixelButton("button_backtest.png", new Point(50, 550));
            buttonOptimize = CreatePixelButton("button_optimize.png", new Point(350, 550));
            buttonMonteCarlo = CreatePixelButton("button_montecarlo.png", new Point(650, 550));

            // --- 5. Écran de Résultats ---
            textBoxResults = new TextBox
            {
                Location = new Point(50, 50),
                Size = new Size(800, 80),
                Multiline = true,
                ReadOnly = true,
                Font = new Font("Consolas", 10, FontStyle.Bold),
                BackColor = Color.Black,
                ForeColor = Color.Lime,
                Text = "=== PIERRE CHARTIER BACKTESTER ===\n> System ready. Awaiting command..."
            };
            this.Controls.Add(textBoxResults);

            // --- L'ÉTAPE LA PLUS IMPORTANTE : FORCER L'ORDRE ---
            // On s'assure que le fond est tout en bas
            pictureBoxBackground.SendToBack();
            // On ramène tous les éléments interactifs au-dessus du fond
            textBoxResults.BringToFront();
            buttonBacktest.BringToFront();
            buttonOptimize.BringToFront();
            buttonMonteCarlo.BringToFront();
            // Et on s'assure que Pierre et sa bulle sont aussi au-dessus
            pictureBoxPierre.BringToFront();
            pictureBoxBulle.BringToFront();
            labelQuote.BringToFront();
        }

        private PictureBox CreatePixelButton(string imagePath, Point location)
        {
            var button = new PictureBox
            {
                Size = new Size(200, 60),
                Location = location,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            this.Controls.Add(button); // On s'assure que le bouton est ajouté à la form principale
                                       // La logique de clic sera ajoutée plus tard
            return button;
        }

        private void DemarrerSequenceIntroduction()
        {
            try
            {
                // Charger les images principales
                pictureBoxBackground.Image = Image.FromFile("background.png");
                pictureBoxPierre.Image = Image.FromFile("pierre_chartier.png");
                pictureBoxBulle.Image = Image.FromFile("bulle_vide.png");

                // Préparer l'animation du texte
                _wordsToAnimate = _fullQuote.Split(' ');
                _currentWordIndex = 0;
                labelQuote.Text = ""; // S'assurer que le label est vide

                // Lancer le timer pour l'animation
                _textAnimationTimer = new Timer { Interval = 400 }; // Un mot toutes les 400ms
                _textAnimationTimer.Tick += AnimateText_Tick;
                _textAnimationTimer.Start();
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"Erreur de chargement d'image : {ex.FileName}\nAssurez-vous que toutes les images sont dans le dossier bin\\Debug.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- La logique de l'animation du texte ---
        private void AnimateText_Tick(object sender, EventArgs e)
        {
            if (_currentWordIndex < _wordsToAnimate.Length)
            {
                // Ajoute le mot suivant au label
                labelQuote.Text += _wordsToAnimate[_currentWordIndex] + " ";
                _currentWordIndex++;
            }
            else
            {
                // L'animation est terminée, on arrête le timer
                _textAnimationTimer.Stop();
            }
        }
    }
}