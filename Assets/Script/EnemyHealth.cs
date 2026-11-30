using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private int currentHealth;

    //아이템 드롭 관련 함수 추가
    [SerializeField] private GameObject dropItemprefabs;
    [SerializeField] private Vector3 dropOffest = new Vector3(0f, 0.5f, 0f);

    private bool isDead;

    [SerializeField] private float deathDuration = 1f;


    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {

        if (isDead) return;

        currentHealth -= damage;
        Debug.Log(name + "남은 체럭" + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
        else
        {
            EnemyAI enemyAI = GetComponent<EnemyAI>();
            if (enemyAI != null) enemyAI.ReactToHit();
        }
    }

    private IEnumerator Die()
    {
        isDead = true;

        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null && enemyAI.StopForDeath())
        {
            yield return new WaitForSeconds(deathDuration);
        }

        if (dropItemprefabs != null)
        {
            Instantiate(dropItemprefabs, transform.position + dropOffest, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
