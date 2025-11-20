using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using System.IO;
using System.Data;
using System.Data.OleDb;

namespace PierreChartierBacktester
{
    public partial class Form1 : Form
    {
        // --- Menu principal ---
        private PictureBox _menuBackground;
    // Boutons en version texte
    private Label _lblStart;
    private Label _lblAbout;
    private Label _lblQuit;

        // Images du menu
    private Image _imgMenuBackground;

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

        // --- Variables pour l'animation Welcome ---
        private Timer _welcomeTextTimer;
        private Label _welcomeLabel;
        private int _welcomeCharIndex = 0;
        private readonly string _welcomeText = "Welcome, \n\n It's Pierre Chartier, X2007.\n\nHead of trading Vol & Hybrids !";

        // --- Variables pour l'animation Strategy ---
        private Timer _strategyTextTimer;
        private Label _strategyLabel;
        private int _strategyCharIndex = 0;
        private readonly string _strategyText = "Lay out your strategy.\n\nEvery second counts.";
        private Label _lblBackFromWelcome;
        private Label _lblBackFromStrategy;

        // --- Variables pour l'animation Market ---
        private Timer _marketTextTimer;
        private Label _marketLabel;
        private int _marketCharIndex = 0;
        private readonly string _marketText = "Which market will you be\n\ntrading in?";
        private Label _lblBackFromMarket;

        // --- Variables pour la page Commodities ---
        private Label _lblBackFromCommodities;
        private FlowLayoutPanel _commoditiesPanel;
        private Timer _commoditiesTextTimer;
        private Label _commoditiesLabel;
        private int _commoditiesCharIndex = 0;
        private readonly string _commoditiesText = "Choose one commodity\n\nto trade.";

        // --- Variables pour la page Indices ---
        private Label _lblBackFromIndices;
        private FlowLayoutPanel _indicesPanel;
        private Timer _indicesTextTimer;
        private Label _indicesLabel;
        private int _indicesCharIndex = 0;
        private readonly string _indicesText = "Choose wisely.\n\nYour future starts here.";

        // --- Variables pour la page Stocks ---
        private Label _lblBackFromStocks;
        private FlowLayoutPanel _stocksPanel;
        private Timer _stocksTextTimer;
        private Label _stocksLabel;
        private int _stocksCharIndex = 0;
        private readonly string _stocksText = "Pick your champion.\n\nMake it count.";

        // --- Variables pour la page About ---
        private int _aboutSlideIndex;
        private Label _aboutTextLabel;

        // Sets pour regrouper (éviter duplication catégorie/secteur dans les items)
        private System.Collections.Generic.HashSet<string> _commodityHeaders = new System.Collections.Generic.HashSet<string>();
        private System.Collections.Generic.HashSet<string> _stockHeaders = new System.Collections.Generic.HashSet<string>();

        // Variables pour la sélection
        private string _selectedStrategy = "";
        private System.Collections.Generic.List<string> _selectedAssets = new System.Collections.Generic.List<string>();
        private int _maxSelections = 1;

        // Variables pour la page Period
        private Timer _periodTextTimer;
        private Label _periodLabel;
        private int _periodCharIndex = 0;
        private readonly string _periodText = "How far back\n\nshould we look?";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // --- Configuration de la fenêtre ---
            this.Text = "Pierre Chartier Backtester";
            this.ClientSize = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Démarre sur le menu principal
            CreerMenuPrincipal();
        }

        // =====================
        // MENU PRINCIPAL
        // =====================
        private void CreerMenuPrincipal()
        {
            // Chargement des images (attendues dans le dossier d'exécution, p.ex. bin/Debug)
            _imgMenuBackground = ChargerImage("menubackground.png");

            // Essayer aussi les variantes de casse PascalCase (au cas où)
            if (_imgMenuBackground == null) _imgMenuBackground = ChargerImage("MenuBackground.png");

            // On n'utilise plus d'images pour Start/About/Quit: seul le fond est requis
            bool hasBackground = _imgMenuBackground != null;

            if (hasBackground)
            {
                _menuBackground = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = _imgMenuBackground
                };
                this.Controls.Add(_menuBackground);
                // Crée des labels de menu (texte)
                _lblStart = CreerMenuLabel("Start Game", 10); // plus petit
                _lblAbout = CreerMenuLabel("About", 5);
                _lblQuit = CreerMenuLabel("Quit", 5);

                // Clics labels
                _lblStart.Click += (s, e) => LancerApplication();
                _lblAbout.Click += (s, e) => AfficherAbout();
                _lblQuit.Click += (s, e) => this.Close();

                // Ajout et parentage pour la transparence
                this.Controls.Add(_lblStart);
                this.Controls.Add(_lblAbout);
                this.Controls.Add(_lblQuit);
                _lblStart.Parent = _menuBackground;
                _lblAbout.Parent = _menuBackground;
                _lblQuit.Parent = _menuBackground;

                // Effet hover couleur/typo
                var hoverColor = Color.Gold;
                AttacherHoverFontZoom(_lblStart, 28f, 32f, hoverColor);
                AttacherHoverFontZoom(_lblAbout, 26f, 30f, hoverColor);
                AttacherHoverFontZoom(_lblQuit, 26f, 30f, hoverColor);

                // Ajouter les labels au PictureBox pour la transparence
                _menuBackground.Controls.Add(_lblStart);
                _menuBackground.Controls.Add(_lblAbout);
                _menuBackground.Controls.Add(_lblQuit);

                _menuBackground.SendToBack();
                _lblStart.BringToFront();
                _lblAbout.BringToFront();
                _lblQuit.BringToFront();

                // Mise en page responsive (agrandit/réduit selon la taille de la fenêtre)
                LayoutMenuButtons();
                this.Resize -= Form_Resize_RepositionMenu; // éviter doublons si recréé
                this.Resize += Form_Resize_RepositionMenu;
            }
            else
            {
                // Fallback simple: fond uni + boutons standards
                this.BackColor = Color.Black;
                var start = new Button { Text = "Start Game", Size = new Size(40, 40), Location = new Point((this.ClientSize.Width - 250) / 2, 500) };
                var about = new Button { Text = "About", Size = new Size(250, 40), Location = new Point((this.ClientSize.Width - 250) / 2, 520) };
                var quit = new Button { Text = "Quit", Size = new Size(250, 40), Location = new Point((this.ClientSize.Width - 250) / 2, 540) };

                start.Click += (s, e) => LancerApplication();
                about.Click += (s, e) => AfficherAbout();
                quit.Click += (s, e) => this.Close();

                this.Controls.Add(start);
                this.Controls.Add(about);
                this.Controls.Add(quit);
            }
        }

        private void Form_Resize_RepositionMenu(object sender, EventArgs e)
        {
            LayoutMenuButtons();
        }

