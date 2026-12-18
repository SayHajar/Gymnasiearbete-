using UnityEngine;
using UnityEngine.UIElements;

public class Exit : MonoBehaviour
{
    public GameObject finishMenu;
    public bool exited = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            exited = true;
            finishMenu.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
