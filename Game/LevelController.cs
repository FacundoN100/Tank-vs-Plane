using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class LevelController
    {
        private static Time _time;

        public List<GameObject> gameObjects { get; set; } = new List<GameObject>();

        private static Character _tank;
        public static Character Tank { get { return _tank; } }
        private static Enemy _enemy;
        public static Enemy Enemy { get { return _enemy; } }
        //public  List<Bullet> bullets = new List<Bullet>();
        //public  List<EnemyBullet> enemybullets = new List<EnemyBullet>();

        

        private static TankCanon _canon;

        public void Initialization()
        {
            _time.Initialize();

            _tank = new Character("Tanque.png", new Vector2(1280 / 2, 720 - 300 / 2), 300f, new Vector2(.5f, .5f), 0);

            //gameObjects.Add(EnemyFactory.CreateEnemy(EnemyType.Fast, new Vector2(100, 200))); 

            //_enemy = new Enemy (EnemyFactory.CreateEnemy(EnemyType.Normal, new Vector2(1280 / 2, 0)));
            gameObjects.Add(EnemyFactory.CreateEnemy(EnemyType.Fast, new Vector2(-150, 0)));
            gameObjects.Add(EnemyFactory.CreateEnemy(EnemyType.Normal, new Vector2(-150, 0)));

           // _enemy = EnemyFactory.CreateEnemy(EnemyType.Normal, new Vector2(0, 0));//new Enemy("AvionVerde.png", new Vector2(1280 / 2, 0), 300f, new Vector2(1f, 1f), 0);
            //_enemy = EnemyFactory.CreateEnemy(EnemyType.Fast, new Vector2(-100, 0));
            _canon = new TankCanon("TanqueCN.png", new Vector2(Tank.Transform.Position.X + 100, Tank.Transform.Position.Y + 20), 300f, new Vector2(.5f, .5f), 0);

        }

        public void Update()
        {
            //_enemy.Update();
            _tank.Update();
            _canon.Update();
           // foreach (Bullet bullet in bullets) bullet.Update();
            //foreach (EnemyBullet enemybullet in enemybullets) enemybullet.Update();
            try
            {
                foreach (GameObject gameObject in gameObjects) gameObject.Update();
            }

            catch { System.IO.IOException e = null; }
            {
                Console.WriteLine("aaaaaaaaaaaaaa");
            }


            _time.Update();
        }

        public void Render()
        {

            Game.Draw("ground.png", -30f, 720 - 150 * .7f, .7f, .7f);
            //_enemy.Render();
            _tank.Render();
            _canon.Render();
            //foreach (Bullet bullet in bullets) bullet.Render();
            //foreach (EnemyBullet enemybullet in enemybullets) enemybullet.Render();
            foreach (GameObject gameObject in gameObjects) gameObject.Render();

        }

        public  void CreateBullet()
        {
            gameObjects.Add(new Bullet("TanqueBala.png", new Vector2(Tank.Transform.Position.X + Tank.Renderer.Texture.Width / 2 / 2, Tank.Transform.Position.Y), 200f, new Vector2(1f, 1f), 0));
        }
        public  void CreateEnemyBullet()
        {
            gameObjects.Add(new EnemyBullet("AvionVMisil.png", new Vector2(Enemy.Transform.Position.X + Enemy.Renderer.Texture.Width / 2 / 2, Enemy.Transform.Position.Y + Enemy.Renderer.Texture.Width / 2), 300f, new Vector2(1f, 1f), 0));
        }
    }
}
