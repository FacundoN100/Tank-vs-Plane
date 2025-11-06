using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class TankCanon
    {
        private Renderer _renderer;
        private Transform _transform;
        private float _moveSpeed;
        private Animation idleAnimation;
        private Animation currentAnimation;

        public TankCanon(string imagePath, Vector2 position, float moveSpeed, Vector2 scale, float angle)
        {
            _transform = new Transform(position, scale, angle);
            _moveSpeed = moveSpeed;
            CreateAnimations();
            currentAnimation = idleAnimation;
            _renderer = new Renderer(currentAnimation);
        }

        private void CreateAnimations()
        {
            List<Texture> idleTextures = new List<Texture>();
            for (int i = 1; i < 2; i++)
            {
                Texture frame = Game.GetTexture($"Animations/IdleCanon/{i}.png");
                idleTextures.Add(frame);
            }
            idleAnimation = new Animation(true, "Idle", .1f, idleTextures);
        }
        public void Update()
        {
            currentAnimation.Update();
            if (Game.GetKey(Keys.D) && _transform.Position.X < 1280)
            {
                _transform.Translate(Vector2.VectorRIGHT, _moveSpeed);
            }

            if (Game.GetKey(Keys.A) && _transform.Position.X > 100)
            {
                _transform.Translate(Vector2.VectorLEFT, _moveSpeed);
            }
        }
        public void Render() => _renderer.Render(_transform);
    }
}
