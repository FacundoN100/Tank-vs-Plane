using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class NotDynamicBulletPool
    {
        private List<Bullet> bulletsInUse = new List<Bullet>();
        private List<Bullet> BulletsAvailables = new List<Bullet>();

        public NotDynamicBulletPool(int capacity)
        {
            for (int i = 0; i < capacity; i++)
            {
                Bullet bullet = new Bullet("TanqueBala.png", new Vector2(0, 0), 650, new Vector2(1f, 1f), 0);
                bullet.OnDesactivate += RecycleBullet;
                BulletsAvailables.Add(bullet);
            }
        }

        public Bullet GetBullet()
        {
            Bullet bulletToReturn = null;

            if (BulletsAvailables.Count > 0)
            {
                bulletToReturn = BulletsAvailables[0];
                BulletsAvailables.RemoveAt(0);
                bulletsInUse.Add(bulletToReturn);
            }
            return bulletToReturn;
        }

        private void RecycleBullet(Bullet bullet)
        {
            if (bulletsInUse.Contains(bullet))
            {
                bulletsInUse.Remove(bullet);
                BulletsAvailables.Add(bullet);
            }
        }
    }
}
