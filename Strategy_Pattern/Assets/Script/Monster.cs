using UnityEngine;

public class MonsterData
{
    // 체력, 이동속도, 공격거리
    public int hp;
    public float speed;
    public float atkRange;
}

public abstract class Monster : MonoBehaviour
{
    protected MonsterData data;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * Time.deltaTime * data.speed);

        if(data.atkRange > 5)
        {

        }
    }
}
