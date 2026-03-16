using UnityEngine;

public class CharacterController : MonoBehaviour
{

    private Rigidbody2D rBody;
    private float movementSpeed = 5;
    void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
    }

}
