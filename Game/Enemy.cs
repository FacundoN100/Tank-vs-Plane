using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class Enemy : GameObject, IDamageable
    {
        private float _moveSpeed;
        private Animation idleAnimation;
        private DateTime lastShot;
        private float cooldown;

        private LifeControllerEnemy lifeController;

        public LifeControllerEnemy LifeController => lifeController;
        public Enemy(string imagePath, Vector2 position, float moveSpeed, Vector2 scale, float angle) :base(position, scale, angle)
        {
            _transform = new Transform(position, scale, angle);
            lifeController = new LifeControllerEnemy(100);
            cooldown = 1f;
            _moveSpeed = moveSpeed;
            CreateAnimations();
            
            _renderer = new Renderer(currentAnimation);

        }
        protected override void CreateAnimations()
        {
            List<Texture> idleTextures = new List<Texture>();
            for (int i = 1; i < 2; i++)
            {
                Texture frame = Game.GetTexture($"Animations/IdleEnemy/{i}.png");
                idleTextures.Add(frame);
            }
            idleAnimation = new Animation(true, "Idle", .1f, idleTextures);
            currentAnimation = idleAnimation;
        }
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
        public override void Update()
        {
            currentAnimation.Update();

            _transform.Translate(Vector2.VectorRIGHT, _moveSpeed);


            if (_transform.Position.X >= 1280)
            {
                _transform.SetPositon(new Vector2(-_renderer.Texture.Width, _transform.Position.Y));
            }
            DateTime currentTime = DateTime.Now;
            if ((currentTime - lastShot).TotalSeconds >= cooldown)
            {
                EnemyBullet enemybullet = new EnemyBullet("AvionVMisil.png", new Vector2(Transform.Position.X + Renderer.Texture.Width / 2 / 2, Transform.Position.Y + Renderer.Texture.Width / 2), 300f, new Vector2(1f, 1f), 0);


                if (enemybullet != null)
                {
                    enemybullet.Transform.SetPositon(Transform.Position);
                    GameManager.Instance.LevelController.gameObjects.Add(enemybullet);
                }
                lastShot = currentTime;
            }
        }
    }
}
