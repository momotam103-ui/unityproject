using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private InputAction _inputMove;
    public GameObject resetUI;
    private bool isGameover = false;
    // Start is called before the first frame update

    private void Start()
    {
        _inputMove = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        float speed = 5.0f; //1秒間に3D空間を1移動する
        var inputValue = _inputMove.ReadValue<Vector2>();
        var direction = new Vector3(0, 0, inputValue.x).normalized * speed * Time.deltaTime;
        this.transform.Translate(direction, Space.World);

        var ball = GameObject.Find("Ball");
        if ((ball.transform.position.y < 6) && !isGameover)
        {
            isGameover = true;
            Instantiate(resetUI);
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        string layerName = LayerMask.LayerToName(collision.gameObject.layer);
        if (layerName == "Ball")
        {
            Vector3 ballv = Vector3.Normalize(collision.gameObject.transform.position - this.gameObject.transform.position);
            collision.rigidbody.linearVelocity = ballv * 20;
        }
    }
}