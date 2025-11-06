using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class Transform
    {
        public Vector2 Position => _position;
        public Vector2 Scale => _scale;
        public float Angle => _angle;


        private Vector2 _position;
        private Vector2 _scale;
        private float _angle;

        public Transform(Vector2 position, Vector2 scale, float angle)
        {
            _position = position;
            _scale = scale;
            _angle = angle;
        }

        public void SetPositon(Vector2 position) => _position = position;

        public void Rotate(float direction, float speed) => _angle += direction * speed * Time.DeltaTime;


        public void Translate(Vector2 direction, float speed)
        {
            _position.X += direction.X * speed * Time.DeltaTime;
            _position.Y += direction.Y * speed * Time.DeltaTime;
        }
    }
}
