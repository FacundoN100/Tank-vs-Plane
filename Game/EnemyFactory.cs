using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public enum EnemyType
    {
        Normal = 0,
        Fast = 1,
    }

    public static class EnemyFactory
    {
        public static Enemy CreateEnemy(EnemyType enemytype, Vector2 position)
        {
            switch (enemytype)
            {
                case EnemyType.Normal:
                    return new Enemy("AvionVerde.png", position, 400, new Vector2(1, 1), 0);
                case EnemyType.Fast:
                    return new Enemy("AvionVerde.png", position, 600, new Vector2(1, 1), 0);
            }
            return null;
        }
    }
}
