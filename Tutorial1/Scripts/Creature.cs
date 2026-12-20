using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Tutorial1.Scripts;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace Tutorial1.Scripts
{
    public enum E_ANIMATIONS
    {
        LEFT,
        RIGHT,
        JUMP,
        IDLE,
        BAT
    }
    public class Creature
    {
        //ANIMATION variables
        private int frameIndex;
        private double currentFrameTime;
        private double frameTimeLimit;
        private E_ANIMATIONS currentAnimationState;

        protected Vector2 startPos;
        public Vector2 currentPos;
        public Texture2D entitySprite;

        protected Level levelRef;
        protected Rectangle boundsFrame;
        protected float movementSpeed;

        protected bool isJumping;
        protected int maxJumpHeight;
        protected int currentHeight;
        private bool CanScroll;
        private Audio gameAudio;

        public Creature(Vector2 position, Level activeLevel, Rectangle spriteBounds, float speed, Audio GameAudio)
        {
            currentPos = position;
            startPos = position;
            levelRef = activeLevel;
            boundsFrame = spriteBounds;
            gameAudio = GameAudio;
            maxJumpHeight = 170;
            currentHeight = 0;
            isJumping = false;
            movementSpeed = speed;
            CanScroll = false;
            frameIndex = 0;
            currentFrameTime = 0.0f;
            frameTimeLimit = 0.1f;
            currentAnimationState = E_ANIMATIONS.IDLE;
        }

        // Load Sprite
        public void LoadContent(ContentManager content, string assetName)
        {
            entitySprite = content.Load<Texture2D>(assetName);
        }

        // Collision stuff
        public void Up(float movementSpeed)
        {
            float targetY = currentPos.Y - movementSpeed;
            // check top left and top right corners for collision
            if (!levelRef.IsWall(currentPos.X, targetY) && !levelRef.IsWall(currentPos.X + boundsFrame.Width - 1, targetY))
            {
                currentPos.Y = targetY;
            }
            else
            {
                isJumping = false;
            }
        }
        public void Down(float movementSpeed)
        {
            float targetY = currentPos.Y + movementSpeed;
            bool OnFloor = levelRef.IsWall(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsWall(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            bool OnPlatform = levelRef.IsPlatform(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsPlatform(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            bool SameRow = levelRef.IsInSameRow(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsInSameRow(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);

            // check bottom left and bottom right corners for collision
            if (!OnFloor && !OnPlatform && !SameRow)
            {
                currentPos.Y = targetY;
            }
            
        }
        public void Left(float vol, int index)
        {
            float targetX = currentPos.X - movementSpeed;
            // check top and bottom left corners for collision
            if (!levelRef.IsWall(targetX, currentPos.Y) && !levelRef.IsWall(targetX, currentPos.Y + boundsFrame.Height - 1))
            {
                if(!isJumping)
                {
                    gameAudio.PlaySFX(vol,index);
                }
                currentPos.X = targetX;
                CanScroll = true;
            }
            else
            {
                CanScroll = false;
            }
        }
        public void Right(float vol, int index)
        {
            float targetX = currentPos.X + movementSpeed;
            // check top and bottom right corners for collision
            if (!levelRef.IsWall(targetX + boundsFrame.Width - 1, currentPos.Y) && !levelRef.IsWall(targetX + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height - 1))
            {
                if (!isJumping)
                {
                    gameAudio.PlaySFX(vol, index);
                }
                currentPos.X = targetX;
                CanScroll = true;
            }
            else
            {
                CanScroll = false;
            }
        }

        public Vector2 GetPos() => currentPos;
        public float GetSpeed() => movementSpeed;
        public bool GetCanScroll() => CanScroll;
        public int GetSpriteHeight() => boundsFrame.Height;
        public int GetSpriteWidth() => boundsFrame.Width;

        public E_ANIMATIONS GetAnimationState() => currentAnimationState;
        public void ResetPos()
        {
            currentPos = startPos;
        }

        public void SetisJumping()
        {
           bool OnFloor = levelRef.IsWall(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsWall(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
           bool OnPlatform = levelRef.IsPlatform(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsPlatform(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
           bool SameRow = levelRef.IsInSameRow(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsInSameRow(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            if (OnFloor || OnPlatform && !SameRow)
            {
                gameAudio.PlaySFX(0.25f, 1);
                isJumping = true;
                currentHeight = 0;
            }
        }

        public bool isOnfloor()
        {
            bool OnFloor = levelRef.IsWall(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsWall(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            bool OnPlatform = levelRef.IsPlatform(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsPlatform(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            bool SameRow = levelRef.IsInSameRow(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsInSameRow(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            if (OnFloor || OnPlatform && !SameRow)
            {
                return true;
            }
            return false;
        }


        // enemies cannot stand on platforms
        public bool isEnemyOnFloor()
        {
            bool OnFloor = levelRef.IsWall(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsWall(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            bool SameRow = levelRef.IsInSameRow(currentPos.X, currentPos.Y + boundsFrame.Height) || levelRef.IsInSameRow(currentPos.X + boundsFrame.Width - 1, currentPos.Y + boundsFrame.Height);
            if (OnFloor && !SameRow)
            {
                return true;
            }
            return false;
        }

        public void JumpOrFall()
        {
            if (isJumping)
            {
                Up(movementSpeed);
                currentHeight += (int)movementSpeed;
                if (currentHeight >= maxJumpHeight)
                {
                    isJumping = false;
                }
            }
            else
            {
                Down(movementSpeed);
            }
        }

        public void SetAnimationState(E_ANIMATIONS state)
        {
            currentAnimationState = state;
        }

        public void SetCurrentFrame(double delta)
        {
            currentFrameTime += delta;
            if(currentFrameTime>=frameTimeLimit)
            {
                frameIndex++;
                if(frameIndex == 3)
                    frameIndex = 0;
                currentFrameTime = 0;
            }
        }
        

        public bool CollidesWith(Creature creature)
        {
            if (currentPos.X <= creature.currentPos.X + creature.boundsFrame.Width && 
                currentPos.X + boundsFrame.Width >= creature.currentPos.X &&
                currentPos.Y <= creature.currentPos.Y + creature.boundsFrame.Height &&
                currentPos.Y + boundsFrame.Height >= creature.currentPos.Y)
            {
                return true;
            }
            return false;
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            switch (currentAnimationState)
            {
                case E_ANIMATIONS.LEFT:
                    spriteBatch.Draw(entitySprite, currentPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width,boundsFrame.Y + boundsFrame.Height, boundsFrame.Width,boundsFrame.Height), Color.White);
                    break;
                case E_ANIMATIONS.RIGHT:
                    spriteBatch.Draw(entitySprite, currentPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width, boundsFrame.Y + boundsFrame.Height * 2, boundsFrame.Width, boundsFrame.Height), Color.White);
                    break;
                case E_ANIMATIONS.JUMP:
                    spriteBatch.Draw(entitySprite, currentPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width, boundsFrame.Y + boundsFrame.Height * 3, boundsFrame.Width, boundsFrame.Height), Color.White);
                    break;
                case E_ANIMATIONS.IDLE:
                    spriteBatch.Draw(entitySprite, currentPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width, boundsFrame.Y, boundsFrame.Width, boundsFrame.Height), Color.White);
                    break;
                case E_ANIMATIONS.BAT:
                    spriteBatch.Draw(entitySprite, currentPos, new Rectangle(boundsFrame.X + frameIndex * boundsFrame.Width, boundsFrame.Y, boundsFrame.Width, boundsFrame.Height), Color.White);
                    break;
            }
        }


    }
}
