using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class Character : GameObject, IDamageable
    {
        //Properties
        private Animation moveAnimation;
        public NotDynamicBulletPool bulletsPool;

        private float _moveSpeed;
        private DateTime lastShot;
        private float cooldown;
        private LifeController lifeController;

        public LifeController LifeController => lifeController;


        public Character(string imagePath, Vector2 position, float moveSpeed, Vector2 scale, float angle): base(position, scale, angle)
        {
            _transform = new Transform(position, scale, angle);
            lifeController = new LifeController(100);
            _moveSpeed = moveSpeed;
            cooldown = 1f;
            bulletsPool = new NotDynamicBulletPool(5);
            //lifeController.OnGetDamage += OnGetDamageHandler;
            

            CreateAnimations();
         //   currentAnimation = moveAnimation;
            _renderer = new Renderer(currentAnimation);

        }

        /*private void OnGetDamageHandler()
        {
            Game.Debug("recibio daño");
        }*/

        public override void GetDamage(int damage)
        {
            lifeController.GetDamage(damage);
        }

        public override void Destroy()
        {
            if (lifeController.IsAlive == false)
            {
                GameManager.Instance.LevelController.gameObjects.Remove(this);
            }

        }
        protected override void CreateAnimations()
        {
            List<Texture> moveTextures = new List<Texture>();
            for (int i = 1; i < 11; i++)
            {
                Texture frame = Game.GetTexture($"Animations/Move/{i}.png");
                moveTextures.Add(frame);
            }
            moveAnimation = new Animation(true, "Move", .1f, moveTextures);
            currentAnimation = moveAnimation;
        }

        public override void Update()
        {
            ImputReading();
            currentAnimation.Update();

            if (Game.GetKey(Keys.D) && _transform.Position.X < 1280)
            {
               _transform.Translate(Vector2.VectorRIGHT, _moveSpeed);
            }

            if (Game.GetKey(Keys.A) && _transform.Position.X > 0)
            {
                _transform.Translate(Vector2.VectorLEFT, _moveSpeed);
            }
            
        }
        private void ImputReading()
        {
            if (Game.GetKey(Keys.W)) Shoot();
        }

        private void Shoot()
        {
            DateTime currentTime = DateTime.Now;
            if ((currentTime - lastShot).TotalSeconds >= cooldown)
            {
                Bullet bullet = bulletsPool.GetBullet();

                if (bullet != null)
                {
                    bullet.Transform.SetPositon(Transform.Position);
                    GameManager.Instance.LevelController.gameObjects.Add(bullet);
                }
                lastShot = currentTime;
            }
        }
    }
}
