namespace Piškvorky
{
    public partial class Form1 : Form
    {

        private const int DefaultFontSize = 18;                 // Velikost písma X/O na herní desce

        private TicTacToeGame? _game;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)                     // Nastavení limitů
        {
            cmbHerniRezim.Items.Add("3 vítězné");
            cmbHerniRezim.Items.Add("4 vítězné");
            cmbHerniRezim.Items.Add("5 vítězných");

            nudVelikost.Minimum = TicTacToeGame.MinBoardSize;
            nudVelikost.Maximum = TicTacToeGame.MaxBoardSize;


            cmbHerniRezim.SelectedIndex = 0;

            UpdateSettingsValidation();
        }

        private void btnSpustitHru_Click(object sender, EventArgs e)            // načtení nastavení z UI při spuštění hry
        {
            UpdateSettingsValidation();
            if (!btnSpustitHru.Enabled)
                return;

            int winLength = GetWinLengthFromUi();                                             
            int boardSize = GetBoardSizeFromUi();

            _game = new TicTacToeGame(boardSize, winLength);

            CreateGridUi(boardSize);                                        // Vykreslení mřížky

            pnlNastaveni.Visible = false;
            pnlHra.Visible = true;
        }

        private int GetWinLengthFromUi()                                
        {
            return cmbHerniRezim.SelectedIndex switch
            {
                0 => 3,
                1 => 4,
                2 => 5,
                _ => 3
            };
        }

        private int GetBoardSizeFromUi()
        {
            return (int)nudVelikost.Value;
        }

        private void CreateGridUi(int boardSize)
        {
            tblGrid.Controls.Clear();
            tblGrid.RowStyles.Clear();
            tblGrid.ColumnStyles.Clear();

            tblGrid.RowCount = boardSize;
            tblGrid.ColumnCount = boardSize;

            for (int i = 0; i < boardSize; i++)
            {
                tblGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / boardSize));
                tblGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / boardSize));
            }

            for (int r = 0; r < boardSize; r++)
            {
                for (int c = 0; c < boardSize; c++)
                {
                    var btn = new Button
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        Font = new Font(FontFamily.GenericSansSerif, DefaultFontSize, FontStyle.Bold),
                        Tag = (r, c)
                    };

                    btn.Click += GridCellButton_Click;
                    tblGrid.Controls.Add(btn, c, r);
                }
            }
        }

        private void DisableGridUi()                                                            // blok tlačítek po konci hry
        {
            foreach (Control ctrl in tblGrid.Controls)
            {
                if (ctrl is Button b)
                    b.Enabled = false;
            }
        }

        private void GridCellButton_Click(object? sender, EventArgs e)                            // kliknutí na políčko -> provedení tahu -> aktualizace UI
        {                                                                                         // Po tahu zkontroluje výhru nebo remízu a případně ukončí hru
            if (_game == null)
                return;

            Button btn = (Button)sender!;
            var (row, col) = ((int, int))btn.Tag;

            if (!_game.TryMakeMove(row, col))
                return;

            btn.Text = _game.GetCell(row, col) switch
            {
                Player.X => "X",
                Player.O => "O",
                _ => ""
            };

            if (_game.Winner != Player.None)
            {
                MessageBox.Show($"Vyhrál hráč {_game.Winner}!", "Konec hry");
                DisableGridUi();
                return;
            }

            if (_game.IsDraw)
            {
                MessageBox.Show("Remíza!", "Konec hry");
                DisableGridUi();
            }
        }

        private void UpdateSettingsValidation()                                               // Validace nastavení           
        {
            int winLength = GetWinLengthFromUi();
            int boardSize = GetBoardSizeFromUi();

            btnSpustitHru.Enabled = boardSize >= winLength;
        }

        private void btnZpet_Click(object sender, EventArgs e)                                 // Návrat do menu a zrušení hry
        {
            pnlHra.Visible = false;
            pnlNastaveni.Visible = true;

            tblGrid.Controls.Clear();
            _game = null;
        }

        

        private void nudVelikost_ValueChanged(object sender, EventArgs e)
        {
            UpdateSettingsValidation();
        }

        private void cmbHerniRezim_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSettingsValidation();
        }
    }
}


