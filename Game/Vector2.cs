using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public struct Vector2
    {
        public static Vector2 VectorRIGHT => new Vector2(1, 0);
        public static Vector2 VectorLEFT => new Vector2(-1, 0);
        public static Vector2 VectorUP => new Vector2(0, -1);
        public static Vector2 VectorDOWN => new Vector2(0, 1);

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; set; }
        public float Y { get; set; }



        public string ToString() => $"Vector2 X : {X} / Y : {Y}";
    }
}
