using System;
using System.Drawing;
using System.Windows.Forms;
using MilitaryShooter.Core;
using MilitaryShooter.Entities;

namespace MilitaryShooter.Forms
{
    public partial class GameForm : Form
    {
        private Timer _gameTimer;
        private DateTime _lastTick;
        private GameManager _gameManager;

        private bool _keyW, _keyA, _keyS, _keyD;
        private Point _mousePosition;
        private bool _isMouseDown;

        // Cache the tile sheet map background
        private Image _backgroundMap;

        public GameForm()
        {
            InitializeForm();
            InitializeGame();
            StartGameLoop();
        }

        private void InitializeForm()
        {
            this.Text = "Military Shooter";
            this.ClientSize = new Size(1280, 720);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.Black;

            var canvas = new DoubleBufferedPanel();
            canvas.Dock = DockStyle.Fill;
            canvas.Paint += Canvas_Paint;
            canvas.MouseMove += Canvas_MouseMove;
            this.Controls.Add(canvas);

            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;
            this.KeyPreview = true;

            canvas.MouseDown += Canvas_MouseDown;
            canvas.MouseUp += Canvas_MouseUp;
        }

        private void InitializeGame()
        {
            _backgroundMap = Properties.Resources.TileSheet;

            // Allocate the window size properties directly inside manager scope
            _gameManager = new GameManager(ClientSize.Width, ClientSize.Height);

            if (_backgroundMap != null)
            {
                _gameManager.MapWidth = _backgroundMap.Width;
                _gameManager.MapHeight = _backgroundMap.Height;
            }

            // Notice: We do NOT create a player or enemies here anymore! 
            // GameManager.StartNewGame() handles that when the user hits Enter.

            _lastTick = DateTime.Now;
        }
        private void StartGameLoop()
        {
            _gameTimer = new Timer();
            _gameTimer.Interval = 16;
            _gameTimer.Tick += GameLoop_Tick;
            _gameTimer.Start();
        }

        private void GameLoop_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            float deltaTime = (float)(now - _lastTick).TotalSeconds;
            _lastTick = now;

            if (_gameManager.Player != null)
            {
                _gameManager.Player.SetInput(_keyW, _keyA, _keyS, _keyD, _isMouseDown, _mousePosition, _gameManager.Camera);
            }

            _gameManager.Tick(deltaTime);
            this.Invalidate(true);
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // FIX 1: Allow the background tilemap to draw during Playing, Paused, AND Game Over states
            if (_gameManager.State == GameState.Playing ||
                _gameManager.State == GameState.Paused ||
                _gameManager.State == GameState.GameOver)
            {
                g.Clear(Color.FromArgb(30, 40, 20));
                if (_backgroundMap != null)
                {
                    PointF mapScreenPos = _gameManager.Camera.WorldToScreen(0, 0);
                    g.DrawImage(_backgroundMap, mapScreenPos.X, mapScreenPos.Y, _backgroundMap.Width, _backgroundMap.Height);
                }
            }

            _gameManager.Render(g);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            _mousePosition = e.Location;
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            // 1. Intercept Global State Control Inputs
            if (_gameManager.State == GameState.StartMenu && e.KeyCode == Keys.Enter)
            {
                _gameManager.StartNewGame();
                return;
            }

            if (_gameManager.State == GameState.GameOver && e.KeyCode == Keys.R)
            {
                _gameManager.StartNewGame();


                return;
            }

            // 2. Standard Gameplay Input Polling Matrix
            switch (e.KeyCode)
            {
                case Keys.W: _keyW = true; break;
                case Keys.A: _keyA = true; break;
                case Keys.S: _keyS = true; break;
                case Keys.D: _keyD = true; break;
                case Keys.Escape:
                    if (_gameManager.State == GameState.Playing) _gameManager.State = GameState.Paused;
                    else if (_gameManager.State == GameState.Paused) _gameManager.State = GameState.Playing;
                    break;
            }
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W: _keyW = false; break;
                case Keys.A: _keyA = false; break;
                case Keys.S: _keyS = false; break;
                case Keys.D: _keyD = false; break;
            }
        }

        public class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                              ControlStyles.UserPaint |
                              ControlStyles.OptimizedDoubleBuffer, true);
            }
        }
        private void Canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) _isMouseDown = true;
        }

        private void Canvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) _isMouseDown = false;
        }
    }
}