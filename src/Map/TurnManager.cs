using System.Collections.Generic;

namespace Rog
{
    public class TurnManager
    {
        public List<Player> players;
        public List<Enemy> enemies;
        bool CurrentTurn;

        public TurnManager(params Entity[] entities)
        {
            RegisterEntities(entities);
            CurrentTurn = true;
        }

        public void RegisterEntities(params Entity[] entities)
        {
            foreach(Entity entity in entities)
            {
                if(entity.Team) players.Add(entity as Player);
                else enemies.Add(entity as Enemy);
            }
        }
    }
}