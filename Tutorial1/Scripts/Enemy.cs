using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Tutorial1.Scripts;


namespace Tutorial1.Scripts
{
    public class Enemy : Creature
    {
        public bool inUse;
        public int direction = 0;

        public Enemy(Vector2 position, Level level, Rectangle bounds, Audio GameAudio) : base(position, level, bounds, 1.0f, GameAudio)
        {
            inUse = true;
        }


        // Chase logic
        public void Chase(Player targetPlayer)
        { 
            Vector2 playerPos = targetPlayer.GetPos();
            // Horizontal tracking alignment check
            if (inUse)
            {
                if (currentPos.X < playerPos.X)
                {
                    Right(0, 2);
                }
                else if (currentPos.X > playerPos.X)
                {
                    Left(0, 2);
                }

                // Vertical tracking alignment check
                if (currentPos.Y < playerPos.Y) { Down(movementSpeed); }
                else if (currentPos.Y > playerPos.Y) { Up(movementSpeed); }
            }
        }


        public Rectangle GetCollider() => new Rectangle((int)startPos.X, (int)startPos.Y, entitySprite.Width, entitySprite.Height);
        public void ChangeDirection()
        {
            if (this.direction == 0)
            {
                direction = 1;
            }
            else if (this.direction == 1)
            {
                direction = 0;
            }
        }
    }
}
