using UnityEngine;

public class Slim : Monster
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        data = new MonsterData();

        data.speed = 0.1f;
        data.hp = 10;
    }
}
