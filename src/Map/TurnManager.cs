using System.Collections.Generic;

namespace Rog
{
    public class TurnManager
    {
        public List<Player> players;
        public List<Enemy> enemies;
        bool IsPlayersTurn;

        public TurnManager(params Entity[] entities)
        {
            players = new List<Player>();
            enemies = new List<Enemy>();
            RegisterEntities(entities);
            IsPlayersTurn = true;
        }

        public void RegisterEntities(params Entity[] entities)
        {
            foreach (Entity entity in entities)
            {
                if (entity.Team) players.Add(entity as Player);
                else enemies.Add(entity as Enemy);
            }
        }

        public void TurnManagment(List<Player> players, List<Enemy> enemies, Tile[,] tiles)
        {
            if (IsPlayersTurn)
            {
                foreach (Player player in players)
                {
                    if (!player.TurnWasMade) player.UpdateInMyTurn();
                }
            }
            else if (!IsPlayersTurn)
            {
                foreach (Enemy enemy in enemies)
                {
                    if (!enemy.TurnWasMade) enemy.UpdateInMyTurn();
                }
            }
            else
            {
                foreach (Player player in players) player.AlwaysUpdate(tiles);
                foreach (Enemy enemy in enemies) enemy.AlwaysUpdate(tiles);
            }
        }
    }
}