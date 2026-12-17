using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;


namespace Tutorial1.Scripts
{
    internal class Victory
    {
        private Audio gameAudio;
        private bool isPlaying;
        public Player player;
        public Victory(ContentManager cm, Audio GA)
        {
            gameAudio = GA;
            isPlaying = false;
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

            return E_GameStates.VICTORY;
        }
        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, HUD gameHud, GraphicsDeviceManager graphics)
        {
            graphicsDevice.Clear(Color.DarkViolet);

            spriteBatch.Begin();
            gameHud.SetMessage("You Win!, try again and beat your score!");
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 3), (graphics.PreferredBackBufferHeight / 2 - 150)), Color.CadetBlue);
            gameHud.SetScore("Final Score");
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 2 - 100), (graphics.PreferredBackBufferHeight / 2 - 100)), Color.CadetBlue);
            gameHud.DrawContinueButton(spriteBatch);
            gameHud.DrawEndButton(spriteBatch);
            spriteBatch.End();

        }

    }
}
