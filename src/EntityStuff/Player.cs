using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Input;
using MonoGame.Extended.Input.InputListeners;
using Newtonsoft.Json.Converters;

namespace Rog
{
    public class Player : Person
    {
        private bool HasMove;
        public bool MyTurn;
        public int TurnPoints;
        public Player(int Hp, int Defense, int Attack, bool Team, string Name, Class PersonClass, Texture2D texture) : base(Hp, Defense, Attack, Team, Name, PersonClass, texture)
        {
            HasMove = false;
            TurnPoints = 10;
            this.Team = true;
            MyTurn = false;
            mouseListener = new MouseListener();
            mouseListener.MouseClicked += Move;
        }
        public void InMyTurn()
        {
            
        }
    }
}