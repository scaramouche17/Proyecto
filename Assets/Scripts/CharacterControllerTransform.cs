using UnityEngine;

#nullable disable
public class CharacterControllerTransform : MonoBehaviour
{
    public float speed = 5f;
    private bool facingRight = true;

    private void Start()
    {
    }

    private void Update()
    {
        float axis1 = Input.GetAxis("Horizontal");
        float axis2 = Input.GetAxis("Vertical");
        Vector2 vector2 = (Vector2)this.transform.position;
        vector2.x += this.speed * axis1 * Time.deltaTime;
        vector2.y += this.speed * axis2 * Time.deltaTime;
        ((Component)this).transform.position = vector2;
        if ((double)axis1 > 0.0 && !this.facingRight)
        {
            this.Flip();
        }
        else
        {
            if ((double)axis1 >= 0.0 || !this.facingRight)
                return;
            this.Flip();
        }
    }

    private void Flip()
    {
        this.facingRight = !this.facingRight;
        Vector3 localScale = ((Component)this).transform.localScale;
        localScale.x *= -1f;
        ((Component)this).transform.localScale = localScale;
    }
}