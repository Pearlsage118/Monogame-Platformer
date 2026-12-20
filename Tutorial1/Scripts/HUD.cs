using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace Tutorial1.Scripts
{

    internal class HUD
    {
        private SpriteFont userInterfaceFont;
        private string HUDMessage;
        private Texture2D livesIcon;
        private Button startButton;
        private Button continueButton;
        private Button endGameButton;
        private Vector2 startButtonDimensions;


        public void LoadContent(ContentManager content, GraphicsDeviceManager graphics)
        {
            startButtonDimensions = new Vector2(72, 144);
            livesIcon = content.Load<Texture2D>("heart_16x16");
            userInterfaceFont = content.Load<SpriteFont>("File");
            startButton = new Button(content.Load<Texture2D>("Play01"),new Vector2((graphics.PreferredBackBufferWidth / 2 - startButtonDimensions.X), (graphics.PreferredBackBufferHeight - (graphics.PreferredBackBufferHeight /3 + startButtonDimensions.Y))), ("Start"));
            continueButton = new Button(content.Load<Texture2D>("Restart"), new Vector2((graphics.PreferredBackBufferWidth / 3 + startButtonDimensions.X), (graphics.PreferredBackBufferHeight - (graphics.PreferredBackBufferHeight / 3 + startButtonDimensions.Y))), ("Retry"));
            endGameButton = new Button(content.Load<Texture2D>("Quit"), new Vector2((graphics.PreferredBackBufferWidth / 2 + startButtonDimensions.X), (graphics.PreferredBackBufferHeight - (graphics.PreferredBackBufferHeight / 3 + startButtonDimensions.Y))), ("Exit"));
        }
        public void Update(SceneManager scene, GraphicsDevice graphics)
        {
            startButton.Update(scene, graphics);
            continueButton.Update(scene, graphics);
            endGameButton.Update(scene, graphics);
        }
        public void SetMessage(string message)
        {
            HUDMessage = message;
        }
        public void SetScore(string text)
        {
            HUDMessage = text + " " + Player.self.score;
        }
        public void DrawString(SpriteBatch spriteBatch, Vector2 position, Color colour)
        {
            spriteBatch.DrawString(userInterfaceFont, HUDMessage, position,colour);
        }
        public void DrawLives(SpriteBatch sprite, Vector2 position, int playerLives)
        {
            for (int life = 0; life < playerLives; life++)
            {
                float xOffset = userInterfaceFont.MeasureString(HUDMessage).X + (life * livesIcon.Width * 1.5f);

                sprite.Draw(livesIcon, new Vector2(position.X + xOffset, position.Y),
                    new Rectangle (0,0, livesIcon.Width, livesIcon.Height), Color.White);
            }
        }
        public void DrawStartButton(SpriteBatch sprite)
        {
            startButton.Draw(sprite);
        }
        public void DrawContinueButton(SpriteBatch sprite)
        {
            continueButton.Draw(sprite);
        }
        public void DrawEndButton(SpriteBatch sprite)
        {
            endGameButton.Draw(sprite);
        }
    }
}
