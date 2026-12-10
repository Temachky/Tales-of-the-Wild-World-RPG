namespace Rog
{
    public class Health
    {
        // отвечает за здоровье
        public int Hp;
        public Health(int Hp)
        {
            this.Hp = Hp;
        }
        public void TakeDamage(int TakenDamage) => Hp -= TakenDamage;
        
        public void HealHp(int Heal) => Hp += Heal;
    }
}