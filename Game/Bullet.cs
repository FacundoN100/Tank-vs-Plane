using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{

    public class Bullet : GameObject
    {
        private float _moveSpeed;
        private Animation idleAnimation;
        private Enemy _enemy;
        private Collider colliderControler = new Collider();

        public event Action<Bullet> OnDesactivate;


        public Bullet(string imagePath, Vector2 position, float moveSpeed, Vector2 scale, float angle): base(position, scale, angle)
        {
            _enemy = LevelController.Enemy;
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
                Texture frame = Game.GetTexture($"Animations/IdleBullet/{i}.png");
                idleTextures.Add(frame);
            }
            idleAnimation = new Animation(true, "Idle", .1f, idleTextures);
            currentAnimation = idleAnimation;
        }

        public void CheckCollisionScreen()
        {
            if (Transform.Position.Y < 0)
            {
                DestroyBullet();
            }
        } 

        public void DestroyBullet()
        {
            OnDesactivate?.Invoke(this);
            GameManager.Instance.LevelController.gameObjects.Remove(this);

        }

        /*public void CheckCollision()
        {
            float distanceX = Math.Abs(_enemy.Transform.Position.X) - _transform.Position.X;
            float distanceY = Math.Abs(_enemy.Transform.Position.Y) - _transform.Position.Y;

            float sumHalfWidths = _enemy.Renderer.Texture.Width / 2 + _renderer.Texture.Width / 2;
            float sumHalfHeights = _enemy.Renderer.Texture.Height / 2 + _renderer.Texture.Height / 2;

            
            if (colliderControler.CheckCollision(_enemy, this))
            {
                //GameManager.Instance.ChangeGameState(GameState.WinScreen);
                GameManager.Instance.LevelController.gameObjects.Remove(this);
            }
        }*/
        public void CheckCollisionBullets()
        {
            for (int i = 0; i < GameManager.Instance.LevelController.gameObjects.Count; i++)
            {
                GameObject go = GameManager.Instance.LevelController.gameObjects[i];
                if (go is IDamageable)
                {
                    float distanceX = Math.Abs(go.Transform.Position.X - _transform.Position.X);
                    float distanceY = Math.Abs(go.Transform.Position.Y - _transform.Position.Y);

                    float sumHalfWidths = go.Renderer.Texture.Width / 2 * go.Transform.Scale.X + _renderer.Texture.Width / 2 * _transform.Scale.X;
                    float sumHalfHeights = go.Renderer.Texture.Height / 2 * go.Transform.Scale.Y + _renderer.Texture.Height / 2 * _transform.Scale.Y;
                    if (distanceX <= sumHalfWidths && distanceY <= sumHalfHeights)
                    {
                        go.GetDamage(50);
                        go.Destroy();
                        DestroyBullet();
                    }
                }
            }


        }

        public override void Update()
        {
            CheckCollisionScreen();
            CheckCollisionBullets();
            currentAnimation.Update();
            _transform.Translate(Vector2.VectorUP, _moveSpeed);
        }
    }
}
