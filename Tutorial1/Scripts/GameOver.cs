using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;


namespace Tutorial1.Scripts
{
    internal class GameOver
    {
        private double timeInGameOver;
        private Audio gameAudio;
        private bool isPlaying;
        public GameOver(double timeInGameOver, ContentManager cm, Audio GA)
        {
            gameAudio = GA;
            isPlaying = false;
            this.timeInGameOver = timeInGameOver;
        }
        public E_GameStates Update(Game1 game)
        {
            if (!isPlaying)
            {
                gameAudio.PlaySong(2, true);
                isPlaying = true;
            }


            KeyboardState keyState = Keyboard.GetState();

            if (keyState.IsKeyDown(Keys.Space))
            {
                isPlaying = false;
                if (MediaPlayer.State == MediaState.Playing)
                {
                    MediaPlayer.Stop();
                }
                return E_GameStates.MENU;
            }

            return E_GameStates.GAME_OVER;
        }
        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, HUD gameHud, GraphicsDeviceManager graphics)
        {
            graphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();
            gameHud.SetMessage("GAME OVER");
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 2 - 100), (graphics.PreferredBackBufferHeight / 2 - 150)), Color.DarkRed);
            gameHud.DrawContinueButton(spriteBatch);
            gameHud.DrawEndButton(spriteBatch);
            spriteBatch.End();
        }

    }
}
