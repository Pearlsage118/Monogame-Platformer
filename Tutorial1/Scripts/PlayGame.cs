using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Net.Mime;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using Tutorial1.Scripts;


namespace Tutorial1.Scripts
{
    internal class PlayGame
    {
        private Player player;
        private List<Enemy> enemyList;
        private List<Enemy> projectileEnemies;
        private List<Enemy> bats;
        private Level gameLevel;
        private List<HealthUp> healthUps;
        private List<Score> Coins;
        private LevelSwap nextLevel;
        private bool JumpIsPressed;
        private RenderTarget2D renderTarget;
        private ContentManager content;
        private GraphicsDevice graphics;
        private GraphicsDeviceManager graphicsDeviceManager;

        //parallax stuff
        private List<Texture2D> backgrounds = new List<Texture2D>();
        private Texture2D foreground;
        private Vector2 currentPos;

        //Fire Mechanic Variables
        private double shotTimer;
        private List<Projectile> playerBullets;
        private List<Projectile> playerBullets2;
        private List<Projectile> enemyBullets;
        private bool isShooting;
        private bool canShoot;

        // Constraints
        private const double shotTimerLimit = 1.0f;
        private const int maxPlayerBullets = 5;
        private const int maxEnemyBullets = 5;

        //audio
        private Audio gameAudio;
        private bool isPlaying;
        public PlayGame(ContentManager cm, Audio GA)
        {
            gameAudio = GA;
            isPlaying = false;
            isShooting = false;
            canShoot = true;
            shotTimer = shotTimerLimit;
            // Instantiate Map
            Rectangle entityRenderFrame = new Rectangle(52 * 9, 0, 52, 72);
            gameLevel = new Level();

            Rectangle collectableRenderFrame = new Rectangle(160, 400, 16, 16);
            Rectangle projectileRenderFrame = new Rectangle(0, 0, 16, 16);
            JumpIsPressed = false;
            // Instantiate Object Lists

            playerBullets = new List<Projectile>();
            playerBullets2 = new List<Projectile>();
            enemyBullets = new List<Projectile>();
            Coins = new List<Score>();
            healthUps = new List<HealthUp>();
            // Instantiate EnemyType Lists
            enemyList = new List<Enemy>();
            projectileEnemies = new List<Enemy>();
            bats = new List<Enemy>(); 

            // Instantiate Collectables

            nextLevel = new LevelSwap(new Vector2(300f, 900f), gameLevel, collectableRenderFrame);

            // parallax stuff
            currentPos = new Vector2(0,0);
        }

