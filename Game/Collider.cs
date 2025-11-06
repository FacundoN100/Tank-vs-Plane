using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class Collider
    {
        public bool CheckCollision(GameObject objeto1, GameObject objeto2)
        {
            bool answer = false;

            if (objeto2.Transform.Position.X < objeto1.Transform.Position.X + objeto1.Renderer.Texture.Width / 2.5
                && objeto2.Transform.Position.X > objeto1.Transform.Position.X
                && objeto2.Transform.Position.Y < objeto1.Transform.Position.Y + objeto1.Renderer.Texture.Height / 2.5
                && objeto2.Transform.Position.Y > objeto1.Transform.Position.Y)
            {
                answer = true;
            }
            return answer;
        }
    }
}
