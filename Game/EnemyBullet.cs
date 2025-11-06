using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class EnemyBullet : GameObject
    {
        private float _moveSpeed;
        private Animation idleAnimation;
        private Character _tank;
        private Collider colliderControler = new Collider();

        public EnemyBullet(string imagePath, Vector2 position, float moveSpeed, Vector2 scale, float angle): base(position, scale, angle)
        {
            _tank = LevelController.Tank;
            _transform = new Transform(position, scale, angle);
            _moveSpeed = moveSpeed;
            CreateAnimations();
            
            _renderer = new Renderer(currentAnimation);
        }
        protected override void CreateAnimations()
        {
            List<Texture> idleTextures = new List<Texture>();
            for (int i = 1; i < 2; i++)
            {
                Texture frame = Game.GetTexture($"Animations/IdleEnemyBullet/{i}.png");
                idleTextures.Add(frame);
            }
            idleAnimation = new Animation(true, "Idle", .1f, idleTextures);
            currentAnimation = idleAnimation;
        }
        public void CheckCollision()
        {
            

            if (colliderControler.CheckCollision(_tank, this))
            {
                _tank.LifeController.GetDamage(25);
                GameManager.Instance.LevelController.gameObjects.Remove(this);


            }
        }

        public override void Update()
        {
            CheckCollision();
            currentAnimation.Update();
            _transform.Translate(Vector2.VectorDOWN, _moveSpeed);
        }
    }
}
