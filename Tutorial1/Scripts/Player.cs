using Microsoft.Xna.Framework;
using Tutorial1.Scripts;


namespace Tutorial1.Scripts
{

    public class Player : Creature
    {
        public int currentLives;
        public int initialLives;
        public int score;
        public int direction;
        public static Player self;
        public Player(Vector2 position, int startingLives, Level level, Rectangle bounds, Audio GameAudio) : base(position, level, bounds, 2.0f, GameAudio)
        {
            self = this;
            currentLives = startingLives;
            initialLives = startingLives;
            score = 0;
        }

        public void increaseScore()
        {
            self.score += 100;
        }

        public int GetLives() => currentLives;
        public void ReduceLife()
        {
            currentLives--;
        }
        public void ResetLives()
        {
            currentLives = initialLives;
        }
        public int GetScore()
        {
            return score;
        }
        public int ResetScore()
        {
            score = 0;
            return score;
        }

    }
}