        public void LoadContent(ContentManager content, GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {

            gameLevel.LoadContent(content, "CaveWall");
            nextLevel.LoadContent(content, "nextlevel");
            
            renderTarget = new RenderTarget2D(graphicsDevice, (int)gameLevel.GetLevelSize().X, (int)gameLevel.GetLevelSize().Y);

            //Dynamic Viewport Sizing
            Vector2 mapCalculatedDimensions = gameLevel.GetLevelSize();
            graphics.PreferredBackBufferWidth = 1536;
            graphics.PreferredBackBufferHeight = 768;
            graphics.ApplyChanges();

                for (int i = 0; i < maxPlayerBullets; i++)
                {
                    playerBullets.Add(new Projectile(content, graphicsDevice, graphics, 20));
                    playerBullets[i].LoadContent("FireBoltRight");
                }
                for (int i = 0; i < maxPlayerBullets; i++)
                {
                    playerBullets2.Add(new Projectile(content, graphicsDevice, graphics, 20));
                    playerBullets2[i].LoadContent("coin");
                }
                for (int i = 0; i < maxEnemyBullets; i++)
                {
                    enemyBullets.Add(new Projectile(content, graphicsDevice, graphics, 15));
                    enemyBullets[i].LoadContent("Arrow");
                }
                for (int i = 0; i < gameLevel.batSpawnPoints.Count; i++)
                {
                    bats.Add(new Enemy(gameLevel.batSpawnPoints[i], gameLevel, new Rectangle(0, 0, 32, 32), gameAudio));
                    bats[i].LoadContent(content, "bat enemy 32x32");
                }
                for (int i = 0; i < gameLevel._enemySpawnPoints.Count; i++)
                {
                    enemyList.Add(new Enemy(gameLevel._enemySpawnPoints[i], gameLevel, new Rectangle(0, 0, 52, 72), gameAudio));
                    enemyList[i].LoadContent(content, "Orc2");
                }
                for (int i = 0; i < gameLevel.rangeSpawnPoints.Count; i++)
                {
                    projectileEnemies.Add(new Enemy(gameLevel.rangeSpawnPoints[i], gameLevel, new Rectangle(52 * 6, 0, 52, 72), gameAudio));
                    projectileEnemies[i].LoadContent(content, "Orc2");
                }
                for (int i = 0; i < gameLevel.coinPickUps.Count; i++)
                {
                    Coins.Add(new Score(gameLevel.coinPickUps[i], gameLevel, new Rectangle(0, 0, 16, 16)));
                    Coins[i].LoadContent(content, "coin");
                }
                for (int i = 0; i < gameLevel.healthPickUps.Count; i++)
                {
                    healthUps.Add(new HealthUp(gameLevel.healthPickUps[i], gameLevel, new Rectangle(0, 0, 16, 16)));
                    healthUps[i].LoadContent(content, "heart_16x16");
                }
                player = new Player(gameLevel.playerspawn, 3, gameLevel, new Rectangle(52 * 9, 0, 52, 72), gameAudio);
                player.LoadContent(content, "Chara6");

            //background assests
            backgrounds.Add(content.Load<Texture2D>("resized_Cave7"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave6"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave5"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave4"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave2"));
            backgrounds.Add(content.Load<Texture2D>("resized_Cave3"));

            foreground = content.Load<Texture2D>("resized_Cave3");
        }

        
        public int GetLevelNumber()
        {
            return gameLevel.GetLevelNumber();
        }


        public E_GameStates Update(Game1 game, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphics, GameTime gameTime)
        {
            
            double delta = gameTime.ElapsedGameTime.TotalSeconds;

            if (isShooting)
            {
                shotTimer -= delta;
                if (shotTimer <= 0)
                {
                    isShooting = false;
                    shotTimer = shotTimerLimit;
                }
            }

            //audio
            if (!isPlaying)
            {
                gameAudio.PlaySong(1, true);
                isPlaying = true;
            }
            //Gameover reset button
            if (Button.self.restart)
            {
                ResetAll(graphicsDevice);
                Button.self.restart = false;
            }

            //PLAYER COLLIDER
            Rectangle playerCollider = new Rectangle((int)player.currentPos.X, (int)player.currentPos.Y, 52, 72);
            //LEVEL SWAP COLLIDER
            Rectangle levelCollider = new Rectangle((int)nextLevel.position.X, (int)nextLevel.position.Y, 16, 16);

            //player collides with healthUp
            for (int i = 0; i < healthUps.Count; i++)
            {
                if (playerCollider.Intersects(healthUps[i].GetCollider()) && healthUps[i].inUse == true)
                {
                    gameAudio.PlaySFX(0.15f, 7);
                    healthUps[i].IncreaseHealth(player);
                    healthUps[i].inUse = false;
                }
            }
            //player colliders with coin
            for (int i = 0; i < Coins.Count; i++)
            {
                if (playerCollider.Intersects(Coins[i].GetCollider()) && Coins[i].inUse == true)
                {
                    gameAudio.PlaySFX(0.15f, 5);
                    Coins[i].IncreaseScore(player);
                    Coins[i].inUse = false;
                }
            }


            //player collides with levelswap
            if (playerCollider.Intersects(levelCollider))
            {
                gameLevel.NextLevel();
            }


            KeyboardState keyState = Keyboard.GetState();
            //return to Menu
            if (keyState.IsKeyDown(Keys.Escape))
            {
                return E_GameStates.MENU;
            }
            player.JumpOrFall();
            // Swap level Testing
            if (keyState.IsKeyDown(Keys.O))
            {
                gameLevel.NextLevel();

            }
            if (keyState.IsKeyDown(Keys.P))
            {
                gameLevel.ResetLevel();
            }


            // Player controls
            if (keyState.IsKeyDown(Keys.W))
            {
                if (!JumpIsPressed)
                {
                    JumpIsPressed = true;
                    player.SetisJumping();
                    player.SetAnimationState(E_ANIMATIONS.JUMP);
                    player.SetCurrentFrame(delta);
                }
            }
            if (keyState.IsKeyUp(Keys.W))
            {
                JumpIsPressed = false;
            }

            if (keyState.IsKeyDown(Keys.A))
            {
                player.Left(0.25f, 0);
                player.SetAnimationState(E_ANIMATIONS.LEFT);
                player.SetCurrentFrame(delta);
                if (player.GetCanScroll())
                {
                    if (player.GetPos().X < (int)GetLevelWH().X - graphics.PreferredBackBufferWidth / 2 && player.GetPos().X > graphics.PreferredBackBufferWidth / 2)
                    {
                        currentPos.X += player.GetSpeed();
                    }
                }
            }
            if (keyState.IsKeyDown(Keys.D))
            {
                player.SetAnimationState(E_ANIMATIONS.RIGHT);
                player.Right(0.15f, 0);
                player.SetCurrentFrame(delta);
                if (player.GetCanScroll())
                {
                    if (player.GetPos().X < (int)GetLevelWH().X - graphics.PreferredBackBufferWidth / 2 && player.GetPos().X > graphics.PreferredBackBufferWidth / 2)
                    {
                        currentPos.X -= player.GetSpeed();
                    }
                }
            }
            if (keyState.IsKeyUp(Keys.A) && keyState.IsKeyUp(Keys.D))
            {
                player.SetAnimationState(E_ANIMATIONS.IDLE);
            }

            //Player Fire right
            if ((keyState.IsKeyDown(Keys.E) && !isShooting && canShoot))
            {
                isShooting = true;
                canShoot = false;
                gameAudio.PlaySFX(0.15f, 4);
                for (int i = 0; i < playerBullets.Count; i++)
                {
                    if (playerBullets[i].GetInUse() == false)
                    {
                        playerBullets[i].SetInUse(new Vector2(player.GetPos().X + player.GetSpriteWidth(), player.GetPos().Y + (player.GetSpriteHeight() / 2)));
                        break;
                    }
                }
            }
            if (keyState.IsKeyUp(Keys.E))
            {
                canShoot = true;
            }
            for (int i = 0; i < playerBullets.Count; i++)
            {
                if (playerBullets[i].GetInUse())
                {
                    playerBullets[i].Update(gameLevel,false);
                }
            }
            for (int i = 0; i < playerBullets.Count; i++)
            {
                for (int j = 0; j < enemyList.Count; j++)
                    if (playerBullets[i].CollidesWith(enemyList[j]) && enemyList[j].inUse)
                    {
                        playerBullets[i].ResetProjectile();
                        enemyList[j].inUse = false;
                    }
                for (int bat = 0; bat < bats.Count; bat++)
                {
                    if (playerBullets[i].CollidesWith(bats[bat]) && bats[bat].inUse)
                    {
                        playerBullets[i].ResetProjectile();
                        bats[bat].inUse = false;
                    }
                }
                for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                {
                    if (playerBullets[i].CollidesWith(projectileEnemies[shooter]) && projectileEnemies[shooter].inUse)
                    {
                        playerBullets[i].ResetProjectile();
                        projectileEnemies[shooter].inUse = false;
                    }
                }
            }



                //Player Fire Left
                if (keyState.IsKeyDown(Keys.Q) && !isShooting && canShoot)
            {
                isShooting = true;
                canShoot = false;
                gameAudio.PlaySFX(0.15f, 4);
                for (int i = 0; i < playerBullets.Count; i++)
                {
                    if (playerBullets2[i].GetInUse() == false)
                    {
                        playerBullets2[i].SetInUse(new Vector2(player.GetPos().X + player.GetSpriteWidth(), player.GetPos().Y + (player.GetSpriteHeight() / 2)));
                        break;
                    }
                }
            }
            if (keyState.IsKeyUp(Keys.Q))
            {
                canShoot = true;
            }
            for (int i = 0; i < playerBullets2.Count; i++)
            {
                if (playerBullets2[i].GetInUse())
                {
                    gameAudio.PlaySFX(0.15f, 4);
                    playerBullets2[i].Update(gameLevel, true);
                }
            }
            for (int i = 0; i < playerBullets2.Count; i++)
            {
                for (int j = 0; j < enemyList.Count; j++)
                    if (playerBullets2[i].CollidesWith(enemyList[j]) && enemyList[j].inUse)
                    {
                        enemyList[j].inUse = false;
                        playerBullets2[i].ResetProjectile();
                        enemyList[i].currentPos = new Vector2(0, 0);
                    }
                for (int bat = 0; bat < bats.Count; bat++)
                {
                    if (playerBullets2[i].CollidesWith(bats[bat]))
                    {
                        playerBullets2[i].ResetProjectile();
                        bats[bat].inUse = false;
                        bats[bat].currentPos = new Vector2(0, 0);
                    }
                }
                for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                {
                    if (playerBullets2[i].CollidesWith(projectileEnemies[shooter]) && projectileEnemies[shooter].inUse)
                    {
                        playerBullets2[i].ResetProjectile();
                        projectileEnemies[shooter].inUse = false;
                        projectileEnemies[shooter].currentPos = new Vector2(0, 0);
                    }
                }
            }


            // Enemy Fire
            int num = Random.Shared.Next(0, 999);
            for (int i = 0; i < projectileEnemies.Count; i++)
                if (projectileEnemies[i].GetPos().X > player.GetPos().X && projectileEnemies[i].inUse)
                {
                    if (num > 992)
                    {
                        for (int j = 0; j < enemyBullets.Count; j++)
                        {
                            if (enemyBullets[j].GetInUse() == false)
                            {
                                enemyBullets[i].SetInUse(new Vector2(projectileEnemies[i].GetPos().X + projectileEnemies[i].GetSpriteWidth(), projectileEnemies[i].GetPos().Y + (projectileEnemies[i].GetSpriteHeight() / 2)));
                                break;
                            }
                        }
                    }
                    for (int j = 0; j < enemyBullets.Count; j++)
                    {
                        if (enemyBullets[j].GetInUse() == true)
                        {
                            enemyBullets[j].Update(gameLevel, true);
                        }
                    }

                }
            for (int i = 0; i < enemyBullets.Count; i++)
            {
                if (enemyBullets[i].CollidesWith(player))
                {
                    enemyBullets[i].ResetProjectile();
                    player.ReduceLife();
                    gameAudio.PlaySFX(0.15f, 6);
                }
            }

                //Bats chase player
                for (int i = 0; i < bats.Count; i++)
            {
                if (bats[i].inUse == true)
                {
                    bats[i].Chase(player);
                    bats[i].SetAnimationState(E_ANIMATIONS.BAT);
                    bats[i].SetCurrentFrame(delta);
                }
            }

            // Enemy movement
            for (int i = 0; i < enemyList.Count; i++)
                if (enemyList[i].inUse == true)
                {
                    if (enemyList[i].direction == 0)
                    {
                        enemyList[i].SetAnimationState(E_ANIMATIONS.LEFT);
                        enemyList[i].SetCurrentFrame(delta);
                        enemyList[i].Left(0,2);
                    }
                    if (enemyList[i].direction == 1)
                    {
                        enemyList[i].SetAnimationState(E_ANIMATIONS.RIGHT);
                        enemyList[i].SetCurrentFrame(delta);
                        enemyList[i].Right(0,2);
                    }
                    if (!enemyList[i].isOnfloor())
                    {
                        enemyList[i].ChangeDirection();
                    }
                }
            // Projectile Enemy Movement
            for (int i = 0; i < projectileEnemies.Count; i++)
                if (projectileEnemies[i].inUse == true)
                {
                    if (projectileEnemies[i].direction == 0)
                    {
                        projectileEnemies[i].SetAnimationState(E_ANIMATIONS.LEFT);
                        projectileEnemies[i].SetCurrentFrame(delta);
                        projectileEnemies[i].Left(0, 2);
                    }
                    if (projectileEnemies[i].direction == 1)
                    {
                        projectileEnemies[i].SetAnimationState(E_ANIMATIONS.RIGHT);
                        projectileEnemies[i].SetCurrentFrame(delta);
                        projectileEnemies[i].Right(0, 2);
                    }
                    if (!projectileEnemies[i].isOnfloor())
                    {
                        projectileEnemies[i].ChangeDirection();
                    }
                }


            // Collision Dectection + response

            for (int i = 0; i < enemyList.Count; i++)
                    for (int bat = 0; bat < bats.Count; bat++)
                        for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                    {
                        if (enemyList[i].CollidesWith(player) == true && enemyList[i].inUse || bats[bat].CollidesWith(player) && bats[bat].inUse || projectileEnemies[shooter].CollidesWith(player) && projectileEnemies[shooter].inUse)
                        {
                            player.ReduceLife();
                            gameAudio.PlaySFX(0.15f, 6);
                            player.ResetPos();
                            enemyList[i].ResetPos();
                            bats[bat].ResetPos();
                            projectileEnemies[shooter].ResetPos();

                        }
                    }


            if (player.GetLives() <= 0)
                {
                    ResetAll(graphicsDevice);
                    // go gameover screen
                    return E_GameStates.GAME_OVER;
                }


                return E_GameStates.GAME;
            
        }
        private void ResetAll(GraphicsDevice graphicsDevice)
        {
            // reset everthing
            isPlaying = false;
            if (MediaPlayer.State == MediaState.Playing)
            {
                MediaPlayer.Stop();
            }
            player.ResetLives();
            player.ResetPos();
            player.ResetScore();
            for (int i = 0; i < enemyList.Count; i++)
            {
                enemyList[i].ResetPos();
            }
            for (int i = 0; i < bats.Count; i++)
            {
                bats[i].ResetPos();
            }
            for (int i = 0; i < projectileEnemies.Count; i++)
            {
                projectileEnemies[i].ResetPos();
            }
            gameLevel.ResetLevel();
            for (int i = 0; i < healthUps.Count; i++)
            {
                healthUps[i].ResetHeathUps();
            }
            for (int i = 0; i < Coins.Count; i++)
            {
                Coins[i].ResetScorePickups();
            }
            renderTarget = new RenderTarget2D(graphicsDevice, (int)gameLevel.GetLevelSize().X, (int)gameLevel.GetLevelSize().Y);

        }

        private void DrawRenderTarget(SpriteBatch spritebatch, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphics)
        {
            graphicsDevice.SetRenderTarget(renderTarget);
            graphicsDevice.Clear(Color.LightBlue);
            Rectangle playerFrame = new Rectangle(0, 0, 52, 72);
            Rectangle collectableFrame = new Rectangle(0, 0, 16, 16);
            spritebatch.Begin();
            for (int i = 0; i < 7; i++)
                for (int background = 0; background < 6; background++)
            {
                spritebatch.Draw(backgrounds[background], new Vector2((backgrounds[background].Width * i) + currentPos.X *0.1f, 120), Color.White);

            }

            gameLevel.Draw(spritebatch);
            player.Draw(spritebatch);

            for (int i = 0; i < enemyList.Count; i++)
            {
                if (enemyList[i].inUse == true)
                {
                    enemyList[i].Draw(spritebatch);
                }
            }
            for (int i = 0; i < bats.Count; i++)
            {
                if (bats[i].inUse == true)
                {
                    bats[i].Draw(spritebatch);
                }
            }
            for (int i = 0; i < projectileEnemies.Count; i++)
            {
                if (projectileEnemies[i].inUse == true)
                {
                    projectileEnemies[i].Draw(spritebatch);
                }
            }
            for (int i = 0; i < playerBullets.Count; i++)
            {
                if (playerBullets[i].GetInUse() == true)
                {
                    playerBullets[i].Draw(spritebatch);
                }
            }
            for (int i = 0; i < playerBullets2.Count; i++)
            {
                if (playerBullets2[i].GetInUse() == true)
                {
                    playerBullets2[i].Draw(spritebatch);
                }
            }
            for (int i = 0; i < enemyBullets.Count; i++)
            {
                if (enemyBullets[i].GetInUse() == true)
                {
                    enemyBullets[i].Draw(spritebatch);
                }
            }
            nextLevel.Draw(spritebatch, collectableFrame);
            for (int i = 0; i < 7;i++)
            {
                spritebatch.Draw(foreground, new Vector2((foreground.Width * i) + currentPos.X * 0.1f,120), Color.White);
            }

            for (int i = 0; i <healthUps.Count; i++)
            {
                if (healthUps[i].inUse == true)
                {
                    healthUps[i].Draw(spritebatch, collectableFrame);
                }
            }
            for (int i = 0; i < Coins.Count; i++)
            {
                if (Coins[i].inUse == true)
                {
                    Coins[i].Draw(spritebatch, collectableFrame);
                }
            }
            spritebatch.End();
            graphicsDevice.SetRenderTarget(null);
        }
        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, HUD gameHud, GraphicsDeviceManager graphics)
        {
            DrawRenderTarget(spriteBatch, graphicsDevice,graphics);
            graphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();

            int rectx = (int)player.GetPos().X - graphics.PreferredBackBufferWidth / 2;
            if (rectx > (int)GetLevelWH().X - graphics.PreferredBackBufferWidth)
            {
                rectx = (int)GetLevelWH().X - graphics.PreferredBackBufferWidth;
            }
            else if (rectx < 0)
            {
                rectx = 0;
            }
            int recty = (int)player.GetPos().Y - graphics.PreferredBackBufferHeight / 2;
            if (recty > (int)GetLevelWH().Y - graphics.PreferredBackBufferHeight)
            {
                recty = (int)GetLevelWH().Y - graphics.PreferredBackBufferHeight;
            }
            else if (recty < 0)
            {
                recty = 0;
            }
            spriteBatch.Draw(renderTarget, new Vector2(0, 0), new Rectangle(rectx, recty, graphics.PreferredBackBufferWidth, graphics.PreferredBackBufferHeight), Color.White);

            gameHud.SetMessage("This is the Game Play screen. Level: " + GetLevelNumber());
            gameHud.DrawString(spriteBatch, new Vector2((graphics.PreferredBackBufferWidth / 2) - 512, 0), Color.Blue);
            gameHud.SetMessage("Lives: ");
            gameHud.DrawString(spriteBatch, new Vector2(20, 0), Color.Blue);
            gameHud.DrawLives(spriteBatch, new Vector2(0, 10), player.GetLives());
            gameHud.SetMessage("Score: " + GetScore());
            gameHud.DrawString(spriteBatch, new Vector2(graphics.PreferredBackBufferWidth - 400,0), Color.Blue);
            spriteBatch.End();
        }
        public Vector2 GetLevelWH()
        {
            return gameLevel.GetLevelSize();
        }
        public int GetScore()
        {
            return player.GetScore();
        }
    }
}
