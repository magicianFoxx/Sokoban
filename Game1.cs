using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;

namespace Sokoban
{
    public class Game1 : Game
    {
        // =========================
        // Core MonoGame objects
        // =========================
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        SpriteFont font;

        // =========================
        // Game systems
        // =========================
        InputManager input;
        ProgressData progress;

        // =========================
        // Gameplay objects
        // =========================
        Level level;
        Player player;
        LevelRenderer renderer;
        EditorCursor cursor;
        LevelSelectMenu levelSelect;

        // =========================
        // State & UI
        // =========================
        GameState state = GameState.MainMenu;
        int menuIndex = 0;
        int moveCount = 0;

        string[] menuItems =
        {
            "PLAY MAIN",
            "PLAY CUSTOM",
            "EDITOR",
            "STATISTICS",
            "EXIT"
        };

        // =========================
        // Constructor
        // =========================
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);

            graphics.PreferredBackBufferWidth = 640;
            graphics.PreferredBackBufferHeight = 640;
            graphics.ApplyChanges();

            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            input = new InputManager();
        }

        // =========================
        // MonoGame lifecycle
        // =========================
        protected override void LoadContent()
        {
            progress = ProgressManager.Load();
            spriteBatch = new SpriteBatch(GraphicsDevice);
            font = Content.Load<SpriteFont>("UIFont");
        }

        protected override void Update(GameTime gameTime)
        {
            input.Update();

            switch (state)
            {
                case GameState.MainMenu:
                    UpdateMainMenu();
                    break;

                case GameState.LevelSelectMain:
                case GameState.LevelSelectCustom:
                    UpdateLevelSelect();
                    break;

                case GameState.Play:
                    UpdatePlay();
                    break;

                case GameState.Edit:
                    UpdateEdit();
                    break;

                case GameState.Statistics:
                    UpdateStatistics();
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin();

            switch (state)
            {
                case GameState.MainMenu:
                    DrawMainMenu();
                    break;

                case GameState.LevelSelectMain:
                case GameState.LevelSelectCustom:
                    DrawLevelSelect();
                    break;

                case GameState.Statistics:
                    DrawStatistics();
                    break;

                case GameState.Play:
                case GameState.Edit:
                    renderer?.Draw();
                    if (state == GameState.Edit)
                        DrawEditorHelp();
                    break;
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }

        // =========================
        // Update methods (by state)
        // =========================

        /// <summary>
        /// Handles navigation and selection in the main menu
        /// </summary>
        void UpdateMainMenu()
        {
            if (input.IsPressed(Keys.Up))
                menuIndex = (menuIndex - 1 + menuItems.Length) % menuItems.Length;

            if (input.IsPressed(Keys.Down))
                menuIndex = (menuIndex + 1) % menuItems.Length;

            if (!input.IsPressed(Keys.Enter))
                return;

            switch (menuIndex)
            {
                case 0:
                    levelSelect = new LevelSelectMenu(
                        Path.Combine(AppContext.BaseDirectory, "Levels", "Main"),
                        progress
                    );
                    state = GameState.LevelSelectMain;
                    break;

                case 1:
                    levelSelect = new LevelSelectMenu(
                        Path.Combine(AppContext.BaseDirectory, "Levels", "Custom"),
                        progress
                    );
                    state = GameState.LevelSelectCustom;
                    break;

                case 2:
                    level = new Level(10, 10);
                    cursor = new EditorCursor();
                    renderer = new LevelRenderer(level, spriteBatch, Content);
                    renderer.SetCursor(cursor);
                    state = GameState.Edit;
                    break;

                case 3:
                    state = GameState.Statistics;
                    break;

                case 4:
                    Exit();
                    break;
            }
        }

        /// <summary>
        /// Handles navigation and loading of levels
        /// </summary>
        void UpdateLevelSelect()
        {
            moveCount = 0;

            if (input.IsPressed(Keys.Escape))
            {
                state = GameState.MainMenu;
                return;
            }

            if (input.IsPressed(Keys.Left)) levelSelect.Move(-1, 0);
            if (input.IsPressed(Keys.Right)) levelSelect.Move(1, 0);
            if (input.IsPressed(Keys.Up)) levelSelect.Move(0, -1);
            if (input.IsPressed(Keys.Down)) levelSelect.Move(0, 1);

            if (!input.IsPressed(Keys.Enter))
                return;

            string path = levelSelect.GetSelectedLevel();
            if (path == null)
                return;

            level = LevelLoader.Load(path);
            player = new Player(level);
            renderer = new LevelRenderer(level, spriteBatch, Content);
            state = GameState.Play;
        }

        /// <summary>
        /// Core gameplay logic
        /// </summary>
        void UpdatePlay()
        {
            if (input.IsPressed(Keys.Escape))
            {
                state = GameState.MainMenu;
                return;
            }

            bool moved = false;

            if (input.IsPressed(Keys.Up) || input.IsPressed(Keys.W))
                moved = level.TryMovePlayer(0, -1);
            if (input.IsPressed(Keys.Down) || input.IsPressed(Keys.S))
                moved = level.TryMovePlayer(0, 1);
            if (input.IsPressed(Keys.Left) || input.IsPressed(Keys.A))
                moved = level.TryMovePlayer(-1, 0);
            if (input.IsPressed(Keys.Right) || input.IsPressed(Keys.D))
                moved = level.TryMovePlayer(1, 0);

            if (!moved)
                return;

            moveCount++;

            if (level.IsCompleted())
                OnLevelCompleted();
        }

        /// <summary>
        /// Level editor input handling
        /// </summary>
        void UpdateEdit()
        {
            if (input.IsPressed(Keys.Escape))
                state = GameState.MainMenu;

            if (input.IsPressed(Keys.Up)) cursor.Move(0, -1, level);
            if (input.IsPressed(Keys.Down)) cursor.Move(0, 1, level);
            if (input.IsPressed(Keys.Left)) cursor.Move(-1, 0, level);
            if (input.IsPressed(Keys.Right)) cursor.Move(1, 0, level);

            int x = cursor.X;
            int y = cursor.Y;

            if (input.IsPressed(Keys.D1)) level.SetWall(x, y);
            if (input.IsPressed(Keys.D2)) level.SetGoal(x, y);
            if (input.IsPressed(Keys.D3)) level.SetBox(x, y);
            if (input.IsPressed(Keys.D4)) level.SetPlayer(x, y);
            if (input.IsPressed(Keys.Delete)) level.ClearCell(x, y);
            if (input.IsPressed(Keys.X)) SaveCustomLevel();
        }

        /// <summary>
        /// Statistics screen logic
        /// </summary>
        void UpdateStatistics()
        {
            if (input.IsPressed(Keys.Escape))
                state = GameState.MainMenu;
        }

        // =========================
        // Draw methods
        // =========================

        void DrawMainMenu()
        {
            for (int i = 0; i < menuItems.Length; i++)
            {
                Color c = (i == menuIndex) ? Color.Yellow : Color.White;
                spriteBatch.DrawString(font, menuItems[i], new Vector2(100, 100 + i * 40), c);
            }
        }

        void DrawLevelSelect()
        {
            int tile = 80;
            int cols = levelSelect.Columns;

            for (int i = 0; i < levelSelect.LevelFiles.Length; i++)
            {
                int x = i % cols;
                int y = i / cols;

                Rectangle r = new Rectangle(100 + x * tile, 100 + y * tile, 64, 64);

                string levelPath = levelSelect.LevelFiles[i];
                bool completed = progress.levels.ContainsKey(levelPath)
                                 && progress.levels[levelPath].completed;

                Color c =
                    i == levelSelect.SelectedIndex && completed ? Color.LightGreen :
                    i == levelSelect.SelectedIndex ? Color.Yellow :
                    completed ? Color.Green :
                    Color.Gray;

                spriteBatch.Draw(Content.Load<Texture2D>("floor"), r, c * 0.5f);
                spriteBatch.DrawString(font, (i + 1).ToString(),
                    new Vector2(r.X + 20, r.Y + 20), Color.White);
            }
        }

        void DrawStatistics()
        {
            spriteBatch.DrawString(font, "STATISTICS", new Vector2(220, 40), Color.Yellow);

            int y = 100;
            spriteBatch.DrawString(font, "LEVEL     STATUS     BEST MOVES",
                new Vector2(100, y), Color.White);

            y += 40;

            foreach (var pair in progress.levels)
            {
                string name = Path.GetFileNameWithoutExtension(pair.Key);
                var stats = pair.Value;

                spriteBatch.DrawString(
                    font,
                    $"{name,-10} {(stats.completed ? "DONE" : "----"),-10} {stats.bestMoves}",
                    new Vector2(100, y),
                    Color.White
                );

                y += 30;
            }

            spriteBatch.DrawString(font, "ESC - back",
                new Vector2(100, GraphicsDevice.Viewport.Height - 40),
                Color.Gray);
        }

        void DrawEditorHelp()
        {
            string help =
                "ARROWS move cursor\n" +
                "1 wall, 2 target, 3 box, 4 player, DEL clear\n" +
                "X save level\n" +
                "ESC back";

            spriteBatch.DrawString(font, help,
                new Vector2(10, GraphicsDevice.Viewport.Height - 110),
                Color.White);
        }

        // =========================
        // Helpers
        // =========================

        /// <summary>
        /// Called when player completes a level
        /// </summary>
        void OnLevelCompleted()
        {
            SaveProgress();
            levelSelect = new LevelSelectMenu(
                Path.Combine(AppContext.BaseDirectory, "Levels", "Main"),
                progress
            );
            state = GameState.LevelSelectMain;
        }

        /// <summary>
        /// Saves best result for the current level
        /// </summary>
        void SaveProgress()
        {
            if (levelSelect == null)
                return;

            string levelPath = levelSelect.GetSelectedLevel();
            if (levelPath == null)
                return;

            if (!progress.levels.ContainsKey(levelPath))
            {
                progress.levels[levelPath] = new LevelStats
                {
                    completed = true,
                    bestMoves = moveCount
                };
            }
            else if (moveCount < progress.levels[levelPath].bestMoves || progress.levels[levelPath].bestMoves == 0)
            {
                progress.levels[levelPath].bestMoves = moveCount;
            }

            progress.levels[levelPath].completed = true;
            ProgressManager.Save(progress);
        }

        /// <summary>
        /// Saves custom level to disk
        /// </summary>
        void SaveCustomLevel()
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Levels", "Custom");
            Directory.CreateDirectory(folder);

            string fileName = $"level_{DateTime.Now.Ticks}.json";
            LevelSaver.Save(level, Path.Combine(folder, fileName));
        }
    }
}
