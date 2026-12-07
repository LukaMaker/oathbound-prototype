using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SingleSpawn
    {
        [SerializeField] private GameObject enemy;
        [SerializeField] private int minx, maxx, minz, maxz;
        public SingleSpawn(GameObject enemy, int minx, int maxx, int minz, int maxz)
        {
            this.enemy = enemy;
            this.minx = minx;
            this.maxx = maxx;
            this.minz = minz;
            this.maxz = maxz;
        }
        public int GetX()
        {
            return Random.Range(minx, maxx);
        }
        public int GetZ()
        {
            return Random.Range(minz, maxz);
        }
        public GameObject GetEnemy()
        {
            return Instantiate(enemy);
        }
    }
    [System.Serializable]
    public class RoomLayout
    {
        public List<SingleSpawn> roomSpawns;
        public int difficulty;
        public bool isBoss;
        public int minGold, maxGold;
        public GameObject[] items;
        public float[] chances;
    }
    public List<RoomLayout> roomLayouts;
    
    public void SpawnEnemies(GameController controller, int difficulty, bool isBoss)
    {
        //get a list of rooms at that difficulty, then picka  random one and spawn all of the enemies
        List<RoomLayout> useableRooms = new List<RoomLayout>();
        foreach (RoomLayout roomLayout in roomLayouts)
        {
            if (roomLayout.difficulty == difficulty && roomLayout.isBoss == isBoss)
            {
                useableRooms.Add(roomLayout);
            }
        }
        RoomLayout room = useableRooms[Random.Range(0, useableRooms.Count)];
        //set room rewards
        controller.winGold = Random.Range(room.minGold, room.maxGold);
        List<GameObject> winItems = new List<GameObject>();
        for (int i = 0; i < room.items.Length; i++)
        {
            if (Random.Range(0f, 1f) < room.chances[i])
            {
                //add item if gets roll
                winItems.Add(room.items[i]);
            }
        }
        controller.winItems = winItems;

        foreach (SingleSpawn spawn in room.roomSpawns)
        {
            bool spawned = controller.AddEnemy(spawn.GetX(), spawn.GetZ(), spawn.GetEnemy());
            while (!spawned) //keep attempting to spawn incase ranges overlap
            {
                spawned = controller.AddEnemy(spawn.GetX(), spawn.GetZ(), spawn.GetEnemy());
            }
        }
    }
}
