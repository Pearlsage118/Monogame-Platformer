using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;
using System;
using System.Security.Cryptography.X509Certificates;

namespace Tutorial1.Scripts
{
    internal class Button
    {
        private Vector2 position;
        private Texture2D entitySprite;
        private Rectangle rect;
        private Color shade = Color.White;
        private MouseState lastMouseState;
        private string buttonType;
        public bool restart;
        public static Button self;

        public Button(Texture2D sprite, Vector2 pos, string button)
        {
            entitySprite = sprite;
            position = pos;
            buttonType = button;
            rect = new Rectangle((int)position.X,(int)position.Y,sprite.Width,sprite.Height);
            self = this;
        }

        public void Update(SceneManager scene, GraphicsDevice graphics)
        {
            MouseState mouse = Mouse.GetState();
            Rectangle cursor = new Rectangle(mouse.Position.X,mouse.Position.Y,1,1);

            if (cursor.Intersects(rect))
            {
                shade = Color.DarkGray;
                if (mouse.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton == ButtonState.Released && buttonType == ("Start"))
                {
                    scene.SwitchState(E_GameStates.GAME);
                }
                if (mouse.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton == ButtonState.Released && buttonType == ("Retry"))
                {
                    restart = true;
                    scene.SwitchState(E_GameStates.GAME);
                    PlayGame.self.ResetAll(graphics);
                }
                if (mouse.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton == ButtonState.Released && buttonType == ("Exit"))
                {
                    Game1.self.Quit();
                }
            }
            else
            {
                shade= Color.White;
            }

            lastMouseState = mouse;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(entitySprite, position, shade);
        }
    }
}
