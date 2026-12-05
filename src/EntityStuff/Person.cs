using System.Diagnostics;
using System.Drawing;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Collections;

namespace Rog
{
    public abstract class Person
    {
        protected int Hp, Defense, Attack;
        public bool Team;
        protected string Name;
        protected Class PersonClass;
        protected Item[] items;
        protected Texture2D texutre;
        protected RectangleF pos;
        public Person(int Hp, int Defense, int Attack, bool Team, string Name, Class PersonClass, Texture2D texture)
        {
            this.Hp = Hp;
            this.Defense = Defense;
            this.Attack = Attack;
            this.Name = Name;
            this.PersonClass = PersonClass;
            this.texutre = texture;
            pos = new RectangleF(0, 0, 70, 150);
            
        }
        public void OnAttack(Person opponent)
        {
            opponent.Hp -= Attack + items[0].Damage; 
        }
    }
}