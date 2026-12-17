using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace Tutorial1.Scripts
{
    internal class Collider
    {
        public Vector2 position;
        protected Texture2D entitySprite;

        protected Level levelRef;
        protected Rectangle boundsFrame;


        public Collider(Vector2 position, Level activeLevel, Rectangle spriteBounds)
        {
            this.position = position;
            levelRef = activeLevel;
            boundsFrame = spriteBounds;

        }

        public void LoadContent(ContentManager content, string assetName)
        {
            entitySprite = content.Load<Texture2D>(assetName);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle sourceRectangle)
        {
            spriteBatch.Draw(entitySprite, position, sourceRectangle, Color.White);
        }

        public Vector2 GetPos() => position;
        public Rectangle GetCollider() => new Rectangle((int)position.X, (int)position.Y, entitySprite.Width, entitySprite.Height);
    }
}
