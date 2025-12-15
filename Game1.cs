using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;

namespace Sokoban
{
    public class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        SpriteFont font;

        InputManager input;

        Level level;
        Player player;
        EditorCursor cursor;
        LevelRenderer renderer;
        LevelSelectMenu levelSelect;
        ProgressData progress;

        GameState state = GameState.MainMenu;
        int menuIndex = 0;

        string[] menuItems =
        {
            "PLAY MAIN",
            "PLAY CUSTOM",
            "EDITOR",
            "EXIT"
        };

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

        protected override void LoadContent()
        {
            progress = ProgressManager.Load();
            spriteBatch = new SpriteBatch(GraphicsDevice);
            font = Content.Load<SpriteFont>("UIFont");
        }

        protected override void Update(GameTime gameTime)
        {
            input.Update();

            if (state == GameState.MainMenu)
                UpdateMainMenu();
            else if (state == GameState.LevelSelectMain || state == GameState.LevelSelectCustom)
                UpdateLevelSelect();
            else if (state == GameState.Play)
                UpdatePlay();
            else if (state == GameState.Edit)
                UpdateEdit();

            base.Update(gameTime);
        }

        void UpdateMainMenu()
        {
            if (input.IsPressed(Keys.Up)) menuIndex = (menuIndex - 1 + menuItems.Length) % menuItems.Length;
            if (input.IsPressed(Keys.Down)) menuIndex = (menuIndex + 1) % menuItems.Length;

            if (input.IsPressed(Keys.Enter))
            {
                if (menuIndex == 0)
                {
                    levelSelect = new LevelSelectMenu(Path.Combine(AppContext.BaseDirectory, "Levels", "Main"), progress);
                    state = GameState.LevelSelectMain;
                }
                else if (menuIndex == 1)
                {
                    levelSelect = new LevelSelectMenu(Path.Combine(AppContext.BaseDirectory, "Levels", "Custom"), progress);
                    state = GameState.LevelSelectCustom;
                }
                else if (menuIndex == 2)
                {
                    level = new Level(10, 10);
                    cursor = new EditorCursor();
                    renderer = new LevelRenderer(level, spriteBatch, Content);
                    renderer.SetCursor(cursor);
                    state = GameState.Edit;
                }
                else Exit();
            }
        }

        void UpdateLevelSelect()
        {
            if (input.IsPressed(Keys.Escape))
            {
                state = GameState.MainMenu;
                return;
            }

            if (input.IsPressed(Keys.Left)) levelSelect.Move(-1, 0);
            if (input.IsPressed(Keys.Right)) levelSelect.Move(1, 0);
            if (input.IsPressed(Keys.Up)) levelSelect.Move(0, -1);
            if (input.IsPressed(Keys.Down)) levelSelect.Move(0, 1);

            if (input.IsPressed(Keys.Enter))
            {
                string path = levelSelect.GetSelectedLevel();
                if (path != null)
                {
                    level = LevelLoader.Load(path);
                    player = new Player(level);
                    renderer = new LevelRenderer(level, spriteBatch, Content);
                    state = GameState.Play;
                }
            }
        }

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

            if (moved && level.IsCompleted())
                OnLevelCompleted();
        }

        void OnLevelCompleted()
        {
            SaveProgress();

            if (state == GameState.Play)
            {
                levelSelect = new LevelSelectMenu(Path.Combine(AppContext.BaseDirectory, "Levels", "Main"), progress);
                state = GameState.LevelSelectMain;
            }
        }

        void SaveProgress()
        {
            if (levelSelect == null)
                return;

            string levelPath = levelSelect.GetSelectedLevel();
            if (levelPath == null)
                return;

            progress.completedLevels.Add(levelPath);
            ProgressManager.Save(progress);
        }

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

            if (input.IsPressed(Keys.D1))
                level.SetWall(x, y);

            if (input.IsPressed(Keys.D2))
                level.SetGoal(x, y);

            if (input.IsPressed(Keys.D3))
                level.SetBox(x, y);

            if (input.IsPressed(Keys.D4))
                level.SetPlayer(x, y);

            if (input.IsPressed(Keys.Delete))
                level.ClearCell(x, y);

            if (input.IsPressed(Keys.X))
                SaveCustomLevel();
        }

        void SaveCustomLevel()
        {
            string folder = Path.Combine(
                AppContext.BaseDirectory,
                "Levels",
                "Custom"
            );

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = "level_" + DateTime.Now.Ticks + ".json";
            string path = Path.Combine(folder, fileName);

            LevelSaver.Save(level, path);
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin();

            if (state == GameState.MainMenu)
            {
                for (int i = 0; i < menuItems.Length; i++)
                {
                    Color c = (i == menuIndex) ? Color.Yellow : Color.White;
                    spriteBatch.DrawString(font, menuItems[i], new Vector2(100, 100 + i * 40), c);
                }
            }

            else if (state == GameState.LevelSelectMain || state == GameState.LevelSelectCustom)
            {
                int tile = 80;
                int cols = levelSelect.Columns;

                for (int i = 0; i < levelSelect.LevelFiles.Length; i++)
                {
                    int x = i % cols;
                    int y = i / cols;

                    Rectangle r = new Rectangle(100 + x * tile, 100 + y * tile, 64, 64);

                    string levelPath = levelSelect.LevelFiles[i];
                    bool completed = progress.completedLevels.Contains(levelPath);

                    Color c;

                    if (i == levelSelect.SelectedIndex && completed)
                        c = Color.LightGreen;
                    else if (i == levelSelect.SelectedIndex)
                        c = Color.Yellow;
                    else if (completed)
                        c = Color.Green;
                    else
                        c = Color.Gray;

                    spriteBatch.Draw(Content.Load<Texture2D>("floor"), r, c * 0.5f);
                    spriteBatch.DrawString(font, (i + 1).ToString(), new Vector2(r.X + 20, r.Y + 20), Color.White);
                }
            }
            else
            {
                renderer?.Draw();

                if (state == GameState.Edit)
                    DrawEditorHelp();
            }

            void DrawEditorHelp()
            {
                string help =
                    "ARROWS move cursor\n" +
                    "1 wall, 2 target, 3 box, 4 player, del floar\n" +
                    "X save level\n" +
                    "ESC exit the menu";

                Vector2 pos = new Vector2(
                    10,
                    GraphicsDevice.Viewport.Height - 110
                );

                spriteBatch.DrawString(font, help, pos, Color.White);
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }

    }
}
