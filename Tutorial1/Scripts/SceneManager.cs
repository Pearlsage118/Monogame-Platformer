using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System.Net.Mime;
using System.Runtime.Intrinsics.X86;
using Tutorial1.Scripts;


namespace Tutorial1.Scripts
{

    public enum E_GameStates
    {
        MENU,
        GAME,
        GAME_OVER,
        VICTORY
    }


    public class SceneManager
    {

        private E_GameStates currentSceneState;
        private Menu menuScene;
        private PlayGame playScene;
        private GameOver gameOverScene;
        private Victory victoryScene;
        private HUD HUD;
        private Audio gameAudio;
        private ContentManager contentManager;
        public SceneManager(ContentManager cm)
        {
            contentManager = cm;
            gameAudio = new Audio(contentManager);
            currentSceneState = E_GameStates.MENU;
            playScene = new PlayGame(contentManager, gameAudio);
            gameOverScene = new GameOver(3.0, contentManager, gameAudio);
            victoryScene = new Victory(contentManager, gameAudio);
            HUD = new HUD();
        }

        public void LoadContent(GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            playScene.LoadContent(contentManager, graphics, graphicsDevice);

            menuScene = new Menu(new Vector2(graphics.PreferredBackBufferWidth, graphics.PreferredBackBufferHeight), contentManager, gameAudio);
            HUD.LoadContent(contentManager, graphics);
        }


        public void SwitchState(E_GameStates nextState)
        {
            currentSceneState = nextState;
        }
        public void Update(Game1 game, GameTime gameTime, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphics, ContentManager content)
        {
            HUD.Update(this, graphicsDevice, content, graphics);
            double deltaTime = gameTime.ElapsedGameTime.TotalSeconds;
            //Update the active scene and check for state transitions
            switch (currentSceneState)
            {
                case E_GameStates.MENU:
                    SwitchState(menuScene.Update(game));
                    HUD.SetMessage("menu :)");
                    break;


                case E_GameStates.GAME:
                    SwitchState(playScene.Update(game, graphicsDevice, graphics, gameTime, content));
                    break;


                case E_GameStates.GAME_OVER:
                    SwitchState(gameOverScene.Update(game));
                    HUD.SetMessage("GAME OVER");
                    break;

                case E_GameStates.VICTORY:
                    SwitchState(victoryScene.Update(game));
                    HUD.SetMessage("YOU WIN!");
                    break;

            }
        }

        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GraphicsDeviceManager graphics)
        {
            switch (currentSceneState)
            {
                case E_GameStates.MENU:
                    menuScene.Draw(graphicsDevice, spriteBatch, HUD, graphics);
                    break;
                case E_GameStates.GAME:
                    playScene.Draw(graphicsDevice, spriteBatch, HUD, graphics);
                    break;
                case E_GameStates.GAME_OVER:
                    gameOverScene.Draw(graphicsDevice, spriteBatch, HUD, graphics);
                    break;
                case E_GameStates.VICTORY:
                    victoryScene.Draw(graphicsDevice, spriteBatch, HUD, graphics);
                    break;

            }
            spriteBatch.Begin();
            float centerScreenX = (playScene.GetLevelWH().X / 2f) - 250f;
            Vector2 overlayTextPosition = new Vector2(centerScreenX, 10f);
            spriteBatch.End();
        }
    }
}

