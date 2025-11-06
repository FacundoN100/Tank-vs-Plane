using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public interface IDamageable
    {
        void GetDamage(int damage);
        void Destroy();
    }
}
