using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private int currentHealth;

    //아이템 드롭 관련 함수 추가
    [SerializeField] private GameObject dropItemprefabs;
    [SerializeField] private Vector3 dropOffest = new Vector3(0f, 0.5f, 0f);

    private bool isDead;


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
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        if (dropItemprefabs != null)
        {
            Instantiate(dropItemprefabs, transform.position + dropOffest, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
