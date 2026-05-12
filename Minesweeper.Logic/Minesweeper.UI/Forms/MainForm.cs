using Minesweeper.Logic;
using Minesweeper.Logic.Fields;
using Minesweeper.UI.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Minesweeper.UI.Forms
{
    public class MainForm : Form
    {
        private const int Rows = 9;
        private const int Cols = 9;
        private const int Mines = 10;
        private const int ButtonSize = 30;

        private GameBoard board;
        private FieldButton[,] buttons;

        private Button resetButton;
        private Label mineCountLabel;
        private Panel gridPanel;

        public MainForm()
        {
            Text = "Saper";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Silver;

            BuildUI();
            StartNewGame();
        }

        private void BuildUI()
        {
            var topPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Top,
                BackColor = Color.Silver
            };

            mineCountLabel = new Label
            {
                Font = new Font("Courier New", 16, FontStyle.Bold),
                ForeColor = Color.Red,
                BackColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = 60,
                Height = 34,
                Left = 10,
                Top = 8
            };

            resetButton = new Button
            {
                Text = "😊",
                Font = new Font("Segoe UI Emoji", 14),
                Width = 40,
                Height = 36,
                Top = 7,
                FlatStyle = FlatStyle.Flat
            };
            resetButton.Click += (s, e) => StartNewGame();

            topPanel.Controls.Add(mineCountLabel);
            topPanel.Controls.Add(resetButton);

            gridPanel = new Panel
            {
                Width = Cols * ButtonSize,
                Height = Rows * ButtonSize,
                Top = 50,
                Left = 0,
                BackColor = Color.Silver
            };

            Controls.Add(topPanel);
            Controls.Add(gridPanel);

            ClientSize = new Size(Cols * ButtonSize, Rows * ButtonSize + 50);
        }

        private void StartNewGame()
        {
            gridPanel.Controls.Clear();

            board = new GameBoard(Rows, Cols, Mines);

            board.OnFieldRevealed += UpdateButton;
            board.OnGameWon += HandleGameWon;
            board.OnGameLost += HandleGameLost;

            buttons = new FieldButton[Rows, Cols];

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    var btn = new FieldButton(r, c)
                    {
                        Left = c * ButtonSize,
                        Top = r * ButtonSize,
                        BackColor = Color.LightGray
                    };

                    btn.MouseUp += OnFieldButtonClick;
                    buttons[r, c] = btn;
                    gridPanel.Controls.Add(btn);
                }
            }

            resetButton.Text = "😊";
            UpdateMineCounter();
        }

        private void OnFieldButtonClick(object sender, MouseEventArgs e)
        {
            if (board.IsGameOver) return;

            var btn = (FieldButton)sender;

            if (e.Button == MouseButtons.Left)
                board.RevealField(btn.Row, btn.Col);
            else if (e.Button == MouseButtons.Right)
            {
                board.ToggleFlag(btn.Row, btn.Col);
                RefreshFlagDisplay(btn.Row, btn.Col);
                UpdateMineCounter();
            }
        }

        private void UpdateButton(int row, int col)
        {
            var btn = buttons[row, col];
            var field = board.GetField(row, col);

            if (field.IsMine)
            {
                btn.Text = "💣";
                btn.BackColor = field.IsRevealed ? Color.Red : Color.LightGray;
                return;
            }

            var safeField = (SafeField)field;
            btn.BackColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;

            if (safeField.AdjacentMines > 0)
            {
                btn.Text = safeField.AdjacentMines.ToString();
                btn.ForeColor = GetNumberColor(safeField.AdjacentMines);
            }
            else
            {
                btn.Text = "";
            }
        }

        private void RefreshFlagDisplay(int row, int col)
        {
            var btn = buttons[row, col];
            var field = board.GetField(row, col);

            if (!field.IsRevealed)
                btn.Text = field.IsFlagged ? "🚩" : "";
        }

        private void HandleGameWon()
        {
            resetButton.Text = "😎";
            MessageBox.Show("Gratulacje! Wygrałeś! 🎉", "Wygrana",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HandleGameLost()
        {
            resetButton.Text = "😵";
            MessageBox.Show("Boom! Przegrałeś! 💥", "Koniec gry",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void UpdateMineCounter()
        {
            mineCountLabel.Text = board.RemainingMines.ToString("D3");

            resetButton.Left = (ClientSize.Width - resetButton.Width) / 2;
        }

        private Color GetNumberColor(int number)
        {
            return number switch
            {
                1 => Color.Blue,
                2 => Color.Green,
                3 => Color.Red,
                4 => Color.DarkBlue,
                5 => Color.DarkRed,
                6 => Color.Teal,
                7 => Color.Black,
                8 => Color.Gray,
                _ => Color.Black
            };
        }
    }
}