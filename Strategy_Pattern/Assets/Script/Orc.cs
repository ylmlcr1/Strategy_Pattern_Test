using UnityEngine;

public class Orc : Monster
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        data = new MonsterData();
        data.speed = 1f;
    }
}
