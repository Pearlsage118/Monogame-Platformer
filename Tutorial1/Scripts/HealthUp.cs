using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Tutorial1.Scripts;
using System;

namespace Tutorial1.Scripts
{
    internal class HealthUp : Collectables
    {
        public int healthIncreaseAmount = 1;

        public HealthUp(Vector2 position, Level activeLevel, Rectangle spriteBounds) : base(position, activeLevel, spriteBounds)
        {

        }



        public void IncreaseHealth(Player player)
        {
            if (inUse && player.currentLives <= player.initialLives)
            {
                player.currentLives += healthIncreaseAmount;
                inUse = false;
            }
            else if (inUse)
            {
                player.score += 100;
                inUse = false;
            }
        }

        public void ResetHeathUps()
        {
            inUse = true;
        }
    }
}
