using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tutorial1.Scripts
{
    internal class Collectables
    {
        public Vector2 startPos;
        protected Texture2D entitySprite;

        protected Level levelRef;
        protected Rectangle boundsFrame;
        public bool inUse;


        public Collectables(Vector2 position, Level activeLevel, Rectangle spriteBounds)
        {
            startPos = position;
            levelRef = activeLevel;
            boundsFrame = spriteBounds;
            inUse = true;
        }

        public void LoadContent(ContentManager content, string assetName)
        {
            entitySprite = content.Load<Texture2D>(assetName);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle sourceRectangle)
        {
            spriteBatch.Draw(entitySprite, startPos, sourceRectangle, Color.White);
        }

        public Vector2 GetPos() => startPos;
        public Rectangle GetCollider() => new Rectangle((int)startPos.X, (int)startPos.Y, entitySprite.Width, entitySprite.Height);







    }

}
