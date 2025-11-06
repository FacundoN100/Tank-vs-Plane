using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEngine
{
    public class LifeControllerEnemy
    {
        public delegate void GetDamageDelegate();
        public event GetDamageDelegate OnGetDamage;

        public bool IsAlive => currentLife > 0;


        private int _maxHealth;
        public int currentLife;

        public int CurrentLife
        {
            get => currentLife;
            set
            {
                currentLife = value;

                if (!IsAlive)
                {
                   // GameManager.Instance.ChangeGameState(GameState.GameOverScreen);
                }
            }
        }
        public LifeControllerEnemy (int maxHealth)
        {
            _maxHealth = maxHealth;
            currentLife = _maxHealth;

            //OnGetDamage += GetDamage;
        }

        public void GetDamage(int damage)
        {
            CurrentLife = currentLife - damage;
        }
    }
}
