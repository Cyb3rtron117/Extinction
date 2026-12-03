using UnityEngine;
using UnityEngine.InputSystem;

public class arm : MonoBehaviour
{
    public Animator armAnim;
    public float offset;
    public float parentScaleX;
    public static Vector2 shootDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Transform parentTransform = transform.parent;
        Vector3 parentScale = parentTransform.localScale;
        parentScaleX = parentScale.x;
        
        FaceMouse();
        
    }

    public void UpdateArmAnimation(bool run, bool jump)
    {
        armAnim.SetBool("isRunning", run);
        armAnim.SetBool("isJumping", jump);   
    }

    void FaceMouse()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);

        Vector2 direction;


        if (parentScaleX < 0f)
        {
            direction = new Vector2((mousePos.x - transform.position.x) * -1f, ((mousePos.y - transform.position.y) - offset) * -1f);
            shootDirection = new Vector2(mousePos.x - transform.position.x, (mousePos.y - transform.position.y) - offset);
        }
        else
        {
            direction = new Vector2(mousePos.x - transform.position.x, (mousePos.y - transform.position.y) - offset);
            shootDirection = direction;
        }        
        transform.right = direction;
        
    }
}
