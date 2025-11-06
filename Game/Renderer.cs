using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class Renderer
    {

        public Texture Texture => _texture;

        private Texture _texture;
        private Animation _anim;

        public Renderer(Animation anim)
        {
            _anim = anim;
            _texture = _anim.CurrentFrame;
        }

        public void Render(Transform transform)
        {
            _texture = _anim.CurrentFrame;
            Game.Draw(_texture, 
                transform.Position.X, transform.Position.Y,
                transform.Scale.X, transform.Scale.Y);
        }
    }
}
