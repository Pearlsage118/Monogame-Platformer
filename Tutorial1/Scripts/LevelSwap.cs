using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace Tutorial1.Scripts
{
    internal class LevelSwap
    {
        public Vector2 position;
        protected Texture2D entitySprite;

        protected Level levelRef;
        protected Rectangle boundsFrame;


        public LevelSwap(Vector2 position, Level activeLevel, Rectangle spriteBounds)
        {
            this.position = position;
            levelRef = activeLevel;
            boundsFrame = spriteBounds;

        }

        public void LoadContent(ContentManager content, string assetName)
        {
            entitySprite = content.Load<Texture2D>(assetName);
        }

        public void LoadLevelEntities(ContentManager c, GraphicsDevice gd, GraphicsDeviceManager gdm)
        {
            PlayGame.self.LoadContent(c, gdm, gd);
        }



        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(entitySprite, position, Color.White);
        }

        public Vector2 GetPos() => position;
    }
}
