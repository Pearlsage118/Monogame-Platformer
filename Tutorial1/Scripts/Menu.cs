using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;


namespace Tutorial1.Scripts
{
    internal class Menu
    {
        private Audio gameAudio;
        private bool isPlaying;
        public Menu(Vector2 screenDimensions, ContentManager cm, Audio GA)
        {
            gameAudio = GA;
            isPlaying = false;


        }

        protected void LoadContent(ContentManager content, GraphicsDeviceManager graphics)
        {
        }
        public E_GameStates Update(Game1 game)
        {
            if (!isPlaying)
            {
                gameAudio.PlaySong(0, true);
                isPlaying = true;
            }

            KeyboardState keyState = Keyboard.GetState();


            if (keyState.IsKeyDown(Keys.Space))
            {
                isPlaying = false;
                if(MediaPlayer.State == MediaState.Playing)
                {
                    MediaPlayer.Stop();
                }
                return E_GameStates.GAME;
            }

            if (keyState.IsKeyDown(Keys.Q))
            {
                return E_GameStates.GAME_OVER;
            }
            return E_GameStates.MENU;

            
        }
        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, HUD gameHud, GraphicsDeviceManager graphics)
        {
            // Menu screen will be Dark Slate Gray
            graphicsDevice.Clear(Color.DarkSlateGray);;
            spriteBatch.Begin();
            gameHud.SetMessage("PLATFORMER GAME");
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 2 - 150), (graphics.PreferredBackBufferHeight / 2 - 150)), Color.White);
            gameHud.SetMessage("Press the button to begin!");
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 2 - 175), (graphics.PreferredBackBufferHeight / 2 - 100)), Color.White);
            gameHud.DrawStartButton(spriteBatch);
            spriteBatch.End();
        }   
    }
}