private void AfficherAbout()
{
    try
    {
        this.Controls.Clear();
        this.Refresh();

        // === Charger l'image de fond ===
        string bgPath = @"C:\Users\Azer Khadhraoui\Desktop\Github Repos\PierreChartierBacktester\PierreChartierBacktester\bin\Debug\MenuBackground.png";

        PictureBox backgroundBox = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.StretchImage,
            BackColor = Color.Black
        };

        if (File.Exists(bgPath))
            backgroundBox.Image = Image.FromFile(bgPath);

        this.Controls.Add(backgroundBox);
        backgroundBox.SendToBack();


        // === Bloc noir arrondi ===
        Panel aboutPanel = new Panel
        {
            Size = new Size(700, 450),
            BackColor = Color.FromArgb(30, 30, 30), // noir doux
            Location = new Point(
                (this.ClientSize.Width - 700) / 2,
                (this.ClientSize.Height - 450) / 2
            )
        };

        // Coins arrondis
        int radius = 34;
        GraphicsPath gp = new GraphicsPath();
        gp.AddArc(0, 0, radius, radius, 180, 90);
        gp.AddArc(aboutPanel.Width - radius, 0, radius, radius, 270, 90);
        gp.AddArc(aboutPanel.Width - radius, aboutPanel.Height - radius, radius, radius, 0, 90);
        gp.AddArc(0, aboutPanel.Height - radius, radius, radius, 90, 90);
        gp.CloseFigure();
        aboutPanel.Region = new Region(gp);

        backgroundBox.Controls.Add(aboutPanel);
        aboutPanel.BringToFront();


        // === Texte ABOUT ===
        _aboutTextLabel = new Label
        {
            AutoSize = false,
            Size = new Size(aboutPanel.Width - 60, aboutPanel.Height - 120),
            Location = new Point(30, 30),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("minecraft", 14, FontStyle.Regular),
            TextAlign = ContentAlignment.TopLeft
        };

        aboutPanel.Controls.Add(_aboutTextLabel);


        // === Bouton NEXT ===
        Label lblNext = new Label
        {
            Text = ">",
            AutoSize = false,
            Size = new Size(60, 40),
            Location = new Point(aboutPanel.Width - 80, aboutPanel.Height - 60),
            BackColor = Color.FromArgb(100, 100, 150),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };

        lblNext.MouseEnter += (s, e) => lblNext.BackColor = Color.FromArgb(120, 120, 170);
        lblNext.MouseLeave += (s, e) => lblNext.BackColor = Color.FromArgb(100, 100, 150);

        aboutPanel.Controls.Add(lblNext);


        // === Bouton BACK ===
        Label lblBack = new Label
        {
            Text = "Back",
            AutoSize = false,
            Size = new Size(100, 40),
            Location = new Point(30, aboutPanel.Height - 55),
            BackColor = Color.Transparent,
            ForeColor = Color.White,
            Font = new Font("minecraft", 14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand
        };

        lblBack.MouseEnter += (s, e) => lblBack.ForeColor = Color.Gold;
        lblBack.MouseLeave += (s, e) => lblBack.ForeColor = Color.White;

        lblBack.Click += (s, e) =>
        {
            this.Controls.Clear();
            CreerMenuPrincipal();
        };

        aboutPanel.Controls.Add(lblBack);


        // === Chargement du contenu ===
        _aboutSlideIndex = 0;
        MettreAJourAboutSlide();

        lblNext.Click += (s, e) =>
        {
            _aboutSlideIndex = (_aboutSlideIndex + 1) % 3;
            MettreAJourAboutSlide();
        };
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message, "Erreur About", MessageBoxButtons.OK, MessageBoxIcon.Error);
        CreerMenuPrincipal();
    }
}

        private void MettreAJourAboutSlide()
        {
            if (_aboutTextLabel == null) return;

            if (_aboutSlideIndex == 0)
            {
                _aboutTextLabel.Text =
                    "About Stratlab X\n\n" +
                    "🌃 L'Histoire\n" +
                    "Paris, 2025. Les marchés sont volatils, et l'alpha se fait rare. " +
                    "Vous incarnez Pierre Chartier (X2007), un trader vol & hybrides brillant mais obsédé par la perfection mathématique. " +
                    "Perdu dans la skyline nocturne de la tour Basalte, Pierre n'a qu'un seul objectif : construire l'architecture de trading algorithmique ultime, " +
                    "capable de résister à toutes les tempêtes financières.\n\n" +
                    "Bienvenue dans Stratlab X. Ce n'est pas juste du code, c'est votre avantage concurrentiel.";
            }
            else if (_aboutSlideIndex == 1)
            {
                _aboutTextLabel.Text =
                    "🎯 La Mission (Gameplay)\n\n" +
                    "Stratlab X est un simulateur de backtesting événementiel haute performance développé en C#. " +
                    "Votre but est de transformer des données brutes en profits nets en validant des hypothèses de marché rigoureuses.";
            }
            else
            {
                _aboutTextLabel.Text =
                    "🛠️ Tech Specs (Sous le capot)\n\n" +
                    "Stratlab X est un projet académique réalisé dans le cadre du Master 272 Ingénierie Économique et Financière. " +
                    "Il démontre une maîtrise avancée de l'architecture logicielle moderne :\n" +
                    "Langage : C# (.NET)";
            }
        }

        private void LayoutMenuButtons()
        {
            // Priorité aux labels si présents
            if (_lblStart == null) return;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Largeur cible: plus petite (40% de la largeur), bornée plus bas
            int targetWidth = Math.Max(220, Math.Min((int)(w * 0.40), 360));
            // Ratio ~ 3.2:1 (comme 400x125). Hauteur réduite
            int targetHeight = Math.Max(70, Math.Min((int)(targetWidth / 3.2), 50));

            int spacing = Math.Max(16, (int)(targetHeight * 0.18));
            int totalHeight = targetHeight * 3 + spacing * 2;

            int x = (w - targetWidth) / 2;
            // Positionner beaucoup plus bas pour descendre les boutons
            int startY = Math.Max(40, (h - totalHeight) / 2 + 140);

            if (_lblStart != null)
            {
                // Start plus petit et un peu plus bas
                int startW = (int)(targetWidth * 0.85);
                int startH = (int)(targetHeight * 0.85);
                int xStart = x + (targetWidth - startW) / 2;
                int startYOffset = 20;
                _lblStart.Size = new Size(startW, startH);
                _lblStart.Location = new Point(xStart, startY + startYOffset);
                _lblStart.TextAlign = ContentAlignment.MiddleCenter;
            }
            if (_lblAbout != null)
            {
                _lblAbout.Size = new Size(targetWidth, targetHeight);
                _lblAbout.Location = new Point(x, startY + targetHeight + spacing);
                _lblAbout.TextAlign = ContentAlignment.MiddleCenter;
            }
            if (_lblQuit != null)
            {
                _lblQuit.Size = new Size(targetWidth, targetHeight);
                _lblQuit.Location = new Point(x, startY + (targetHeight + spacing) * 2);
                _lblQuit.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        

        private Label CreerMenuLabel(string text, float fontSize)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Size = new Size(100, 125),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("minecraft", fontSize, FontStyle.Bold, GraphicsUnit.Point),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void AttacherHoverFontZoom(Label lbl, float baseSize, float hoverSize, Color hoverColor)
        {
            var baseFont = new Font(lbl.Font.FontFamily, baseSize, FontStyle.Bold, GraphicsUnit.Point);
            var hoverFont = new Font(lbl.Font.FontFamily, hoverSize, FontStyle.Bold, GraphicsUnit.Point);
            var baseColor = lbl.ForeColor;
            lbl.Font = baseFont;

            lbl.MouseEnter += (s, e) =>
            {
                lbl.ForeColor = hoverColor;
                lbl.Font = hoverFont;
            };
            lbl.MouseLeave += (s, e) =>
            {
                lbl.ForeColor = baseColor;
                lbl.Font = baseFont;
            };
        }

        private Image ChargerImage(string filename)
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);
                if (File.Exists(path))
                {
                    // Créé une copie en mémoire pour éviter le lock de fichier
                    using (var temp = Image.FromFile(path))
                    {
                        return new Bitmap(temp);
                    }
                }
            }
            catch { /* ignore */ }
            return null;
        }

        private void CacherMenu()
        {
            if (_menuBackground != null) _menuBackground.Visible = false;
            if (_lblStart != null) _lblStart.Visible = false;
            if (_lblAbout != null) _lblAbout.Visible = false;
            if (_lblQuit != null) _lblQuit.Visible = false;
        }

        private void AfficherMenu()
        {
            if (_menuBackground != null) _menuBackground.Visible = true;
            if (_lblStart != null) _lblStart.Visible = true;
            if (_lblAbout != null) _lblAbout.Visible = true;
            if (_lblQuit != null) _lblQuit.Visible = true;
        }

        private void LancerApplication()
        {
            CacherMenu();
            // Au lieu de lancer l'interface principale, on affiche Welcome.png
            AfficherWelcome();
        }

        private void AfficherWelcome()
        {
            try
            {
                var welcomePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Welcome.png");
                if (!File.Exists(welcomePath))
                {
                    MessageBox.Show(string.Format("Welcome.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crée un PictureBox pour afficher Welcome.png en plein écran
                var welcomeBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(welcomePath),
                    BackColor = Color.Black
                };
                this.Controls.Add(welcomeBox);
                welcomeBox.BringToFront();

                // Créer le label pour le texte animé en bas à gauche avec transparence complète
                _welcomeLabel = new Label
                {
                    Text = "",
                    AutoSize = true,
                    Location = new Point(150, this.ClientSize.Height - 165),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold, GraphicsUnit.Point)
                };
                
                // Important: ajouter au welcomeBox pour hériter de la transparence
                welcomeBox.Controls.Add(_welcomeLabel);
                _welcomeLabel.BringToFront();

                // Créer un bouton "BACK" stylisé avec coins arrondis
                _lblBackFromWelcome = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromWelcome.MouseEnter += (s, e) =>
                {
                    _lblBackFromWelcome.ForeColor = Color.Gold;
                    _lblBackFromWelcome.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromWelcome.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromWelcome != null)
                    {
                        _lblBackFromWelcome.ForeColor = Color.White;
                        _lblBackFromWelcome.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromWelcome.Click += (s, e) =>
                {
                    // Retour au menu
                    if (_welcomeTextTimer != null) _welcomeTextTimer.Stop();
                    welcomeBox.Visible = false;
                    _welcomeLabel = null;
                    _lblBackFromWelcome = null;
                    AfficherMenu();
                };

                welcomeBox.Controls.Add(_lblBackFromWelcome);
                _lblBackFromWelcome.BringToFront();

                // Créer une belle flèche stylisée avec Panel arrondi (même style que les sélections)
                var arrowPanel = new Panel
                {
                    Size = new Size(100, 100),
                    BackColor = Color.FromArgb(100, 100, 150),
                    Cursor = Cursors.Hand,
                    Location = new Point(this.ClientSize.Width - 130, this.ClientSize.Height - 130)
                };

                // Arrondir les coins de la flèche (34px)
                System.Drawing.Drawing2D.GraphicsPath arrowPath = new System.Drawing.Drawing2D.GraphicsPath();
                arrowPath.AddArc(0, 0, 34, 34, 180, 90);
                arrowPath.AddArc(arrowPanel.Width - 34, 0, 34, 34, 270, 90);
                arrowPath.AddArc(arrowPanel.Width - 34, arrowPanel.Height - 34, 34, 34, 0, 90);
                arrowPath.AddArc(0, arrowPanel.Height - 34, 34, 34, 90, 90);
                arrowPath.CloseFigure();
                arrowPanel.Region = new Region(arrowPath);

                var lblArrow = new Label
                {
                    Text = "→",
                    Font = new Font("Segoe UI", 48f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Size = new Size(100, 100),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(0, 0)
                };

                arrowPanel.MouseEnter += (s, e) => {
                    arrowPanel.BackColor = Color.FromArgb(120, 120, 170);
                };
                arrowPanel.MouseLeave += (s, e) => {
                    arrowPanel.BackColor = Color.FromArgb(100, 100, 150);
                };
                arrowPanel.Click += (s, e) => AfficherStrategy();

                lblArrow.MouseEnter += (s, e) => {
                    arrowPanel.BackColor = Color.FromArgb(120, 120, 170);
                };
                lblArrow.MouseLeave += (s, e) => {
                    arrowPanel.BackColor = Color.FromArgb(100, 100, 150);
                };
                lblArrow.Click += (s, e) => AfficherStrategy();

                arrowPanel.Controls.Add(lblArrow);
                welcomeBox.Controls.Add(arrowPanel);
                arrowPanel.BringToFront();

                // Démarrer l'animation du texte caractère par caractère
                _welcomeCharIndex = 0;
                _welcomeTextTimer = new Timer { Interval = 50 }; // 50ms par caractère
                _welcomeTextTimer.Tick += WelcomeText_Tick;
                _welcomeTextTimer.Start();

                // Optionnel: clic pour fermer ou revenir
                welcomeBox.Click += (s, e) => this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de Welcome.png :\n{0}", ex.Message), 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WelcomeText_Tick(object sender, EventArgs e)
        {
            if (_welcomeLabel == null)
            {
                if (_welcomeTextTimer != null) _welcomeTextTimer.Stop();
                return;
            }

            if (_welcomeCharIndex < _welcomeText.Length)
            {
                _welcomeLabel.Text += _welcomeText[_welcomeCharIndex];
                _welcomeCharIndex++;
            }
            else
            {
                _welcomeTextTimer.Stop();
            }
        }

        private void AfficherStrategy()
        {
            try
            {
                var strategyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Strategy.png");
                if (!File.Exists(strategyPath))
                {
                    MessageBox.Show(string.Format("Strategy.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Masquer les contrôles de la page Welcome
                foreach (Control ctrl in this.Controls.OfType<PictureBox>().ToList())
                {
                    ctrl.Visible = false;
                }

                // Crée un PictureBox pour afficher Strategy.png en plein écran
                var strategyBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(strategyPath),
                    BackColor = Color.Black
                };
                this.Controls.Add(strategyBox);
                strategyBox.BringToFront();

                // Créer le label pour le texte animé à la même position que Welcome
                _strategyLabel = new Label
                {
                    Text = "",
                    AutoSize = true,
                    Location = new Point(150, this.ClientSize.Height - 165),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold, GraphicsUnit.Point)
                };
                
                strategyBox.Controls.Add(_strategyLabel);
                _strategyLabel.BringToFront();

                // Créer un bouton "Back" en bas à gauche
                _lblBackFromStrategy = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromStrategy.MouseEnter += (s, e) =>
                {
                    _lblBackFromStrategy.ForeColor = Color.Gold;
                    _lblBackFromStrategy.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromStrategy.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromStrategy != null)
                    {
                        _lblBackFromStrategy.ForeColor = Color.White;
                        _lblBackFromStrategy.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromStrategy.Click += (s, e) =>
                {
                    // Retour à la page Welcome
                    if (_strategyTextTimer != null) _strategyTextTimer.Stop();
                    strategyBox.Visible = false;
                    _strategyLabel = null;
                    _lblBackFromStrategy = null;
                    AfficherWelcome();
                };

                strategyBox.Controls.Add(_lblBackFromStrategy);
                _lblBackFromStrategy.BringToFront();

                // Créer les deux boutons de choix avec coins arrondis
                int buttonWidth = 750;
                int buttonHeight = 60;
                int leftMargin = 120;
                int centerY = this.ClientSize.Height / 2;
                int spacing = 20;
                int cornerRadius = 34;

                var btnPairsTrading = CreateRoundedLabel("Pairs Trading", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY - buttonHeight - spacing/2), cornerRadius);

                var btnMovingAverage = CreateRoundedLabel("Moving Average", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY + spacing/2), cornerRadius);

                // Effets hover - fond blanc et texte noir
                btnPairsTrading.MouseEnter += (s, e) => {
                    btnPairsTrading.BackColor = Color.White;
                    btnPairsTrading.ForeColor = Color.Black;
                };
                btnPairsTrading.MouseLeave += (s, e) => {
                    btnPairsTrading.BackColor = Color.Transparent;
                    btnPairsTrading.ForeColor = Color.White;
                };

                btnMovingAverage.MouseEnter += (s, e) => {
                    btnMovingAverage.BackColor = Color.White;
                    btnMovingAverage.ForeColor = Color.Black;
                };
                btnMovingAverage.MouseLeave += (s, e) => {
                    btnMovingAverage.BackColor = Color.Transparent;
                    btnMovingAverage.ForeColor = Color.White;
                };

                // Clics - diriger vers la page Market
                btnPairsTrading.Click += (s, e) => {
                    _selectedStrategy = "Pairs Trading";
                    _maxSelections = 2;
                    _selectedAssets.Clear();
                    AfficherMarket();
                };
                btnMovingAverage.Click += (s, e) => {
                    _selectedStrategy = "Moving Average";
                    _maxSelections = 1;
                    _selectedAssets.Clear();
                    AfficherMarket();
                };

                strategyBox.Controls.Add(btnPairsTrading);
                strategyBox.Controls.Add(btnMovingAverage);
                btnPairsTrading.BringToFront();
                btnMovingAverage.BringToFront();

                // Démarrer l'animation du texte
                _strategyCharIndex = 0;
                _strategyTextTimer = new Timer { Interval = 50 };
                _strategyTextTimer.Tick += StrategyText_Tick;
                _strategyTextTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de Strategy.png :\n{0}", ex.Message), 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AfficherMarket()
        {
            try
            {
                var marketPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Market.png");
                if (!File.Exists(marketPath))
                {
                    MessageBox.Show(string.Format("Market.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Masquer les contrôles de la page Strategy
                foreach (Control ctrl in this.Controls.OfType<PictureBox>().ToList())
                {
                    ctrl.Visible = false;
                }

                // Crée un PictureBox pour afficher Market.png en plein écran
                var marketBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(marketPath),
                    BackColor = Color.Black
                };
                this.Controls.Add(marketBox);
                marketBox.BringToFront();

                // Créer le label pour le texte animé
                _marketLabel = new Label
                {
                    Text = "",
                    AutoSize = true,
                    Location = new Point(150, this.ClientSize.Height - 165),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold, GraphicsUnit.Point)
                };
                
                marketBox.Controls.Add(_marketLabel);
                _marketLabel.BringToFront();

                // Créer un bouton "Back" en bas à gauche
                _lblBackFromMarket = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromMarket.MouseEnter += (s, e) =>
                {
                    _lblBackFromMarket.ForeColor = Color.Gold;
                    _lblBackFromMarket.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromMarket.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromMarket != null)
                    {
                        _lblBackFromMarket.ForeColor = Color.White;
                        _lblBackFromMarket.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromMarket.Click += (s, e) =>
                {
                    // Retour à la page Strategy
                    if (_marketTextTimer != null) _marketTextTimer.Stop();
                    marketBox.Visible = false;
                    _marketLabel = null;
                    _lblBackFromMarket = null;
                    AfficherStrategy();
                };

                marketBox.Controls.Add(_lblBackFromMarket);
                _lblBackFromMarket.BringToFront();

                // Créer les trois boutons de choix avec coins arrondis
                int buttonWidth = 750;
                int buttonHeight = 60;
                int leftMargin = 120;
                int centerY = this.ClientSize.Height / 2;
                int spacing = 20;
                int cornerRadius = 34;

                var btnETF = CreateRoundedLabel("COMMODITIES", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY - buttonHeight - spacing), cornerRadius);

                var btnIndex = CreateRoundedLabel("INDEX", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY), cornerRadius);

                var btnStocks = CreateRoundedLabel("STOCKS", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY + buttonHeight + spacing), cornerRadius);

                // Effets hover - fond blanc et texte noir
                btnETF.MouseEnter += (s, e) => {
                    btnETF.BackColor = Color.White;
                    btnETF.ForeColor = Color.Black;
                };
                btnETF.MouseLeave += (s, e) => {
                    btnETF.BackColor = Color.Transparent;
                    btnETF.ForeColor = Color.White;
                };

                btnIndex.MouseEnter += (s, e) => {
                    btnIndex.BackColor = Color.White;
                    btnIndex.ForeColor = Color.Black;
                };
                btnIndex.MouseLeave += (s, e) => {
                    btnIndex.BackColor = Color.Transparent;
                    btnIndex.ForeColor = Color.White;
                };

                btnStocks.MouseEnter += (s, e) => {
                    btnStocks.BackColor = Color.White;
                    btnStocks.ForeColor = Color.Black;
                };
                btnStocks.MouseLeave += (s, e) => {
                    btnStocks.BackColor = Color.Transparent;
                    btnStocks.ForeColor = Color.White;
                };

                // Clics - navigation vers les pages respectives
                btnETF.Click += (s, e) => {
                    _selectedAssets.Clear();
                    AfficherCommodities();
                };
                btnIndex.Click += (s, e) => {
                    _selectedAssets.Clear();
                    AfficherIndices();
                };
                btnStocks.Click += (s, e) => {
                    _selectedAssets.Clear();
                    AfficherStocks();
                };

                marketBox.Controls.Add(btnETF);
                marketBox.Controls.Add(btnIndex);
                marketBox.Controls.Add(btnStocks);
                btnETF.BringToFront();
                btnIndex.BringToFront();
                btnStocks.BringToFront();

                // Démarrer l'animation du texte
                _marketCharIndex = 0;
                _marketTextTimer = new Timer { Interval = 50 };
                _marketTextTimer.Tick += MarketText_Tick;
                _marketTextTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de Market.png :\n{0}", ex.Message), 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StrategyText_Tick(object sender, EventArgs e)
        {
            if (_strategyLabel == null)
            {
                if (_strategyTextTimer != null) _strategyTextTimer.Stop();
                return;
            }

            if (_strategyCharIndex < _strategyText.Length)
            {
                _strategyLabel.Text += _strategyText[_strategyCharIndex];
                _strategyCharIndex++;
            }
            else
            {
                _strategyTextTimer.Stop();
            }
        }

        private void MarketText_Tick(object sender, EventArgs e)
        {
            if (_marketLabel == null)
            {
                if (_marketTextTimer != null) _marketTextTimer.Stop();
                return;
            }

            if (_marketCharIndex < _marketText.Length)
            {
                _marketLabel.Text += _marketText[_marketCharIndex];
                _marketCharIndex++;
            }
            else
            {
                _marketTextTimer.Stop();
            }
        }

        private void CommoditiesText_Tick(object sender, EventArgs e)
        {
            if (_commoditiesLabel == null)
            {
                if (_commoditiesTextTimer != null) _commoditiesTextTimer.Stop();
                return;
            }

            if (_commoditiesCharIndex < _commoditiesText.Length)
            {
                _commoditiesLabel.Text += _commoditiesText[_commoditiesCharIndex];
                _commoditiesCharIndex++;
            }
            else
            {
                _commoditiesTextTimer.Stop();
            }
        }

        private void IndicesTextTimer_Tick(object sender, EventArgs e)
        {
            if (_indicesLabel == null)
            {
                if (_indicesTextTimer != null) _indicesTextTimer.Stop();
                return;
            }

            if (_indicesCharIndex < _indicesText.Length)
            {
                _indicesLabel.Text += _indicesText[_indicesCharIndex];
                _indicesCharIndex++;
            }
            else
            {
                _indicesTextTimer.Stop();
            }
        }

        private void StocksTextTimer_Tick(object sender, EventArgs e)
        {
            if (_stocksLabel == null)
            {
                if (_stocksTextTimer != null) _stocksTextTimer.Stop();
                return;
            }

            if (_stocksCharIndex < _stocksText.Length)
            {
                _stocksLabel.Text += _stocksText[_stocksCharIndex];
                _stocksCharIndex++;
            }
            else
            {
                _stocksTextTimer.Stop();
            }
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
                MessageBox.Show(string.Format("Erreur de chargement d'image : {0}\nAssurez-vous que toutes les images sont dans le dossier bin\\Debug.", ex.FileName), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Helper pour créer un Label avec coins arrondis
        private Label CreateRoundedLabel(string text, int width, int height, Point location, int radius)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = false,
                Size = new Size(width, height),
                Location = location,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("minecraft", 14, FontStyle.Bold, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            // Créer la région arrondie
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(width - radius, 0, radius, radius, 270, 90);
            path.AddArc(width - radius, height - radius, radius, radius, 0, 90);
            path.AddArc(0, height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            label.Region = new Region(path);

            return label;
        }

        private void AfficherCommodities()
        {
            try
            {
                // Utiliser directement Year.png qui fonctionne déjà
                var commoditiesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Year.png");
                
                if (!File.Exists(commoditiesPath))
                {
                    MessageBox.Show(string.Format("Year.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Masquer les contrôles de la page Market
                foreach (Control ctrl in this.Controls.OfType<PictureBox>().ToList())
                {
                    ctrl.Visible = false;
                }

                // Crée un PictureBox pour afficher le fond
                var commoditiesBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Black
                };
                
                // Charger l'image simplement
                try
                {
                    commoditiesBox.Image = Image.FromFile(commoditiesPath);
                }
                catch (Exception imgEx)
                {
                    MessageBox.Show(string.Format("Erreur de chargement de l'image:\n{0}", imgEx.Message), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                this.Controls.Add(commoditiesBox);
                commoditiesBox.BringToFront();

                // Créer un bouton "Back" en bas à gauche
                _lblBackFromCommodities = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromCommodities.MouseEnter += (s, e) =>
                {
                    _lblBackFromCommodities.ForeColor = Color.Gold;
                    _lblBackFromCommodities.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromCommodities.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromCommodities != null)
                    {
                        _lblBackFromCommodities.ForeColor = Color.White;
                        _lblBackFromCommodities.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromCommodities.Click += (s, e) =>
                {
                    // Retour à la page Market
                    commoditiesBox.Visible = false;
                    
                    // Arrêter l'animation du texte
                    if (_commoditiesTextTimer != null) _commoditiesTextTimer.Stop();
                    _commoditiesLabel = null;
                    
                    // Libérer l'image pour économiser la mémoire
                    if (commoditiesBox.Image != null)
                    {
                        commoditiesBox.Image.Dispose();
                        commoditiesBox.Image = null;
                    }
                    commoditiesBox.Dispose();
                    
                    _lblBackFromCommodities = null;
                    if (_commoditiesPanel != null)
                    {
                        // Nettoyer tous les contrôles enfants
                        foreach (Control ctrl in _commoditiesPanel.Controls)
                        {
                            ctrl.Dispose();
                        }
                        _commoditiesPanel.Controls.Clear();
                        _commoditiesPanel.Dispose();
                        _commoditiesPanel = null;
                    }
                    
                    // Forcer le ramasse-miettes
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    
                    AfficherMarket();
                };

                commoditiesBox.Controls.Add(_lblBackFromCommodities);
                _lblBackFromCommodities.BringToFront();

                // Créer le label pour le texte animé à la même position que les autres pages
                _commoditiesLabel = new Label
                {
                    Text = "",
                    AutoSize = true,
                    Location = new Point(150, this.ClientSize.Height - 165),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold, GraphicsUnit.Point)
                };
                
                commoditiesBox.Controls.Add(_commoditiesLabel);
                _commoditiesLabel.BringToFront();

                // Démarrer l'animation du texte
                _commoditiesCharIndex = 0;
                _commoditiesTextTimer = new Timer { Interval = 50 };
                _commoditiesTextTimer.Tick += CommoditiesText_Tick;
                _commoditiesTextTimer.Start();

                // Créer un panel avec défilement pour afficher les données
                _commoditiesPanel = new FlowLayoutPanel
                {
                    Location = new Point(140, 260),
                    Size = new Size(700, 205),
                    BackColor = Color.FromArgb(45, 45, 45),
                    AutoScroll = true,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    Padding = new Padding(10)
                };

                commoditiesBox.Controls.Add(_commoditiesPanel);
                _commoditiesPanel.BringToFront();

                // Charger les données depuis Commo_Categories.xlsx
                ChargerCommoditiesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de la page Commodities :\n{0}", ex.Message), 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AfficherIndices()
        {
            try
            {
                // Utiliser Year.png comme background
                var indicesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Year.png");
                
                if (!File.Exists(indicesPath))
                {
                    MessageBox.Show(string.Format("Year.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Masquer les contrôles de la page Market
                foreach (Control ctrl in this.Controls.OfType<PictureBox>().ToList())
                {
                    ctrl.Visible = false;
                }

                // Créer le PictureBox pour le fond
                var indicesBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Black
                };
                
                try
                {
                    indicesBox.Image = Image.FromFile(indicesPath);
                }
                catch (Exception imgEx)
                {
                    MessageBox.Show(string.Format("Erreur de chargement de l'image:\n{0}", imgEx.Message), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                this.Controls.Add(indicesBox);
                indicesBox.BringToFront();

                // Créer un bouton "Back"
                _lblBackFromIndices = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromIndices.MouseEnter += (s, e) =>
                {
                    _lblBackFromIndices.ForeColor = Color.Gold;
                    _lblBackFromIndices.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromIndices.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromIndices != null)
                    {
                        _lblBackFromIndices.ForeColor = Color.White;
                        _lblBackFromIndices.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromIndices.Click += (s, e) =>
                {
                    // Retour à la page Market
                    indicesBox.Visible = false;
                    
                    if (indicesBox.Image != null)
                    {
                        indicesBox.Image.Dispose();
                        indicesBox.Image = null;
                    }
                    indicesBox.Dispose();
                    
                    _lblBackFromIndices = null;
                    
                    if (_indicesTextTimer != null)
                    {
                        _indicesTextTimer.Stop();
                        _indicesTextTimer.Dispose();
                        _indicesTextTimer = null;
                    }
                    
                    if (_indicesLabel != null)
                    {
                        _indicesLabel.Dispose();
                        _indicesLabel = null;
                    }
                    
                    if (_indicesPanel != null)
                    {
                        foreach (Control ctrl in _indicesPanel.Controls)
                        {
                            ctrl.Dispose();
                        }
                        _indicesPanel.Controls.Clear();
                        _indicesPanel.Dispose();
                        _indicesPanel = null;
                    }
                    
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    
                    AfficherMarket();
                };

                indicesBox.Controls.Add(_lblBackFromIndices);
                _lblBackFromIndices.BringToFront();

                // Créer le label pour l'animation du texte
                _indicesLabel = new Label
                {
                    Text = "",
                    Location = new Point(150, this.ClientSize.Height - 165),
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold)
                };
                indicesBox.Controls.Add(_indicesLabel);
                _indicesLabel.BringToFront();

                // Démarrer l'animation du texte
                _indicesCharIndex = 0;
                _indicesTextTimer = new Timer();
                _indicesTextTimer.Interval = 50;
                _indicesTextTimer.Tick += IndicesTextTimer_Tick;
                _indicesTextTimer.Start();

                // Charger la première ligne de Indices.xlsx
                ChargerIndicesData(indicesBox);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de la page Indices :\n{0}", ex.Message), 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerIndicesData(PictureBox parentBox)
        {
            try
            {
                // Créer le panel avec défilement pour afficher les indices
                _indicesPanel = new FlowLayoutPanel
                {
                    Location = new Point(140, 260),
                    Size = new Size(700, 205),
                    BackColor = Color.FromArgb(45, 45, 45),
                    AutoScroll = true,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    Padding = new Padding(10)
                };

                parentBox.Controls.Add(_indicesPanel);
                _indicesPanel.BringToFront();

                // Utiliser les données de test directement
                AjouterIndiceItem("S&P 500", "US Stock Market");
                AjouterIndiceItem("NASDAQ", "Tech Stocks");
                AjouterIndiceItem("DOW JONES", "Industrial Average");
                AjouterIndiceItem("DAX", "German Stock Index");
                AjouterIndiceItem("CAC 40", "French Stock Index");
                AjouterIndiceItem("FTSE 100", "UK Stock Index");
                AjouterIndiceItem("Nikkei 225", "Japanese Stock Index");
                AjouterIndiceItem("MSCI World", "Global Developed Markets");
                AjouterIndiceItem("MSCI Emerging Markets", "Emerging Markets");
                AjouterIndiceItem("MSCI Europe", "European Markets");
                AjouterIndiceItem("MSCI EAFE", "International Developed Markets");
                AjouterIndiceItem("MSCI ACWI", "All Country World Index");
                AjouterIndiceItem("STOXX Europe 600", "European Stock Index");
                AjouterIndiceItem("CAC 40 Top 10 P/E", "French Top 10 Value");
                AjouterIndiceItem("EURO STOXX 50", "Eurozone Blue Chips");
                AjouterIndiceItem("Nasdaq 100", "Top 100 Tech Stocks");
                AjouterIndiceItem("SBF 120", "French Stock Index");
                AjouterIndiceItem("CAC40", "French Stock Market");
            }
            catch (Exception)
            {
                // Utiliser silencieusement les données de test en cas d'erreur
                AjouterIndiceItem("S&P 500", "US Stock Market");
                AjouterIndiceItem("NASDAQ", "Tech Stocks");
                AjouterIndiceItem("DOW JONES", "Industrial Average");
            }
        }

        private void AjouterIndiceItem(string indiceName, string indiceInfo)
        {
            var itemPanel = new Panel
            {
                Width = _indicesPanel.ClientSize.Width - 30,
                Height = 60,
                BackColor = Color.FromArgb(50, 50, 50),
                Margin = new Padding(5),
                Cursor = Cursors.Hand
            };

            var lblName = new Label
            {
                Text = indiceName,
                Location = new Point(15, 10),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = new Font("minecraft", 10, FontStyle.Bold)
            };

            var lblInfo = new Label
            {
                Text = indiceInfo,
                Location = new Point(15, 32),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("minecraft", 9, FontStyle.Regular)
            };

            string assetKey = indiceName;

            itemPanel.MouseEnter += (s, e) =>
            {
                if (!_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(80, 80, 80);
                }
            };
            itemPanel.MouseLeave += (s, e) =>
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                }
                else
                {
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
            };

            itemPanel.Click += (s, e) =>
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    _selectedAssets.Remove(assetKey);
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
                else
                {
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        MessageBox.Show(string.Format("Limite atteinte. Vous ne pouvez sélectionner que {0} actif(s) pour {1}.", 
                            _maxSelections, _selectedStrategy), "Limite de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _selectedAssets.Add(assetKey);
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                    
                    // Si toutes les sélections sont faites, aller à la page Period
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                        delayTimer.Interval = 300;
                        delayTimer.Tick += (ts, te) => {
                            delayTimer.Stop();
                            delayTimer.Dispose();
                            AfficherPeriod();
                        };
                        delayTimer.Start();
                    }
                }
            };

            itemPanel.Controls.Add(lblName);
            itemPanel.Controls.Add(lblInfo);
            _indicesPanel.Controls.Add(itemPanel);
        }

        private void ChargerCommoditiesData()
        {
            try
            {
                // Essayer d'abord dans bin\Debug\DataBase
                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataBase", "Commo_Categories.xlsx");
                
                // Si pas trouvé, chercher dans le dossier parent (projet)
                if (!File.Exists(dbPath))
                {
                    var projectPath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
                    dbPath = Path.Combine(projectPath, "DataBase", "Commo_Categories.xlsx");
                }
                
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show(string.Format("Fichier Commo_Categories.xlsx introuvable\nCherché dans: {0}", dbPath), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Essayer de charger avec OleDb (Access 64-bit driver)
                try
                {
                    // Essayer d'abord ACE.OLEDB.16.0 (Office 2016+), puis ACE.OLEDB.12.0 (Office 2010+)
                    string[] providers = { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0" };
                    bool success = false;

                    foreach (string provider in providers)
                    {
                        try
                        {
                            string connectionString = string.Format("Provider={0};Data Source={1};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1\"", provider, dbPath);
                            
                            using (OleDbConnection conn = new OleDbConnection(connectionString))
                            {
                                conn.Open();
                                
                                // Obtenir le nom réel de la première feuille
                                DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                string sheetName = schemaTable.Rows[0]["TABLE_NAME"].ToString();
                                
                                string query = string.Format("SELECT [Category], [Name] FROM [{0}]", sheetName);

                                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                                using (OleDbDataReader reader = cmd.ExecuteReader())
                                {
                                    System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> categoryToNames = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();

                                    while (reader.Read())
                                    {
                                        string category = "";
                                        string name = "";

                                        if (reader["Category"] != null && reader["Category"] != DBNull.Value)
                                            category = reader["Category"].ToString();

                                        if (reader["Name"] != null && reader["Name"] != DBNull.Value)
                                            name = reader["Name"].ToString();

                                        if (!string.IsNullOrWhiteSpace(name))
                                        {
                                            if (string.IsNullOrWhiteSpace(category))
                                            {
                                                category = "Other";
                                            }

                                            if (!categoryToNames.ContainsKey(category))
                                            {
                                                categoryToNames[category] = new System.Collections.Generic.List<string>();
                                            }

                                            categoryToNames[category].Add(name);
                                        }
                                    }

                                    if (categoryToNames.Count == 0)
                                    {
                                        AjouterCommodityItem("Energy", "Crude Oil");
                                        AjouterCommodityItem("Energy", "Natural Gas");
                                        AjouterCommodityItem("Metals", "Gold");
                                        AjouterCommodityItem("Metals", "Silver");
                                        AjouterCommodityItem("Agriculture", "Wheat");
                                        AjouterCommodityItem("Agriculture", "Corn");
                                    }
                                    else
                                    {
                                        foreach (System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>> kvp in categoryToNames)
                                        {
                                            AjouterCommodityCategoryHeader(kvp.Key);

                                            foreach (string commodityName in kvp.Value)
                                            {
                                                AjouterCommodityItem(kvp.Key, commodityName);
                                            }
                                        }
                                    }
                                }
                            }
                            success = true;
                            break; // Si succès, sortir de la boucle
                        }
                        catch (Exception providerEx)
                        {
                            // Si ce provider ne fonctionne pas, essayer le suivant
                            if (provider == providers[providers.Length - 1])
                            {
                                // Dernier provider, relancer l'exception
                                throw new Exception(string.Format("Aucun provider disponible. Dernier essai avec {0}: {1}", provider, providerEx.Message));
                            }
                        }
                    }
                    
                    if (!success)
                    {
                        throw new Exception("Impossible de se connecter avec les providers disponibles.");
                    }
                }
                catch (Exception)
                {
                    // Utiliser silencieusement les données de test en cas d'erreur
                    AjouterCommodityItem("Energy", "Crude Oil");
                    AjouterCommodityItem("Energy", "Natural Gas");
                    AjouterCommodityItem("Metals", "Gold");
                    AjouterCommodityItem("Metals", "Silver");
                    AjouterCommodityItem("Agriculture", "Wheat");
                    AjouterCommodityItem("Agriculture", "Corn");
                }
            }
            catch (Exception)
            {
                // Utiliser silencieusement les données de test en cas d'erreur
                AjouterCommodityItem("Energy", "Crude Oil");
                AjouterCommodityItem("Energy", "Natural Gas");
                AjouterCommodityItem("Metals", "Gold");
                AjouterCommodityItem("Metals", "Silver");
                AjouterCommodityItem("Agriculture", "Wheat");
                AjouterCommodityItem("Agriculture", "Corn");
            }
        }

        private void AjouterCommodityCategoryHeader(string category)
        {
            if (_commoditiesPanel == null) return;

            Panel headerPanel = new Panel();
            headerPanel.Width = _commoditiesPanel.ClientSize.Width - 20;
            headerPanel.Height = 40;
            headerPanel.BackColor = Color.Black;
            headerPanel.Margin = new Padding(5, 15, 5, 5);

            Label lblCategoryHeader = new Label();
            lblCategoryHeader.Text = category;
            lblCategoryHeader.Font = new Font("minecraft", 11, FontStyle.Bold);
            lblCategoryHeader.ForeColor = Color.Gold;
            lblCategoryHeader.BackColor = Color.Transparent;
            lblCategoryHeader.AutoSize = true;
            lblCategoryHeader.Location = new Point(10, 10);

            headerPanel.Controls.Add(lblCategoryHeader);
            _commoditiesPanel.Controls.Add(headerPanel);

            if (!_commodityHeaders.Contains(category))
            {
                _commodityHeaders.Add(category);
            }
        }

        private void AjouterCommodityItem(string category, string name)
        {
            var itemPanel = new Panel
            {
                Width = _commoditiesPanel.ClientSize.Width - 30,
                Height = 60,
                BackColor = Color.FromArgb(50, 50, 50),
                Margin = new Padding(5),
                Cursor = Cursors.Hand
            };

            // Si header déjà présent, on n'affiche que le nom; sinon on affiche catégorie + nom (cas fallback test)
            Label lblName;
            if (_commodityHeaders.Contains(category))
            {
                lblName = new Label
                {
                    Text = name,
                    Location = new Point(15, 18),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 10, FontStyle.Regular)
                };
            }
            else
            {
                var lblCategory = new Label
                {
                    Text = category,
                    Location = new Point(15, 10),
                    AutoSize = true,
                    ForeColor = Color.Gold,
                    Font = new Font("minecraft", 10, FontStyle.Bold)
                };
                lblName = new Label
                {
                    Text = name,
                    Location = new Point(15, 32),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 9, FontStyle.Regular)
                };
                itemPanel.Controls.Add(lblCategory);
            }

            string assetKey = string.Format("{0}|{1}", category, name);

            // Effet hover
            itemPanel.MouseEnter += (s, e) =>
            {
                if (!_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(80, 80, 80);
                }
            };
            itemPanel.MouseLeave += (s, e) =>
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                }
                else
                {
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
            };

            itemPanel.Click += (s, e) =>
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    _selectedAssets.Remove(assetKey);
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
                else
                {
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        MessageBox.Show(string.Format("Limite atteinte. Vous ne pouvez sélectionner que {0} actif(s) pour {1}.", 
                            _maxSelections, _selectedStrategy), "Limite de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _selectedAssets.Add(assetKey);
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                    
                    // Si toutes les sélections sont faites, aller à la page Period
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                        delayTimer.Interval = 300;
                        delayTimer.Tick += (ts, te) => {
                            delayTimer.Stop();
                            delayTimer.Dispose();
                            AfficherPeriod();
                        };
                        delayTimer.Start();
                    }
                }
            };

            itemPanel.Controls.Add(lblName);
            _commoditiesPanel.Controls.Add(itemPanel);
        }

        private void AfficherStocks()
        {
            try
            {
                // Cacher les autres éléments
                if (pictureBoxBackground != null) pictureBoxBackground.Visible = false;
                if (pictureBoxPierre != null) pictureBoxPierre.Visible = false;
                if (_marketTextTimer != null) _marketTextTimer.Stop();

                // Charger l'image Year.png comme fond
                PictureBox stocksBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.StretchImage
                };

                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Year.png");
                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.FullName, "Year.png");
                }

                if (!File.Exists(imagePath))
                {
                    MessageBox.Show(string.Format("Year.png introuvable dans :\n{0}", AppDomain.CurrentDomain.BaseDirectory), 
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    stocksBox.Image = Image.FromFile(imagePath);
                }
                catch (Exception imgEx)
                {
                    MessageBox.Show(string.Format("Erreur de chargement de l'image:\n{0}", imgEx.Message), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Controls.Add(stocksBox);
                stocksBox.BringToFront();

                // Créer le label pour le texte animé
                _stocksLabel = new Label
                {
                    Text = "",
                    Font = new Font("minecraft", 18, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(150, this.ClientSize.Height - 165)
                };
                stocksBox.Controls.Add(_stocksLabel);
                _stocksLabel.BringToFront();

                // Bouton Back
                _lblBackFromStocks = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                _lblBackFromStocks.MouseEnter += (s, e) =>
                {
                    _lblBackFromStocks.ForeColor = Color.Gold;
                    _lblBackFromStocks.Font = new Font("minecraft", 16, FontStyle.Bold);
                };

                _lblBackFromStocks.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromStocks != null)
                    {
                        _lblBackFromStocks.ForeColor = Color.White;
                        _lblBackFromStocks.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromStocks.Click += (s, e) =>
                {
                    if (_stocksTextTimer != null) _stocksTextTimer.Stop();
                    if (_stocksPanel != null)
                    {
                        foreach (Control ctrl in _stocksPanel.Controls)
                        {
                            ctrl.Dispose();
                        }
                        _stocksPanel.Dispose();
                        _stocksPanel = null;
                    }
                    stocksBox.Visible = false;
                    _stocksLabel = null;
                    _lblBackFromStocks = null;
                    AfficherMarket();
                };

                stocksBox.Controls.Add(_lblBackFromStocks);
                _lblBackFromStocks.BringToFront();

                // Charger les données des stocks
                ChargerStocksData(stocksBox);

                // Démarrer l'animation du texte
                _stocksCharIndex = 0;
                _stocksTextTimer = new Timer { Interval = 50 };
                _stocksTextTimer.Tick += StocksTextTimer_Tick;
                _stocksTextTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("ERREUR DÉTAILLÉE:\n\nMessage: {0}\n\nStackTrace: {1}\n\nSource: {2}", 
                    ex.Message, 
                    ex.StackTrace != null ? ex.StackTrace.Substring(0, Math.Min(200, ex.StackTrace.Length)) : "N/A",
                    ex.Source), 
                    "Erreur Stocks", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerStocksData(PictureBox parentBox)
        {
            try
            {
                // Créer le panel avec défilement pour afficher les stocks
                _stocksPanel = new FlowLayoutPanel
                {
                    Location = new Point(140, 260),
                    Size = new Size(700, 205),
                    BackColor = Color.FromArgb(45, 45, 45),
                    AutoScroll = true,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    Padding = new Padding(10)
                };

                parentBox.Controls.Add(_stocksPanel);
                _stocksPanel.BringToFront();

                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataBase", "Stocks_Sectors.xlsx");
                
                if (!File.Exists(dbPath))
                {
                    var projectPath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
                    dbPath = Path.Combine(projectPath, "DataBase", "Stocks_Sectors.xlsx");
                }
                
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show(string.Format("Stocks_Sectors.xlsx introuvable\nCherché dans: {0}", dbPath), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    // Ajouter des données de test
                    AjouterStockItem("Apple Inc.", "Technology");
                    AjouterStockItem("Microsoft Corp.", "Technology");
                    AjouterStockItem("Amazon.com Inc.", "Consumer Cyclical");
                    AjouterStockItem("Tesla Inc.", "Automotive");
                    AjouterStockItem("JPMorgan Chase", "Financial Services");
                    return;
                }

                string[] providers = { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0" };

                foreach (string provider in providers)
                {
                    try
                    {
                        string connectionString = string.Format("Provider={0};Data Source={1};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1\"", provider, dbPath);

                        using (OleDbConnection conn = new OleDbConnection(connectionString))
                        {
                            conn.Open();

                            DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            string sheetName = schemaTable.Rows[0]["TABLE_NAME"].ToString();

                            string query = string.Format("SELECT [Sector], [Company] FROM [{0}]", sheetName);

                            using (OleDbCommand cmd = new OleDbCommand(query, conn))
                            using (OleDbDataReader reader = cmd.ExecuteReader())
                            {
                                System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> sectorToCompanies = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();

                                while (reader.Read())
                                {
                                    string company = "";
                                    string sector = "";

                                    if (reader["Company"] != null && reader["Company"] != DBNull.Value)
                                        company = reader["Company"].ToString();

                                    if (reader["Sector"] != null && reader["Sector"] != DBNull.Value)
                                        sector = reader["Sector"].ToString();

                                    if (!string.IsNullOrWhiteSpace(company))
                                    {
                                        if (string.IsNullOrWhiteSpace(sector))
                                        {
                                            sector = "Other";
                                        }

                                        if (!sectorToCompanies.ContainsKey(sector))
                                        {
                                            sectorToCompanies[sector] = new System.Collections.Generic.List<string>();
                                        }

                                        sectorToCompanies[sector].Add(company);
                                    }
                                }

                                if (sectorToCompanies.Count == 0)
                                {
                                    // Aucun enregistrement valide, utiliser des données de test
                                    AjouterStockItem("Apple Inc.", "Technology");
                                    AjouterStockItem("Microsoft Corp.", "Technology");
                                    AjouterStockItem("Amazon.com Inc.", "Consumer Cyclical");
                                    AjouterStockItem("Tesla Inc.", "Automotive");
                                    AjouterStockItem("JPMorgan Chase", "Financial Services");
                                }
                                else
                                {
                                    foreach (System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>> kvp in sectorToCompanies)
                                    {
                                        AjouterStockSectorHeader(kvp.Key);

                                        foreach (string companyName in kvp.Value)
                                        {
                                            AjouterStockItem(companyName, kvp.Key);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }
                    catch (Exception)
                    {
                        if (provider == providers[providers.Length - 1])
                        {
                            // Utiliser silencieusement les données de test
                            AjouterStockItem("Apple Inc.", "Technology");
                            AjouterStockItem("Microsoft Corp.", "Technology");
                            AjouterStockItem("Amazon.com Inc.", "Consumer Cyclical");
                            AjouterStockItem("Tesla Inc.", "Automotive");
                            AjouterStockItem("JPMorgan Chase", "Financial Services");
                            AjouterStockItem("Alphabet Inc.", "Technology");
                            AjouterStockItem("Meta Platforms", "Technology");
                            AjouterStockItem("Berkshire Hathaway", "Financial Services");
                            return;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Utiliser silencieusement les données de test en cas d'erreur
                AjouterStockItem("Apple Inc.", "Technology");
                AjouterStockItem("Microsoft Corp.", "Technology");
                AjouterStockItem("Amazon.com Inc.", "Consumer Cyclical");
                AjouterStockItem("Tesla Inc.", "Automotive");
                AjouterStockItem("JPMorgan Chase", "Financial Services");
            }
        }

        private void AjouterStockSectorHeader(string sector)
        {
            if (_stocksPanel == null) return;

            Panel headerPanel = new Panel();
            headerPanel.Width = _stocksPanel.ClientSize.Width - 20;
            headerPanel.Height = 40;
            headerPanel.BackColor = Color.Black;
            headerPanel.Margin = new Padding(5, 15, 5, 5);

            Label lblSectorHeader = new Label();
            lblSectorHeader.Text = sector;
            lblSectorHeader.Font = new Font("minecraft", 11, FontStyle.Bold);
            lblSectorHeader.ForeColor = Color.Gold;
            lblSectorHeader.BackColor = Color.Transparent;
            lblSectorHeader.AutoSize = true;
            lblSectorHeader.Location = new Point(10, 10);

            headerPanel.Controls.Add(lblSectorHeader);
            _stocksPanel.Controls.Add(headerPanel);

            if (!_stockHeaders.Contains(sector))
            {
                _stockHeaders.Add(sector);
            }
        }

        private void AjouterStockItem(string company, string sector)
        {
            if (_stocksPanel == null) return;
            
            var itemPanel = new Panel
            {
                Width = _stocksPanel.ClientSize.Width - 30,
                Height = 60,
                BackColor = Color.FromArgb(50, 50, 50),
                Margin = new Padding(5),
                Cursor = Cursors.Hand
            };

            var lblCompany = new Label
            {
                Text = company,
                Font = new Font("minecraft", 10, FontStyle.Bold),
                ForeColor = Color.Gold,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = _stockHeaders.Contains(sector) ? new Point(15, 18) : new Point(15, 10)
            };

            Label lblSector = null;
            if (!_stockHeaders.Contains(sector))
            {
                lblSector = new Label
                {
                    Text = sector,
                    Font = new Font("minecraft", 9, FontStyle.Regular),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(15, 32)
                };
            }

            string assetKey = company;

            itemPanel.Controls.Add(lblCompany);
            if (lblSector != null) itemPanel.Controls.Add(lblSector);

            itemPanel.MouseEnter += (s, e) => 
            {
                if (!_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(80, 80, 80);
                }
            };
            itemPanel.MouseLeave += (s, e) => 
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                }
                else
                {
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
            };
            itemPanel.Click += (s, e) => 
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    _selectedAssets.Remove(assetKey);
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
                else
                {
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        MessageBox.Show(string.Format("Limite atteinte. Vous ne pouvez sélectionner que {0} actif(s) pour {1}.", 
                            _maxSelections, _selectedStrategy), "Limite de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _selectedAssets.Add(assetKey);
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                    
                    // Si toutes les sélections sont faites, aller à la page Period
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                        delayTimer.Interval = 300;
                        delayTimer.Tick += (ts, te) => {
                            delayTimer.Stop();
                            delayTimer.Dispose();
                            AfficherPeriod();
                        };
                        delayTimer.Start();
                    }
                }
            };

            lblCompany.MouseEnter += (s, e) => 
            {
                if (!_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(80, 80, 80);
                }
            };
            lblCompany.MouseLeave += (s, e) => 
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                }
                else
                {
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
            };
            lblCompany.Click += (s, e) => 
            {
                if (_selectedAssets.Contains(assetKey))
                {
                    _selectedAssets.Remove(assetKey);
                    itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                }
                else
                {
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        MessageBox.Show(string.Format("Limite atteinte. Vous ne pouvez sélectionner que {0} actif(s) pour {1}.", 
                            _maxSelections, _selectedStrategy), "Limite de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _selectedAssets.Add(assetKey);
                    itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                    
                    // Si toutes les sélections sont faites, aller à la page Period
                    if (_selectedAssets.Count >= _maxSelections)
                    {
                        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                        delayTimer.Interval = 300;
                        delayTimer.Tick += (ts, te) => {
                            delayTimer.Stop();
                            delayTimer.Dispose();
                            AfficherPeriod();
                        };
                        delayTimer.Start();
                    }
                }
            };

            if (lblSector != null)
            {
                lblSector.MouseEnter += (s, e) => 
                {
                    if (!_selectedAssets.Contains(assetKey))
                    {
                        itemPanel.BackColor = Color.FromArgb(80, 80, 80);
                    }
                };
                lblSector.MouseLeave += (s, e) => 
                {
                    if (_selectedAssets.Contains(assetKey))
                    {
                        itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                    }
                    else
                    {
                        itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                    }
                };
                lblSector.Click += (s, e) => 
                {
                    if (_selectedAssets.Contains(assetKey))
                    {
                        _selectedAssets.Remove(assetKey);
                        itemPanel.BackColor = Color.FromArgb(50, 50, 50);
                    }
                    else
                    {
                        if (_selectedAssets.Count >= _maxSelections)
                        {
                            MessageBox.Show(string.Format("Limite atteinte. Vous ne pouvez sélectionner que {0} actif(s) pour {1}.", 
                                _maxSelections, _selectedStrategy), "Limite de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        _selectedAssets.Add(assetKey);
                        itemPanel.BackColor = Color.FromArgb(100, 100, 150);
                        
                        if (_selectedAssets.Count >= _maxSelections)
                        {
                            System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                            delayTimer.Interval = 300;
                            delayTimer.Tick += (ts, te) => {
                                delayTimer.Stop();
                                delayTimer.Dispose();
                                AfficherPeriod();
                            };
                            delayTimer.Start();
                        }
                    }
                };
            }

            _stocksPanel.Controls.Add(itemPanel);
        }

        private void AfficherPeriod()
        {
            try
            {
                this.Controls.Clear();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                var yearPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Year.png");
                
                var periodBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Black
                };

                if (File.Exists(yearPath))
                {
                    periodBox.Image = Image.FromFile(yearPath);
                }
                
                this.Controls.Add(periodBox);

                // Bouton BACK - EXACTEMENT comme Market (position en bas à gauche)
                _lblBackFromMarket = new Label
                {
                    Text = "Back",
                    AutoSize = false,
                    Size = new Size(100, 40),
                    Location = new Point(70, this.ClientSize.Height - 50),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 14, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                _lblBackFromMarket.MouseEnter += (s, e) =>
                {
                    if (_lblBackFromMarket != null)
                    {
                        _lblBackFromMarket.ForeColor = Color.Gold;
                        _lblBackFromMarket.Font = new Font("minecraft", 16, FontStyle.Bold);
                    }
                };

                _lblBackFromMarket.MouseLeave += (s, e) =>
                {
                    if (_lblBackFromMarket != null)
                    {
                        _lblBackFromMarket.ForeColor = Color.White;
                        _lblBackFromMarket.Font = new Font("minecraft", 14, FontStyle.Bold);
                    }
                };

                _lblBackFromMarket.Click += (s, e) =>
                {
                    if (_periodTextTimer != null)
                    {
                        _periodTextTimer.Stop();
                        _periodTextTimer.Dispose();
                        _periodTextTimer = null;
                    }
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    AfficherMarket();
                };

                periodBox.Controls.Add(_lblBackFromMarket);
                _lblBackFromMarket.BringToFront();

                // Label d'animation
                _periodLabel = new Label
                {
                    Text = "",
                    Location = new Point(150, this.ClientSize.Height - 165),
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("minecraft", 18, FontStyle.Bold)
                };
                periodBox.Controls.Add(_periodLabel);
                _periodLabel.BringToFront();

                // Démarrer l'animation
                _periodCharIndex = 0;
                _periodTextTimer = new Timer();
                _periodTextTimer.Interval = 50;
                _periodTextTimer.Tick += PeriodTextTimer_Tick;
                _periodTextTimer.Start();

                // Créer les 3 boutons - EXACTEMENT comme Market
                int buttonWidth = 750;
                int buttonHeight = 60;
                int leftMargin = 120;
                int centerY = this.ClientSize.Height / 2;
                int spacing = 20;
                int cornerRadius = 34;

                var btn3Y = CreateRoundedLabel("3 YEARS", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY - buttonHeight - spacing), cornerRadius);

                var btn5Y = CreateRoundedLabel("5 YEARS", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY), cornerRadius);

                var btn10Y = CreateRoundedLabel("10 YEARS", buttonWidth, buttonHeight, 
                    new Point(leftMargin, centerY + buttonHeight + spacing), cornerRadius);

                // Effets hover - fond blanc et texte noir (comme Market)
                btn3Y.MouseEnter += (s, e) => {
                    btn3Y.BackColor = Color.White;
                    btn3Y.ForeColor = Color.Black;
                };
                btn3Y.MouseLeave += (s, e) => {
                    btn3Y.BackColor = Color.Transparent;
                    btn3Y.ForeColor = Color.White;
                };

                btn5Y.MouseEnter += (s, e) => {
                    btn5Y.BackColor = Color.White;
                    btn5Y.ForeColor = Color.Black;
                };
                btn5Y.MouseLeave += (s, e) => {
                    btn5Y.BackColor = Color.Transparent;
                    btn5Y.ForeColor = Color.White;
                };

                btn10Y.MouseEnter += (s, e) => {
                    btn10Y.BackColor = Color.White;
                    btn10Y.ForeColor = Color.Black;
                };
                btn10Y.MouseLeave += (s, e) => {
                    btn10Y.BackColor = Color.Transparent;
                    btn10Y.ForeColor = Color.White;
                };

                // Clics
                btn3Y.Click += (s, e) => SelectionnerPeriode("3Y");
                btn5Y.Click += (s, e) => SelectionnerPeriode("5Y");
                btn10Y.Click += (s, e) => SelectionnerPeriode("10Y");

                periodBox.Controls.Add(btn3Y);
                periodBox.Controls.Add(btn5Y);
                periodBox.Controls.Add(btn10Y);
                btn3Y.BringToFront();
                btn5Y.BringToFront();
                btn10Y.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Erreur lors du chargement de la page Period :\n{0}", ex.Message),
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PeriodTextTimer_Tick(object sender, EventArgs e)
        {
            if (_periodCharIndex < _periodText.Length)
            {
                _periodLabel.Text += _periodText[_periodCharIndex];
                _periodCharIndex++;
            }
            else
            {
                _periodTextTimer.Stop();
            }
        }

        private void SelectionnerPeriode(string periode)
        {
            MessageBox.Show(string.Format("Période sélectionnée: {0}\nStratégie: {1}\nActifs: {2}",
                periode, _selectedStrategy, string.Join(", ", _selectedAssets.ToArray())),
                "Récapitulatif", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}