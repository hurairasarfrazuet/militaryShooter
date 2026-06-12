using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace MilitaryShooter.Core
{
    public static class SoundManager
    {
        // Import native Windows multimedia API to play MP3 audio concurrently
        [DllImport("winmm.dll")]
        private static extern long mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr winHandle);

        private static bool _isInitialized = false;

        // Audio pool configuration for rapid weapon firing sounds (prevents cutting off overlapping shots)
        private static int _shootPoolSize = 5;
        private static int _currentShootIndex = 0;

        /// <summary>
        /// Extracts all MP3 resource streams to your temporary system directories 
        /// and maps them to clean independent Windows MCI lanes.
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            try
            {
                string tempDir = Path.GetTempPath();

                // 1. Extract and open the Background Music tracks (using your explicit names)
                string bgmPath = ExtractResource(Properties.Resources.bgm, Path.Combine(tempDir, "bgm.mp3"));
                mciSendString($"open \"{bgmPath}\" type mpegvideo alias bgm", null, 0, IntPtr.Zero);

                string goPath = ExtractResource(Properties.Resources.gameover_bgm, Path.Combine(tempDir, "military_shooter_gameover.mp3"));
                mciSendString($"open \"{goPath}\" type mpegvideo alias gameover_bgm", null, 0, IntPtr.Zero);

                // 2. Extract and open single-lane sound effects (Explosion and Healing)
                //string explosionPath = ExtractResource(Properties.Resources.explosion, Path.Combine(tempDir, "military_shooter_explosion.mp3"));
                //mciSendString($"open \"{explosionPath}\" type mpegvideo alias sfx_explosion", null, 0, IntPtr.Zero);

                //string healPath = ExtractResource(Properties.Resources.heal, Path.Combine(tempDir, "military_shooter_heal.mp3"));
                //mciSendString($"open \"{healPath}\" type mpegvideo alias sfx_heal", null, 0, IntPtr.Zero);

                // 3. Extract and generate a multi-channel pool for rapid-fire weapon audio
                string shootPath = ExtractResource(Properties.Resources.shoot, Path.Combine(tempDir, "military_shooter_shoot.mp3"));
                for (int i = 0; i < _shootPoolSize; i++)
                {
                    mciSendString($"open \"{shootPath}\" type mpegvideo alias sfx_shoot_{i}", null, 0, IntPtr.Zero);
                }

                _isInitialized = true;
            }
            catch (Exception)
            {
                // Safe-fallback to prevent file-lock issues from halting game execution
            }
        }

        /// <summary>
        /// Core resource helper to read compiled UnmanagedMemoryStreams safely into temporary folders.
        /// </summary>
        private static string ExtractResource(UnmanagedMemoryStream resourceStream, string targetPath)
        {
            if (resourceStream == null) return targetPath;

            try
            {
                using (resourceStream)
                using (FileStream fileStream = new FileStream(targetPath, FileMode.Create, FileAccess.Write))
                {
                    resourceStream.CopyTo(fileStream);
                }
            }
            catch (Exception)
            {
                // If the temporary file is already created and streaming, reuse it cleanly
            }
            return targetPath;
        }

        // --- 🎵 MUSIC CONTROLS ---
        public static void PlayBGM()
        {
            if (!_isInitialized) Initialize();
            mciSendString("play bgm repeat from 0", null, 0, IntPtr.Zero);
        }

        public static void StopBGM()
        {
            mciSendString("stop bgm", null, 0, IntPtr.Zero);
        }

        public static void PlayGameOverBGM()
        {
            StopBGM(); // Instantly stops standard music track layout
            if (!_isInitialized) Initialize();
            mciSendString("play gameover_bgm repeat from 0", null, 0, IntPtr.Zero);
        }

        public static void StopGameOverBGM()
        {
            mciSendString("stop gameover_bgm", null, 0, IntPtr.Zero);
        }

        // --- 🔊 SOUND EFFECT CONTROLS (Multi-Channel Mixing) ---
        public static void PlayShoot()
        {
            if (!_isInitialized) Initialize();

            // Select next available audio pool block so multi-projectiles sound crisp
            string currentAlias = $"sfx_shoot_{_currentShootIndex}";

            mciSendString($"stop {currentAlias}", null, 0, IntPtr.Zero);
            mciSendString($"play {currentAlias} from 0", null, 0, IntPtr.Zero);
            mciSendString($"set {currentAlias} volume to 1000", null, 0, IntPtr.Zero);

            _currentShootIndex = (_currentShootIndex + 1) % _shootPoolSize;
        }

        public static void PlayExplosion()
        {
            //if (!_isInitialized) Initialize();
            //mciSendString("stop sfx_explosion", null, 0, IntPtr.Zero);
            //mciSendString("play sfx_explosion from 0", null, 0, IntPtr.Zero);
        }

        public static void PlayHeal()
        {
            //if (!_isInitialized) Initialize();
            //mciSendString("stop sfx_heal", null, 0, IntPtr.Zero);
            //mciSendString("play sfx_heal from 0", null, 0, IntPtr.Zero);
        }
    }
}