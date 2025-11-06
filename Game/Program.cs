using System;
using System.Collections.Generic;

namespace TestEngine
{
    public class Program
    {

        
        
        static void Main(string[] args)
        {
            Game.Initialize("Game", 1280, 720);
            Initialization();

            while(true)
            {
                Update();
                Render();
            }
        }

        private static void Initialization()
        {
            GameManager.Instance.Initialization();
        }

        public static void Update()
        {
            GameManager.Instance.Update();
        }

        public static void Render()
        {
            GameManager.Instance.Render();
        }
    }
}