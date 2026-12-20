using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Intrinsics.X86;

namespace Tutorial1.Scripts
{
    public class Level
    {
        private Texture2D wallTexture;
        private Texture2D platformTexture;
        private Texture2D healthTexture;
        private Texture2D scoreTexture;
        private Vector2 wallDimensions;
        public string[] levelContent;
        public List<Vector2> _enemySpawnPoints = new List<Vector2>();
        public List<Vector2> batSpawnPoints = new List<Vector2>();
        public List<Vector2> rangeSpawnPoints = new List<Vector2>();
        public List<Vector2> healthPickUps = new List<Vector2>();
        public List<Vector2> coinPickUps = new List<Vector2>();
        public Vector2 playerspawn;
        public Vector2 nextLevelSpawnPoint;
        public List<Vector2> collidersSpawn = new List<Vector2>();
        private int currentlevelNum;
        public Audio gameAudio;
        public Player player;
        public static Level self;

        public Level()
        {
            self = this;
            currentlevelNum = 1;
            BuildNewLevel();
        }
        public void LoadContent(ContentManager content, string assetName)
        {
            wallTexture = content.Load<Texture2D>(assetName);
            platformTexture = content.Load<Texture2D>("Platform1");
            healthTexture = content.Load<Texture2D>("heart_16x16");
            scoreTexture = content.Load<Texture2D>("coin");
            wallDimensions = new Vector2(wallTexture.Width, wallTexture.Height);
            SetSpawnPoints();
        }

        public void SetSpawnPoints()
        {
            for (int col = 0; col < GetArrayWidth(); col++)
            {
                for (int row = 0; row < GetArrayHeight(); row++)
                {
                    char tileToken = levelContent[row][col];
                    if (tileToken == 'E')
                    {
                        Vector2 spawnPos = new Vector2(wallDimensions.X * col, (wallDimensions.Y * row) + 56);
                        _enemySpawnPoints.Add(spawnPos);
                    }
                    if (tileToken == 'B')
                    {
                        Vector2 spawnPos = new Vector2(wallDimensions.X * col, (wallDimensions.Y * row));
                        batSpawnPoints.Add(spawnPos);
                    }
                    if (tileToken == 'C')
                    {
                        Vector2 spawnPos = new Vector2(wallDimensions.X * col + wallDimensions.X / 2, wallDimensions.Y * row + wallDimensions.Y / 2);
                        coinPickUps.Add(spawnPos);
                    }
                    if (tileToken == 'H')
                    {
                        Vector2 spawnPos = new Vector2(wallDimensions.X * col + wallDimensions.X / 2, wallDimensions.Y * row + wallDimensions.Y / 2);
                        healthPickUps.Add(spawnPos);
                    }
                    if (tileToken == 'P')
                    {
                        playerspawn = new Vector2(wallDimensions.X * col, (wallDimensions.Y * row) + 52);
                    }
                    if (tileToken == 'R')
                    {
                        Vector2 spawnPos = new Vector2(wallDimensions.X * col, (wallDimensions.Y * row) + 56);
                        rangeSpawnPoints.Add(spawnPos);
                    }
                    if (tileToken == 'S')
                    {
                        nextLevelSpawnPoint = new Vector2(wallDimensions.X * col, (wallDimensions.Y * row) + wallDimensions.Y / 2);
                    }
                }
            }
        }

        public void BuildNewLevel()
        {
            string relativePath = $"Content/Levels/Level{currentlevelNum}.txt";

            levelContent = File.ReadAllLines(relativePath);

            foreach (var line in levelContent)
            {
                Console.WriteLine(line);
            }
        }

        public void NextLevel()
        {
            if (currentlevelNum < 2)
            {
                currentlevelNum++;
                BuildNewLevel();
            }
        }
        public void ClearSpawnPoints()
        {
            _enemySpawnPoints.Clear();
            batSpawnPoints.Clear();
            rangeSpawnPoints.Clear();
            healthPickUps.Clear();
            coinPickUps.Clear();
        }
        public void ResetLevel()
        {
            currentlevelNum = 1;
            BuildNewLevel();
        }
        public int GetLevelNumber()
        {
            return currentlevelNum;
        }
        public void SetLevelNumber(int levelNumber)
        {
            currentlevelNum = levelNumber;
        }
        public int GetArrayWidth() => levelContent[0].Length; //columns
        public int GetArrayHeight() => levelContent.Length; //rows

        public Vector2 GetLevelSize()
        {
            float totalPixelWidth = GetArrayWidth() * wallDimensions.X;
            float totalPixelHeight = GetArrayHeight() * wallDimensions.Y;

            return new Vector2(totalPixelWidth, totalPixelHeight);
        }

        public bool IsWall(float pixelX, float pixelY)
        {
            int tileCol = (int)(pixelX / wallDimensions.X);
            int tileRow = (int)(pixelY / wallDimensions.Y);

            if (tileRow < 0 || tileRow >= GetArrayHeight() || tileCol < 0 || tileCol >= GetArrayWidth())
            {
                return true;
            }
            if (levelContent[tileRow][tileCol] == 'W')
            {
                return true;
            }
            return false;
        }
        public Vector2 GetTileDimensions() => wallDimensions;

        public bool IsPlatform(float pixelX, float pixelY)
        {
            int tileCol = (int)(pixelX / wallDimensions.X);
            int tileRow = (int)(pixelY / wallDimensions.Y);
            if (tileRow < 0 || tileRow >= GetArrayHeight() || tileCol < 0 || tileCol >= GetArrayWidth())
            {
                return false;
            }
            if (levelContent[tileRow][tileCol] == 'V')
            {
                return true;
            }
            return false;
        }

        public bool IsInSameRow(float pixelY1, float pixelY2)
        {
            int tileRow1 = (int)(pixelY1 / wallDimensions.Y);
            int tileRow2 = (int)(pixelY2 / wallDimensions.Y);
            if (tileRow1 == tileRow2)
            {
                return true;
            }
            return false;
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            for (int col = 0; col < GetArrayWidth(); col++)
            {
                for (int row = 0; row < GetArrayHeight(); row++)
                {
                    char tileToken = levelContent[row][col];

                    if (tileToken == 'W')
                    {
                        Vector2 renderPosition = new Vector2(wallDimensions.X * col, wallDimensions.Y * row);
                        spriteBatch.Draw(wallTexture, renderPosition, Color.White);
                    }
                    if (tileToken == 'V')
                    {
                        Vector2 renderPosition = new Vector2(wallDimensions.X * col, wallDimensions.Y * row);
                        spriteBatch.Draw(platformTexture, renderPosition, Color.White);
                    }
                }
            }
        }
    }
}
