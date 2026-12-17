using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Tutorial1.Scripts
{
    public enum E_ProjectileAnimations
    {
        LEFT,
        RIGHT,
    }
    internal class Projectile
    {
        private bool inUse;
        private ContentManager content;
        private GraphicsDevice graphicsDevice;
        private GraphicsDeviceManager graphicManager;
        private List<Texture2D> projectileTex;
        private Vector2 currentPos;
        private int speed;


        public Projectile(ContentManager content, GraphicsDevice graphicsDev, GraphicsDeviceManager graphicsManager, int speed )
        {
            this.content = content;
            graphicsDevice = graphicsDev;
            graphicManager = graphicsManager;
            this.speed = speed;
            inUse = false;
            currentPos = Vector2.Zero;
            projectileTex = new List<Texture2D>();
        }

        public void LoadContent(string textureName)
        {
            projectileTex.Add(content.Load<Texture2D>(textureName));
        }

        public void Update(Level currentLevel, bool EnemyFiring)
        {
            float targetXLeft = currentPos.X - speed;
            if (EnemyFiring)
            {
                if(!currentLevel.IsWall(targetXLeft, currentPos.Y) && !currentLevel.IsWall(targetXLeft, currentPos.Y + projectileTex[0].Height - 1))
                {
                    currentPos.X = targetXLeft;
                }
                else
                {
                    inUse = false;
                }
            }
            float targetXRight = currentPos.X + speed;

            if (!EnemyFiring)
            {
                if (!currentLevel.IsWall(targetXRight + projectileTex[0].Width - 1, currentPos.Y) && !currentLevel.IsWall(targetXRight + projectileTex[0].Width - 1, currentPos.Y + projectileTex[0].Height - 1))
                {
                    currentPos.X = targetXRight;
                }
                else
                {
                    inUse = false;
                }
            }

        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(projectileTex[0], currentPos, Color.White);

        }

        public bool CollidesWith(Creature creature)
        {
            Rectangle projectileRect = new Rectangle((int)currentPos.X, (int)currentPos.Y, projectileTex[0].Width, projectileTex[0].Height);
            Rectangle creatureRect = new Rectangle((int)creature.currentPos.X, (int)creature.currentPos.Y, 52, 72);
            if (creatureRect.Intersects(projectileRect))
            {
                inUse = false;
            }
            return projectileRect.Intersects(creatureRect);
        }

        public void SetInUse(Vector2 startPos)
        {
            inUse = true;
            currentPos = startPos;
        }
        public bool GetInUse() => inUse;

        public void ResetProjectile()
        {
            inUse = false;
            currentPos = Vector2.Zero;
        }
        public Vector2 GetCurrentPos() => currentPos;
    }
}