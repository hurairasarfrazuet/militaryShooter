using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using MilitaryShooter.Entities;

namespace MilitaryShooter.Core
{
    // Added StartMenu to track game phases
    public enum GameState { StartMenu, Playing, Paused, GameOver }

    public class GameManager
    {
        public static GameManager Instance { get; private set; }
        public GameState State { get; set; } = GameState.StartMenu; // Defaults to menu
        public Camera Camera { get; private set; }
        public Player Player { get; private set; }

        // Map dimensions cached to safely spawn a fresh player upon resetting
        public float MapWidth { get; set; } = 2000f;
        public float MapHeight { get; set; } = 2000f;
        public int Score { get; private set; }

        private List<GameObject> _objects = new List<GameObject>();
        private List<GameObject> _toAdd = new List<GameObject>();

        private int _currentWave = 1;
        private Random _random = new Random();
        private int _viewWidth, _viewHeight;

        public GameManager(int viewWidth, int viewHeight)
        {
            Instance = this;
            _viewWidth = viewWidth;
            _viewHeight = viewHeight;
            Camera = new Camera(viewWidth, viewHeight);
        }

        // Handles starting or restarting a fresh gameplay run
        public void StartNewGame()
        {
            _objects.Clear();
            _toAdd.Clear();
            _currentWave = 1;
            Score = 0;

            SoundManager.StopGameOverBGM();
            SoundManager.PlayBGM();

            // Instantiate a fresh player object right in the middle
            Player = new Player(500, 500);
            Player.MapWidth = MapWidth;
            Player.MapHeight = MapHeight;
            _objects.Add(Player);

            // Configure Camera settings
            Camera.MapWidth = MapWidth;
            Camera.MapHeight = MapHeight;

            // Spawn the initial operational wave squad
            SpawnWave(3);

            State = GameState.Playing;
        }
        public void AddScore(int amount)
        {
            Score += amount;
        }
        public void AddObject(GameObject obj)
        {
            _toAdd.Add(obj);
        }

        public void Tick(float deltaTime)
        {
            if (State != GameState.Playing) return;

            // 1. Merge newly spawned entities (bullets, health packs) into active memory
            _objects.AddRange(_toAdd);
            _toAdd.Clear();

            // 2. UPDATE LOGIC: Run this EXACTLY ONCE per frame to keep game speed perfect
            foreach (var obj in _objects)
            {
                obj.Update(deltaTime);
            }

            // 3. SCORE MANAGEMENT: Track enemies that died during this exact frame
            // We catch them here right before they are permanently erased from the list
            foreach (var obj in _objects)
            {
                if (!obj.IsAlive && obj is Enemy)
                {
                    AddScore(100); // Awards 100 points per kill
                }
            }

            // 4. HEALTH PACK COLLECTION PROCESSING
            if (Player != null && Player.IsAlive)
            {
                foreach (var pack in GetAll<HealthPack>())
                {
                    // Leverage your base class built-in collision physics check!
                    if (Player.CollidesWith(pack))
                    {
                        if (Player.Health < Player.MaxHealth)
                        {
                            Player.Health = Math.Min(Player.MaxHealth, Player.Health + pack.HealAmount);
                            pack.IsAlive = false; // Flagged to be cleared out next frame
                            AddScore(50);         // Bonus collection score points

                            SoundManager.PlayHeal();
                        }
                    }
                }
            }

            // 5. CLEANUP PASS: Safely drop all dead entities out of RAM
            _objects.RemoveAll(o => !o.IsAlive);

            // 6. DEFEAT CONDITION: If the player was destroyed this tick, trigger Game Over
            if (Player != null && !Player.IsAlive)
            {
                State = GameState.GameOver;
                SoundManager.PlayGameOverBGM();
                return;
            }

            // 7. ENDLESS WAVE SYSTEM
            var activeEnemies = GetAll<Enemy>();
            if (!activeEnemies.Any())
            {
                _currentWave++;
                int enemySpawnCount = 1 + (_currentWave * 2);
                SpawnWave(enemySpawnCount);
            }

            // 8. CAMERA SYSTEM: Snap camera viewport to focus on player center coordinates
            if (Player != null)
            {
                Camera.Follow(Player.Center.X, Player.Center.Y);
            }
        }

        public void Render(Graphics g)
        {
            if (State == GameState.StartMenu)
            {
                DrawStartMenu(g);
                return;
            }

            // Draw the active game world objects (Player, Bullets, Enemies)
            foreach (var obj in _objects)
                obj.Draw(g, Camera);

            DrawWaveHUD(g);

            // State overlays on top of the active map view
            if (State == GameState.Paused)
            {
                DrawPauseScreen(g);
            }
            else if (State == GameState.GameOver)
            {
                DrawGameOverScreen(g);
            }
        }

        // OOP UI Component: Render a clean Pause screen overlay
        private void DrawPauseScreen(Graphics g)
        {
            using (Brush dimBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(dimBrush, 0, 0, _viewWidth, _viewHeight);
            }

            using (Font pauseFont = new Font("Impact", 50, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 16, FontStyle.Regular))
            {
                string mainLine = "GAME PAUSED";
                string subLine = "PRESS [ESC] TO RESUME OPERATION";

                SizeF mainSize = g.MeasureString(mainLine, pauseFont);
                SizeF subSize = g.MeasureString(subLine, subFont);

                g.DrawString(mainLine, pauseFont, Brushes.White, (_viewWidth - mainSize.Width) / 2f, _viewHeight / 2f - 50);
                g.DrawString(subLine, subFont, Brushes.LightGray, (_viewWidth - subSize.Width) / 2f, _viewHeight / 2f + 30);
            }
        }

