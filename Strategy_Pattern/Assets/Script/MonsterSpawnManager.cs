using UnityEngine;

public class MonsterSpawnManager : Singleton<MonsterSpawnManager>
{
    public static MonsterSpawnManager instance;
    private float timer = 0f;

    public Monster[] monsters;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer > 3f)
        {
            timer = 0;
            int rand = Random.Range(0, 3);
            Instantiate(monsters[rand]);
        }
    }
}
