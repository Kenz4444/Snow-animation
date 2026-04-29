using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Snow_animation
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


       
        Texture2D snowTexture;
        Rectangle window;
        Rectangle tempSnowflake;
        Random generator;
        List<Rectangle> snowFlakes;
        Vector2 fallSpeed;

       

        

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            generator = new Random();
            snowFlakes = new List<Rectangle>();
            fallSpeed = new Vector2(0, 2);


            Rectangle tempSnowflake;
            for (int i = 0; i < 50; i++)
            {
                tempSnowflake = new Rectangle(
                generator.Next(window.Width),
                generator.Next(window.Height),
                8,
                8);
                snowFlakes.Add(tempSnowflake);
            }

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            snowTexture = Content.Load<Texture2D>("flake");

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            


            for (int i = 0; i < snowFlakes.Count; i++)
            {
                snowFlakes[i] = new Rectangle(
                snowFlakes[i].X + (int)fallSpeed.X,
                snowFlakes[i].Y + (int)fallSpeed.Y,
                snowFlakes[i].Width,
                snowFlakes[i].Height);
                if (snowFlakes[i].Y > window.Height)
                {
                    snowFlakes[i] = new Rectangle(
                    generator.Next(window.Width),
                    generator.Next(-10, 0),
                    8,
                    8);
                }
            }

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);


            _spriteBatch.Begin();

            foreach (Rectangle snowFlake in snowFlakes)
                _spriteBatch.Draw(snowTexture, snowFlake, Color.White);
            
            _spriteBatch.End();


            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
