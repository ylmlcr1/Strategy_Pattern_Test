using UnityEngine;

public class Goblin : Monster
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        data = new MonsterData();
        data.speed = 2f;
        data.hp = 50;
    }
}
