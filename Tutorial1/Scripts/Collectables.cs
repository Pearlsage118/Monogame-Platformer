using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tutorial1.Scripts
{
    public enum E_CollectableAnim
    {
        LEFT,
        RIGHT,
        JUMP,
        IDLE,
        BAT
    }
    internal class Collectables
    {
        public Vector2 startPos;
        protected Texture2D entitySprite;

        protected Level levelRef;
        protected Rectangle boundsFrame;
        public bool inUse;

        //ANIMATION variables
        private int frameIndex;
        private double currentFrameTime;
        private double frameTimeLimit;
        private E_CollectableAnim currentAnimationState;
        public Collectables(Vector2 position, Level activeLevel, Rectangle spriteBounds)
        {
            startPos = position;
            levelRef = activeLevel;
            boundsFrame = spriteBounds;
            inUse = true;
            frameIndex = 0;
            currentFrameTime = 0.0f;
            frameTimeLimit = 0.1f;
            currentAnimationState = E_CollectableAnim.IDLE;
        }

        public void LoadContent(ContentManager content, string assetName)
        {
            entitySprite = content.Load<Texture2D>(assetName);
        }
        public E_CollectableAnim getAnim() => currentAnimationState;
        public void SetAnimationState(E_CollectableAnim state)
        {
            currentAnimationState = state;
        }
        public void update()
        {
            currentAnimationState = E_CollectableAnim.IDLE;
        }
        public void SetCurrentFrame(double delta)
        {
            currentFrameTime += delta;
            if (currentFrameTime >= frameTimeLimit)
            {
                frameIndex++;
                if (frameIndex == 5)
                    frameIndex = 0;
                currentFrameTime = 0;
            }
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            switch (currentAnimationState)
            {
                case E_CollectableAnim.IDLE:
                    spriteBatch.Draw(entitySprite, startPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width, boundsFrame.Y, boundsFrame.Width, boundsFrame.Height), Color.White);
                    break;
            }
        }
        //spriteBatch.Draw(entitySprite, startPos, sourceRectangle, Color.White);


        public Vector2 GetPos() => startPos;
        public Rectangle GetCollider() => new Rectangle((int)startPos.X, (int)startPos.Y, entitySprite.Width, entitySprite.Height);







    }

}
