using System.Collections.Generic;

namespace Rog
{
    public class TurnManager
    {
        List<Person> players;
        List<Person> enemies;
        public void RegistryPersons(params Person[] entityes) 
        {
            foreach(Person entity in entityes)
            {
                if(entity.Team)
                    players.Add(entity);
                else
                    enemies.Add(entity);
            }
        }
    }
}