        private void SpawnWave(int count)
        {
            if (Player == null) return;

            for (int i = 0; i < count; i++)
            {
                float spawnX, spawnY;
                double distanceToPlayer;

                do
                {
                    spawnX = (float)_random.Next(100, (int)MapWidth - 100);
                    spawnY = (float)_random.Next(100, (int)MapHeight - 100);

                    float dx = spawnX - Player.Center.X;
                    float dy = spawnY - Player.Center.Y;
                    distanceToPlayer = Math.Sqrt(dx * dx + dy * dy);

                } while (distanceToPlayer < 400);

                AddObject(new GruntEnemy(spawnX, spawnY));
            }
        }

        private void DrawWaveHUD(Graphics g)
        {
            using (Font hudFont = new Font("Segoe UI", 16, FontStyle.Bold))
            {
                string waveText = $"WAVE: {_currentWave}";
                g.DrawString(waveText, hudFont, Brushes.White, 20, 20);

                if (Player != null)
                {
                    string hpText = $"HEALTH: {Player.Health} / {Player.MaxHealth}";
                    Brush hpBrush = Player.Health > 30 ? Brushes.LimeGreen : Brushes.Crimson;
                    g.DrawString(hpText, hudFont, hpBrush, 20, 50);
                }
                string scoreText = $"SCORE: {Score:D6}"; // Formats as 000150
                SizeF scoreSize = g.MeasureString(scoreText, hudFont);
                g.DrawString(scoreText, hudFont, Brushes.Gold, _viewWidth - scoreSize.Width - 20, 20);
                string debugText = $"ACTIVE PACKS: {GetAll<HealthPack>().Count()}";
                g.DrawString(debugText, hudFont, Brushes.Cyan, 20, 80); // Draws right under health
            }
        }

        // UI View Paint: Title Screen Layout
        private void DrawStartMenu(Graphics g)
        {
            g.Clear(Color.FromArgb(20, 25, 20)); // Sleek dark tactical background

            using (Font titleFont = new Font("Impact", 50, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 18, FontStyle.Regular))
            {
                string title = "MILITARY SHOOTER";
                string prompt = "PRESS [ENTER] TO DEPLOY INTO COMBAT";
                string controls = "Controls: W/A/S/D to move relative to mouse | Left Click to Fire";

                // Perfect Screen-Center Math Calculations
                SizeF titleSize = g.MeasureString(title, titleFont);
                SizeF promptSize = g.MeasureString(prompt, subFont);
                SizeF controlsSize = g.MeasureString(controls, subFont);

                g.DrawString(title, titleFont, Brushes.DarkGreen, (_viewWidth - titleSize.Width) / 2f + 4, (_viewHeight / 2f - 80) + 4); // Drop Shadow effect
                g.DrawString(title, titleFont, Brushes.LimeGreen, (_viewWidth - titleSize.Width) / 2f, _viewHeight / 2f - 80);

                g.DrawString(prompt, subFont, Brushes.White, (_viewWidth - promptSize.Width) / 2f, _viewHeight / 2f + 20);
                g.DrawString(controls, subFont, Brushes.Gray, (_viewWidth - controlsSize.Width) / 2f, _viewHeight / 2f + 100);
            }
        }

        // UI View Paint: Game Over Layout Overlaid on top of the map
        private void DrawGameOverScreen(Graphics g)
        {
            // Dim the action behind a translucent black overlay pane
            using (Brush dimBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            {
                g.FillRectangle(dimBrush, 0, 0, _viewWidth, _viewHeight);
            }

            using (Font loseFont = new Font("Impact", 60, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 20, FontStyle.Bold))
            {
                string mainLine = "WIA: SOLDIER DOWN";
                string statsLine = $"YOU SURVIVED UNTIL WAVE {_currentWave}";
                string scoreLine = $"YOUR SCORE IS: {Score}";
                string retryLine = "PRESS [R] TO REDEPLOY";

                SizeF mainSize = g.MeasureString(mainLine, loseFont);
                SizeF statsSize = g.MeasureString(statsLine, subFont);
                SizeF retrySize = g.MeasureString(retryLine, subFont);
                SizeF scoreSize = g.MeasureString(scoreLine, subFont);

                g.DrawString(mainLine, loseFont, Brushes.Crimson, (_viewWidth - mainSize.Width) / 2f, _viewHeight / 2f - 100);
                g.DrawString(statsLine, subFont, Brushes.White, (_viewWidth - statsSize.Width) / 2f, _viewHeight / 2f + 10);
                g.DrawString(scoreLine, subFont, Brushes.White, (_viewWidth - scoreSize.Width) / 2f, _viewHeight / 2f + 40);
                g.DrawString(retryLine, subFont, Brushes.Orange, (_viewWidth - retrySize.Width) / 2f, _viewHeight / 2f + 70);
            }
        }

        public IEnumerable<T> GetAll<T>() where T : GameObject
        {
            return _objects.OfType<T>();
        }
    }
}