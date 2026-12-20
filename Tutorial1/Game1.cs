using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Tutorial1.Scripts;
namespace Tutorial1
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SceneManager _sceneManager;
        public static Game1 self;
        public Game1()
        {
            self = this;
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Apply changes to update the viewport
            _graphics.ApplyChanges();
        }



        protected override void Initialize()
        {
            _sceneManager = new SceneManager(Content);
            base.Initialize();
        }
        public void Quit() => Exit();
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _sceneManager.LoadContent(_graphics, GraphicsDevice);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.F1))
                Exit();
            // TODO: Add your update logic here

            _sceneManager.Update(this, gameTime, GraphicsDevice, _graphics, Content);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // Let the manager decide what color to clear the screen based on state
            _sceneManager.Draw(GraphicsDevice, _spriteBatch, _graphics);

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
