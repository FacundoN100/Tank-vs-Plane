using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public enum GameState
    {
        MainMenu,
        GameOverScreen,
        WinScreen,
        Level
    }

    public class GameManager
    {

        private static GameManager instance;

        public const string GAMEOVER_PATH = "Screens/LostScreen.jpg";
        public const string WIN_PATH = "Screens/WinScreen.jpg";
        public const string MAINMENU_PATH = "Screens/MainMenuScreen.jpg";

        public StaticScreen MainScreen = new StaticScreen("Screens/MainMenuScreen.jpg");
        public StaticScreen WinScreen = new StaticScreen("Screens/WinScreen.jpg");
        public StaticScreen GameOverScreen = new StaticScreen("Screens/LostScreen.jpg");


        public LevelController LevelController { get; private set; }

        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameManager();
                }
                return instance;
            }
        }

        public GameState CurrentState { get; private set; }

        public void Initialization()
        {
            LevelController = new LevelController();
            LevelController.Initialization();
            ChangeGameState(GameState.MainMenu);
        }

        public void Update()
        {
            LevelController.Update();

            if (Game.GetKey(Keys.SPACE))
            {
                if (CurrentState == GameState.MainMenu)
                {
                    ChangeGameState(GameState.Level);
                }
                if (CurrentState == GameState.GameOverScreen)
                {
                    ChangeGameState(GameState.MainMenu);
                }
                if (CurrentState == GameState.WinScreen)
                {
                    ChangeGameState(GameState.MainMenu);
                }
            }
        }

        public void Render()
        {
            Game.Clear();
            switch (CurrentState)
            {
                case GameState.MainMenu:
                    MainScreen.Render();
                    break;
                case GameState.GameOverScreen:
                    GameOverScreen.Render();
                    break;
                case GameState.WinScreen:
                    WinScreen.Render();
                    break;
                case GameState.Level:
                    LevelController.Render();
                    break;
            }
            Game.Show();
        }

        public void ChangeGameState (GameState newState)
        {
            CurrentState = newState;
        }

    }
}
