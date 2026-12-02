using Microsoft.Xna.Framework.Graphics;

namespace Rog
{
    public class Player : Person
    {
        public Player(int Hp, int Defense, int Attack, bool Team, string Name, Class PersonClass, Texture2D texture) : base(Hp, Defense, Attack, Team, Name, PersonClass, texture)
        {
            this.Team = true;
        }
    }
}