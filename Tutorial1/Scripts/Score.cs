using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.CompilerServices;
using Tutorial1.Scripts;

namespace Tutorial1.Scripts
{
    internal class Score : Collectables
    {
        public Player playerRef;
        public Score(Vector2 position, Level activeLevel, Rectangle spriteBounds) : base(position, activeLevel, spriteBounds)
        {

        }

          public void IncreaseScore(Player player)
        {
            playerRef = player;
            if (inUse)
            {
                player.score += 100;
                inUse = false;
            }
        }

        public void ResetScorePickups()
        {
            inUse = true;
        }

    }
}
