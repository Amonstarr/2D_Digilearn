using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float speed = 3f;
    public float chaseRange = 5f;

    private Transform player;

    void Start()
    {
        GameObject obj = GameObject.FindGameObjectWithTag("Player");

        if (obj != null)
            player = obj.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < chaseRange)
        {
            Chase();
        }
    }

    void Chase()
    {

        float targetX = player.position.x;

        Vector2 newPosition = new Vector2(
            Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime),
            transform.position.y
        );

        transform.position = newPosition;

        Flip();
    }

    void Flip()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }
}