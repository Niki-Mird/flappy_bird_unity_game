using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    private LogicScript logic;
    private bool scored = false;

    void Start()
    {
        GameObject logicObj = GameObject.FindGameObjectWithTag("Logic");
        if (logicObj != null)
            logic = logicObj.GetComponent<LogicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (scored) return;
        if (collision.gameObject.layer == 3)
        {
            scored = true;
            if (logic != null) logic.addScore(1);
        }
    }
}
