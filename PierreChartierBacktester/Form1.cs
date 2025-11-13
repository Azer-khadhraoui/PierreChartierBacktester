using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using System.IO;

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
    private Label _lblNext;

        // Images du menu
    private Image _imgMenuBackground;
    private Image _imgNext;
    private PictureBox _btnNext;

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
        private Label _btnNextArrow;

        // --- Variables pour l'animation Market ---
        private Timer _marketTextTimer;
        private Label _marketLabel;
        private int _marketCharIndex = 0;
        private readonly string _marketText = "Which market will you be\n\ntrading in?";
        private Label _lblBackFromMarket;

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
            _imgNext = ChargerImage("nextbutton.png");

            // Essayer aussi les variantes de casse PascalCase (au cas où)
            if (_imgMenuBackground == null) _imgMenuBackground = ChargerImage("MenuBackground.png");
            if (_imgNext == null) _imgNext = ChargerImage("NextButton.png");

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
                _lblAbout.Click += (s, e) => MessageBox.Show("Pierre Chartier Backtester\nBuild demo menu.", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                // Bouton NEXT stylisé avec effet brillant
                _lblNext = new Label
                {
                    Text = "→",
                    AutoSize = false,
                    Size = new Size(80, 80),
                    BackColor = Color.FromArgb(30, 30, 30),
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 36f, FontStyle.Bold, GraphicsUnit.Point),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand,
                    Parent = _menuBackground,
                    BorderStyle = BorderStyle.None
                };
                
                // Effet brillant au survol
                _lblNext.MouseEnter += (s, e) => {
                    _lblNext.BackColor = Color.FromArgb(50, 50, 50);
                    _lblNext.ForeColor = Color.Yellow;
                    _lblNext.Font = new Font("Segoe UI", 42f, FontStyle.Bold, GraphicsUnit.Point);
                };
                _lblNext.MouseLeave += (s, e) => {
                    _lblNext.BackColor = Color.FromArgb(30, 30, 30);
                    _lblNext.ForeColor = Color.Gold;
                    _lblNext.Font = new Font("Segoe UI", 36f, FontStyle.Bold, GraphicsUnit.Point);
                };
                
                _lblNext.Click += (s, e) => LancerApplication();
                this.Controls.Add(_lblNext);

               

                _menuBackground.SendToBack();
                _lblStart.BringToFront();
                _lblAbout.BringToFront();
                _lblQuit.BringToFront();
                if (_lblNext != null) _lblNext.BringToFront();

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
                about.Click += (s, e) => MessageBox.Show("Pierre Chartier Backtester\nBuild demo menu.", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            // Positionnement de la flèche Next en bas-droite si présente
            if (_btnNext != null && _btnNext.Visible)
            {
                int nextSize = Math.Max(42, Math.Min((int)(w * 0.08), 96));
                _btnNext.Size = new Size(nextSize, nextSize);
                int margin = Math.Max(12, (int)(nextSize * 0.18));
                _btnNext.Location = new Point(w - nextSize - margin, h - nextSize - margin);
            }

            // Positionnement du label NEXT (texte) si présent
            if (_lblNext != null && _lblNext.Visible)
            {
                int nextW = Math.Max(90, Math.Min((int)(w * 0.18), 160));
                int nextH = Math.Max(36, Math.Min((int)(nextW * 0.5), 70));
                int margin = 16;
                _lblNext.Size = new Size(nextW, nextH);
                _lblNext.Location = new Point(w - nextW - margin, h - nextH - margin);
                _lblNext.TextAlign = ContentAlignment.MiddleCenter;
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
            if (_btnNext != null) _btnNext.Visible = false;
            if (_lblStart != null) _lblStart.Visible = false;
            if (_lblAbout != null) _lblAbout.Visible = false;
            if (_lblQuit != null) _lblQuit.Visible = false;
            if (_lblNext != null) _lblNext.Visible = false;
        }

        private void AfficherMenu()
        {
            if (_menuBackground != null) _menuBackground.Visible = true;
            if (_lblStart != null) _lblStart.Visible = true;
            if (_lblAbout != null) _lblAbout.Visible = true;
            if (_lblQuit != null) _lblQuit.Visible = true;
            if (_lblNext != null) _lblNext.Visible = true;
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
                    MessageBox.Show($"Welcome.png introuvable dans :\n{AppDomain.CurrentDomain.BaseDirectory}", 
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

                // Créer un bouton "Back" en bas à gauche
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
                    _welcomeTextTimer?.Stop();
                    welcomeBox.Visible = false;
                    _welcomeLabel = null;
                    _lblBackFromWelcome = null;
                    AfficherMenu();
                };

                welcomeBox.Controls.Add(_lblBackFromWelcome);
                _lblBackFromWelcome.BringToFront();

                // Créer le bouton flèche pour aller à Strategy
                _btnNextArrow = new Label
                {
                    Text = "→",
                    AutoSize = false,
                    Size = new Size(80, 80),
                    BackColor = Color.FromArgb(30, 30, 30),
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 36f, FontStyle.Bold, GraphicsUnit.Point),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand,
                    Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 100)
                };
                
                // Effet brillant au survol
                _btnNextArrow.MouseEnter += (s, e) => {
                    _btnNextArrow.BackColor = Color.FromArgb(50, 50, 50);
                    _btnNextArrow.ForeColor = Color.Yellow;
                    _btnNextArrow.Font = new Font("minecraft", 42f, FontStyle.Bold, GraphicsUnit.Point);
                };
                _btnNextArrow.MouseLeave += (s, e) => {
                    _btnNextArrow.BackColor = Color.FromArgb(30, 30, 30);
                    _btnNextArrow.ForeColor = Color.Gold;
                    _btnNextArrow.Font = new Font("minecraft", 36f, FontStyle.Bold, GraphicsUnit.Point);
                };
                
                _btnNextArrow.Click += (s, e) => AfficherStrategy();
                welcomeBox.Controls.Add(_btnNextArrow);
                _btnNextArrow.BringToFront();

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
                MessageBox.Show($"Erreur lors du chargement de Welcome.png :\n{ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WelcomeText_Tick(object sender, EventArgs e)
        {
            if (_welcomeLabel == null)
            {
                _welcomeTextTimer?.Stop();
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
                    MessageBox.Show($"Strategy.png introuvable dans :\n{AppDomain.CurrentDomain.BaseDirectory}", 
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
                    _strategyTextTimer?.Stop();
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
                btnPairsTrading.Click += (s, e) => AfficherMarket();
                btnMovingAverage.Click += (s, e) => AfficherMarket();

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
                MessageBox.Show($"Erreur lors du chargement de Strategy.png :\n{ex.Message}", 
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
                    MessageBox.Show($"Market.png introuvable dans :\n{AppDomain.CurrentDomain.BaseDirectory}", 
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
                    _marketTextTimer?.Stop();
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

                var btnETF = CreateRoundedLabel("ETF", buttonWidth, buttonHeight, 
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

                // Clics - à implémenter selon vos besoins
                btnETF.Click += (s, e) => MessageBox.Show("ETF sélectionné!");
                btnIndex.Click += (s, e) => MessageBox.Show("INDEX sélectionné!");
                btnStocks.Click += (s, e) => MessageBox.Show("STOCKS sélectionné!");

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
                MessageBox.Show($"Erreur lors du chargement de Market.png :\n{ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StrategyText_Tick(object sender, EventArgs e)
        {
            if (_strategyLabel == null)
            {
                _strategyTextTimer?.Stop();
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
                _marketTextTimer?.Stop();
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
    }
}