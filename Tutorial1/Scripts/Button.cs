using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tutorial1.Scripts
{
    internal class Button
    {
        private Vector2 position;
        private Texture2D entitySprite;
        private Rectangle rect;
        private Color shade = Color.White;
        private MouseState lastMouseState;

        public Button(Texture2D sprite, Vector2 pos)
        {
            entitySprite = sprite;
            position = pos;
            rect = new Rectangle((int)position.X,(int)position.Y,sprite.Width,sprite.Height);
        }

        public void Update(SceneManager scene)
        {
            MouseState mouse = Mouse.GetState();
            Rectangle cursor = new Rectangle(mouse.Position.X,mouse.Position.Y,1,1);

            if (cursor.Intersects(rect))
            {
                shade = Color.DarkGray;
                if (mouse.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton == ButtonState.Released)
                {
                    Console.WriteLine("button clicked");
                    scene.SwitchState(E_GameStates.GAME);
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
