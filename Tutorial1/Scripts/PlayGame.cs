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
        public static PlayGame self;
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
        private ContentManager contentManager;

        //parallax stuff
        private List<Texture2D> backgrounds = new List<Texture2D>();
        private Texture2D foreground;
        private Vector2 currentPos;

        //Fire Mechanic Variables
        private double shotTimer;
        private List<Projectile> playerBulletsRight;
        private List<Projectile> playerBulletsLeft;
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
            self = this;
            gameAudio = GA;
            isPlaying = false;
            isShooting = false;
            canShoot = true;
            shotTimer = shotTimerLimit;
            // Instantiate Map
            Rectangle entityRenderFrame = new Rectangle(52 * 9, 0, 52, 72);
            gameLevel = new Level();

            Rectangle collectableRenderFrame = new Rectangle(0, 0, 16, 16);
            Rectangle projectileRenderFrame = new Rectangle(0, 0, 16, 16);
            JumpIsPressed = false;
            // Instantiate Object Lists

            playerBulletsRight = new List<Projectile>();
            playerBulletsLeft = new List<Projectile>();
            enemyBullets = new List<Projectile>();
            Coins = new List<Score>();
            healthUps = new List<HealthUp>();
            // Instantiate EnemyType Lists
            enemyList = new List<Enemy>();
            projectileEnemies = new List<Enemy>();
            bats = new List<Enemy>();

            // parallax stuff
            currentPos = new Vector2(0, 0);
        }

        public void LoadContent(ContentManager content, GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
        {
            contentManager = content;
            gameLevel.LoadContent(content, "CaveWall");

            renderTarget = new RenderTarget2D(graphicsDevice, (int)gameLevel.GetLevelSize().X, (int)gameLevel.GetLevelSize().Y);

            //Dynamic Viewport Sizing
            Vector2 mapCalculatedDimensions = gameLevel.GetLevelSize();
            graphics.PreferredBackBufferWidth = 1536;
            graphics.PreferredBackBufferHeight = 768;
            graphics.ApplyChanges();

            for (int fire = 0; fire < maxPlayerBullets; fire++)
            {
                playerBulletsRight.Add(new Projectile(content, graphicsDevice, graphics, 15));
                playerBulletsRight[fire].LoadContent("FireR");
            }
            for (int fire = 0; fire < maxPlayerBullets; fire++)
            {
                playerBulletsLeft.Add(new Projectile(content, graphicsDevice, graphics, 15));
                playerBulletsLeft[fire].LoadContent("FireL");
            }
            for (int arrow = 0; arrow < maxEnemyBullets; arrow++)
            {
                enemyBullets.Add(new Projectile(content, graphicsDevice, graphics, 10));
                enemyBullets[arrow].LoadContent("Arrow");
            }
            for (int bat = 0; bat < gameLevel.batSpawnPoints.Count; bat++)
            {
                bats.Add(new Enemy(gameLevel.batSpawnPoints[bat], gameLevel, new Rectangle(0, 0, 32, 32), gameAudio));
                bats[bat].LoadContent(content, "bat enemy 32x32");
            }
            for (int orc = 0; orc < gameLevel._enemySpawnPoints.Count; orc++)
            {
                enemyList.Add(new Enemy(gameLevel._enemySpawnPoints[orc], gameLevel, new Rectangle(0, 0, 52, 72), gameAudio));
                enemyList[orc].LoadContent(content, "Orc2");
            }
            for (int shooter = 0; shooter < gameLevel.rangeSpawnPoints.Count; shooter++)
            {
                projectileEnemies.Add(new Enemy(gameLevel.rangeSpawnPoints[shooter], gameLevel, new Rectangle(52 * 6, 0, 52, 72), gameAudio));
                projectileEnemies[shooter].LoadContent(content, "Orc2");
            }
            for (int coin = 0; coin < gameLevel.coinPickUps.Count; coin++)
            {
                Coins.Add(new Score(gameLevel.coinPickUps[coin], gameLevel, new Rectangle(0, 0, 16, 16)));
                Coins[coin].LoadContent(content, "CoinSheet");
            }
            for (int heart = 0; heart < gameLevel.healthPickUps.Count; heart++)
            {
                healthUps.Add(new HealthUp(gameLevel.healthPickUps[heart], gameLevel, new Rectangle(0, 0, 16, 16)));
                healthUps[heart].LoadContent(content, "heart_16x16");
            }
            player = new Player(gameLevel.playerspawn, 3, gameLevel, new Rectangle(52 * 9, 0, 52, 72), gameAudio);
            nextLevel = new LevelSwap(gameLevel.nextLevelSpawnPoint, gameLevel, new Rectangle(0, 0, 16, 16));
            nextLevel.LoadContent(content, "nextlevel");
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


        public E_GameStates Update(Game1 game, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphics, GameTime gameTime, ContentManager content)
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

            // Coin animation
            for (int i = 0; i < Coins.Count; i++)
            {
                Coins[i].SetAnimationState(E_CollectableAnim.IDLE);
                Coins[i].SetCurrentFrame(delta);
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
            for (int heart = 0; heart < healthUps.Count; heart++)
            {
                if (playerCollider.Intersects(healthUps[heart].GetCollider()) && healthUps[heart].inUse == true && player.currentLives! > player.initialLives)
                {
                    gameAudio.PlaySFX(0.15f, 7);
                    healthUps[heart].IncreaseHealth(player);
                    healthUps[heart].inUse = false;
                }
                else if (playerCollider.Intersects(healthUps[heart].GetCollider()) && healthUps[heart].inUse && player.currentLives == player.initialLives)
                {
                    player.score = player.score + 100;
                    healthUps[heart].inUse = false;
                }
            }
            //player colliders with coin
            for (int coin = 0; coin < Coins.Count; coin++)
            {
                if (playerCollider.Intersects(Coins[coin].GetCollider()) && Coins[coin].inUse == true)
                {
                    gameAudio.PlaySFX(0.15f, 5);
                    Coins[coin].IncreaseScore(player);
                    Coins[coin].inUse = false;
                }
            }
            //player collides with levelswap
            if (playerCollider.Intersects(levelCollider))
            {
                if (gameLevel.GetLevelNumber() == 1)
                {
                    gameLevel.NextLevel();
                    Coins.Clear();
                    healthUps.Clear();
                    playerBulletsLeft.Clear();
                    playerBulletsRight.Clear();
                    enemyBullets.Clear();
                    enemyList.Clear();
                    bats.Clear();
                    projectileEnemies.Clear();
                    nextLevel.LoadLevelEntities(content, graphicsDevice, graphics);
                    player.currentPos = gameLevel.playerspawn;
                    nextLevel.position = gameLevel.nextLevelSpawnPoint;
                }
                else
                {
                    return E_GameStates.VICTORY;
                }
            }


            KeyboardState keyState = Keyboard.GetState();
            //return to Menu
            if (keyState.IsKeyDown(Keys.Escape))
            {
                return E_GameStates.MENU;
            }
            if (keyState.IsKeyDown(Keys.P))
            {
                return E_GameStates.VICTORY;
            }

            // Player controls
            player.JumpOrFall();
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
                for (int fire = 0; fire < playerBulletsRight.Count; fire++)
                {
                    if (playerBulletsRight[fire].GetInUse() == false)
                    {
                        playerBulletsRight[fire].SetInUse(new Vector2(player.GetPos().X + player.GetSpriteWidth(), player.GetPos().Y + (player.GetSpriteHeight() / 2)));
                        break;
                    }
                }
            }
            if (keyState.IsKeyUp(Keys.E))
            {
                canShoot = true;
            }
            for (int fire = 0; fire < playerBulletsRight.Count; fire++)
            {
                if (playerBulletsRight[fire].GetInUse())
                {
                    playerBulletsRight[fire].Update(gameLevel, false);
                    gameAudio.PlaySFX(0.15f, 4);
                }
            }
            for (int fire = 0; fire < playerBulletsRight.Count; fire++)
            {
                for (int orc = 0; orc < enemyList.Count; orc++)
                    if (playerBulletsRight[fire].CollidesWith(enemyList[orc]) && enemyList[orc].inUse)
                    {
                        playerBulletsRight[fire].ResetProjectile();
                        enemyList[orc].inUse = false;
                        player.score += 100;
                        enemyList[orc].currentPos = new Vector2(0, 0);
                    }
                for (int bat = 0; bat < bats.Count; bat++)
                {
                    if (playerBulletsRight[fire].CollidesWith(bats[bat]) && bats[bat].inUse)
                    {
                        playerBulletsRight[fire].ResetProjectile();
                        bats[bat].inUse = false;
                        player.score += 100;
                        bats[bat].currentPos = new Vector2(0, 0);
                    }
                }
                for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                {
                    if (playerBulletsRight[fire].CollidesWith(projectileEnemies[shooter]) && projectileEnemies[shooter].inUse)
                    {
                        playerBulletsRight[fire].ResetProjectile();
                        projectileEnemies[shooter].inUse = false;
                        player.score += 100;
                        projectileEnemies[shooter].currentPos = new Vector2(0, 0);

                    }
                }
                for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
                {
                    if (playerBulletsLeft[fire].CollidesWith(projectileEnemies[arrow]) && projectileEnemies[arrow].inUse)
                    {
                        playerBulletsLeft[fire].ResetProjectile();
                        projectileEnemies[arrow].inUse = false;
                        playerBulletsLeft[arrow].ResetProjectile();

                    }
                }
            }



            //Player Fire Left
            if (keyState.IsKeyDown(Keys.Q) && !isShooting && canShoot)
            {
                isShooting = true;
                canShoot = false;
                for (int fire = 0; fire < playerBulletsLeft.Count; fire++)
                {
                    if (playerBulletsLeft[fire].GetInUse() == false)
                    {
                        playerBulletsLeft[fire].SetInUse(new Vector2(player.GetPos().X + player.GetSpriteWidth(), player.GetPos().Y + (player.GetSpriteHeight() / 2)));
                        break;
                    }
                }
            }
            if (keyState.IsKeyUp(Keys.Q))
            {
                canShoot = true;
            }
            for (int fire = 0; fire < playerBulletsLeft.Count; fire++)
            {
                if (playerBulletsLeft[fire].GetInUse())
                {
                    gameAudio.PlaySFX(0.15f, 4);
                    playerBulletsLeft[fire].Update(gameLevel, true);
                }
            }
            for (int fire = 0; fire < playerBulletsLeft.Count; fire++)
            {
                for (int orc = 0; orc < enemyList.Count; orc++)
                    if (playerBulletsLeft[fire].CollidesWith(enemyList[orc]) && enemyList[orc].inUse)
                    {
                        enemyList[orc].inUse = false;
                        playerBulletsLeft[fire].ResetProjectile();
                        player.score += 100;
                        enemyList[orc].currentPos = new Vector2(0, 0);
                    }
                for (int bat = 0; bat < bats.Count; bat++)
                {
                    if (playerBulletsLeft[fire].CollidesWith(bats[bat]))
                    {
                        playerBulletsLeft[fire].ResetProjectile();
                        bats[bat].inUse = false;
                        player.score += 100;
                        bats[bat].currentPos = new Vector2(0, 0);
                    }
                }
                for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                {
                    if (playerBulletsLeft[fire].CollidesWith(projectileEnemies[shooter]) && projectileEnemies[shooter].inUse)
                    {
                        playerBulletsLeft[fire].ResetProjectile();
                        projectileEnemies[shooter].inUse = false;
                        player.score += 100;
                        projectileEnemies[shooter].currentPos = new Vector2(0, 0);

                    }
                }
                for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
                {
                    if (playerBulletsLeft[fire].CollidesWith(projectileEnemies[arrow]) && projectileEnemies[arrow].inUse)
                    {
                        playerBulletsLeft[fire].ResetProjectile();
                        projectileEnemies[arrow].inUse = false;
                        playerBulletsLeft[arrow].ResetProjectile();

                    }
                }
            }


            // Enemy Fire
            int num = Random.Shared.Next(0, 999);
            for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                if (projectileEnemies[shooter].GetPos().X > player.GetPos().X && projectileEnemies[shooter].inUse)
                {
                    if (num > 992)
                    {
                        for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
                        {
                            if (enemyBullets[arrow].GetInUse() == false)
                            {
                                enemyBullets[arrow].SetInUse(new Vector2(projectileEnemies[shooter].GetPos().X + projectileEnemies[shooter].GetSpriteWidth(), projectileEnemies[shooter].GetPos().Y + (projectileEnemies[shooter].GetSpriteHeight() / 2)));
                                break;
                            }
                        }
                    }
                    for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
                    {
                        if (enemyBullets[arrow].GetInUse() == true)
                        {
                            enemyBullets[arrow].Update(gameLevel, true);
                        }
                    }

                }
            for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
            {
                if (enemyBullets[arrow].CollidesWith(player))
                {
                    enemyBullets[arrow].ResetProjectile();
                    player.ReduceLife();
                    gameAudio.PlaySFX(0.15f, 6);
                }
            }

            //Bats chase player
            for (int bat = 0; bat < bats.Count; bat++)
            {
                if (bats[bat].inUse == true)
                {
                    bats[bat].Chase(player);
                    bats[bat].SetAnimationState(E_ANIMATIONS.BAT);
                    bats[bat].SetCurrentFrame(delta);
                }
            }

            // Enemy movement
            for (int orc = 0; orc < enemyList.Count; orc++)
                if (enemyList[orc].inUse == true)
                {
                    if (enemyList[orc].direction == 0)
                    {
                        enemyList[orc].SetAnimationState(E_ANIMATIONS.LEFT);
                        enemyList[orc].SetCurrentFrame(delta);
                        enemyList[orc].Left(0, 2);
                    }
                    if (enemyList[orc].direction == 1)
                    {
                        enemyList[orc].SetAnimationState(E_ANIMATIONS.RIGHT);
                        enemyList[orc].SetCurrentFrame(delta);
                        enemyList[orc].Right(0, 2);
                    }
                    if (!enemyList[orc].isOnfloor())
                    {
                        enemyList[orc].ChangeDirection();
                    }
                }
            // Projectile Enemy Movement
            for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                if (projectileEnemies[shooter].inUse == true)
                {
                    if (projectileEnemies[shooter].direction == 0)
                    {
                        projectileEnemies[shooter].SetAnimationState(E_ANIMATIONS.LEFT);
                        projectileEnemies[shooter].SetCurrentFrame(delta);
                        projectileEnemies[shooter].Left(0, 2);
                    }
                    if (projectileEnemies[shooter].direction == 1)
                    {
                        projectileEnemies[shooter].SetAnimationState(E_ANIMATIONS.RIGHT);
                        projectileEnemies[shooter].SetCurrentFrame(delta);
                        projectileEnemies[shooter].Right(0, 2);
                    }
                    if (!projectileEnemies[shooter].isOnfloor())
                    {
                        projectileEnemies[shooter].ChangeDirection();
                    }
                }


            // Collision Dectection + response

            for (int orc = 0; orc < enemyList.Count; orc++)
                for (int bat = 0; bat < bats.Count; bat++)
                    for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
                    {
                        if (enemyList[orc].CollidesWith(player) == true && enemyList[orc].inUse || bats[bat].CollidesWith(player) && bats[bat].inUse || projectileEnemies[shooter].CollidesWith(player) && projectileEnemies[shooter].inUse)
                        {
                            player.ReduceLife();
                            gameAudio.PlaySFX(0.15f, 6);
                            player.ResetPos();
                            enemyList[orc].ResetPos();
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
        public void ResetAll(GraphicsDevice graphicsDevice)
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
            for (int orc = 0; orc < enemyList.Count; orc++)
            {
                enemyList[orc].ResetPos();
                enemyList[orc].inUse = true;
            }
            for (int bat = 0; bat < bats.Count; bat++)
            {
                bats[bat].ResetPos();
                bats[bat].inUse = true;
            }
            for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
            {
                projectileEnemies[shooter].ResetPos();

            }
            for (int heart = 0; heart < healthUps.Count; heart++)
            {
                healthUps[heart].ResetHeathUps();
            }
            for (int coin = 0; coin < Coins.Count; coin++)
            {
                Coins[coin].ResetScorePickups();
            }
            gameLevel.ResetLevel();

            renderTarget = new RenderTarget2D(graphicsDevice, (int)gameLevel.GetLevelSize().X, (int)gameLevel.GetLevelSize().Y);

        }

        private void DrawRenderTarget(SpriteBatch spritebatch, GraphicsDevice graphicsDevice, GraphicsDeviceManager graphics)
        {
            graphicsDevice.SetRenderTarget(renderTarget);
            graphicsDevice.Clear(Color.LightBlue);
            Rectangle playerFrame = new Rectangle(0, 0, 52, 72);
            Rectangle collectableFrame = new Rectangle(0, 0, 16, 16);
            spritebatch.Begin();
            for (int background = 0; background < 7; background++)
                for (int backgroundTex = 0; backgroundTex < 6; backgroundTex++)
                {
                    spritebatch.Draw(backgrounds[backgroundTex], new Vector2((backgrounds[backgroundTex].Width * background) + currentPos.X * 0.1f, 120), Color.White);

                }

            gameLevel.Draw(spritebatch);
            player.Draw(spritebatch);
            nextLevel.Draw(spritebatch);
            for (int orc = 0; orc < enemyList.Count; orc++)
            {
                if (enemyList[orc].inUse == true)
                {
                    enemyList[orc].Draw(spritebatch);
                }
            }
            for (int bat = 0; bat < bats.Count; bat++)
            {
                if (bats[bat].inUse == true)
                {
                    bats[bat].Draw(spritebatch);
                }
            }
            for (int shooter = 0; shooter < projectileEnemies.Count; shooter++)
            {
                if (projectileEnemies[shooter].inUse == true)
                {
                    projectileEnemies[shooter].Draw(spritebatch);
                }
            }
            for (int fire = 0; fire < playerBulletsRight.Count; fire++)
            {
                if (playerBulletsRight[fire].GetInUse() == true)
                {
                    playerBulletsRight[fire].Draw(spritebatch);
                }
            }
            for (int fire = 0; fire < playerBulletsLeft.Count; fire++)
            {
                if (playerBulletsLeft[fire].GetInUse() == true)
                {
                    playerBulletsLeft[fire].Draw(spritebatch);
                }
            }
            for (int arrow = 0; arrow < enemyBullets.Count; arrow++)
            {
                if (enemyBullets[arrow].GetInUse() == true)
                {
                    enemyBullets[arrow].Draw(spritebatch);
                }
            }
           // nextLevel.Draw(spritebatch, collectableFrame);
            for (int images = 0; images < 7; images++)
            {
                spritebatch.Draw(foreground, new Vector2((foreground.Width * images) + currentPos.X * 0.1f, 120), Color.White);
            }

            for (int heart = 0; heart < healthUps.Count; heart++)
            {
                if (healthUps[heart].inUse == true)
                {
                    healthUps[heart].Draw(spritebatch);
                }
            }
            for (int coin = 0; coin < Coins.Count; coin++)
            {
                if (Coins[coin].inUse == true)
                {
                    Coins[coin].Draw(spritebatch);
                }
            }
            spritebatch.End();
            graphicsDevice.SetRenderTarget(null);
        }
        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, HUD gameHud, GraphicsDeviceManager graphics)
        {
            DrawRenderTarget(spriteBatch, graphicsDevice, graphics);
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
            for (int life = 0; life < 3; life++)
            gameHud.DrawLives(spriteBatch, new Vector2(20, 10), player.GetLives());
            gameHud.SetMessage("Score: " + GetScore());
            gameHud.DrawString(spriteBatch, new Vector2(graphics.PreferredBackBufferWidth - 400, 0), Color.Blue);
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
