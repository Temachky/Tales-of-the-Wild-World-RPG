namespace Rog
{
    public class Armor : Item
    {
        int Defense;
        Sprite texture;
        public Armor(int Defense, Sprite texture)
        {
            this.Defense = Defense;
            this.texture = texture;
        }
    }
}