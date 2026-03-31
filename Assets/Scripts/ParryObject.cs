using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;

public class ParryObject : MonoBehaviour
{
    public Color DefaultColor;
    public Color HighlightColor;
    private SpriteRenderer sprite;
    public int Health = 1;
    public List<Sprite> Sprites;
    public SimpleMove simpleMove;
    public Animator animator;

    public void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    public void SetHightlight(bool IsHighlighting)
    {
        if (IsHighlighting)
        {
            sprite.color = HighlightColor;
            if (Movement.Instance.ParryList.Contains(this) != true)
            {
                Movement.Instance.ParryList.Add(this);
            }
        }
        else
        {
            sprite.color = DefaultColor;
            if (Movement.Instance.ParryList.Contains(this) == true)
            {
                Movement.Instance.ParryList.Remove(this);
            }
        }
    }
    public void Parried()
    {
        Health -= 1;
        if (Sprites.Count >= Health && Sprites[Health]!= null)
        {
            sprite.sprite = Sprites[Health];
        }
        if (Health <= 0)
        {
            StartCoroutine(Remove());
        }
    }

    public IEnumerator Remove()
    {
        Destroy(simpleMove);
        sprite.sortingLayerID = -5;
        animator.SetTrigger("Break");
        gameObject.GetComponent<Collider2D>().enabled = false; 
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
