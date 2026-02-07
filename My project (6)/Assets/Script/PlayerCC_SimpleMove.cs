using UnityEngine;

public class PlayerCC_SimpleMove : MonoBehaviour
{
    public float speed = 5f;
    CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.forward * v + transform.right * h;
        cc.SimpleMove(move * speed);
    }
}
