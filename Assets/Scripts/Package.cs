using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class Package : MonoBehaviour
{
    public static Package Instance;
    public int health = 3;
    public SpriteRenderer sprite;
    public List<Sprite> Sprites;
    public Sprite fragileSprite;
    public Sprite fragileEndsprite;
    public float mode;


    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        if (ModeManager.Instance == null || ModeManager.Instance.currentmode != 2)
        {
            health = 3;
            if (ModeManager.Instance != null)
            {
                mode = ModeManager.Instance.currentmode;
            }
        }
        else
        {
            health = 1;
            sprite.sprite = fragileSprite;
            mode = ModeManager.Instance.currentmode;
        }
    }

    public void DamagePackage()
    {
        health -= 1;
        Movement.Instance.HitStop();
        if (Sprites.Count >= health)
        {
            sprite.sprite = Sprites[health];
        }
        if (mode == 2)
        {
            sprite.sprite = fragileEndsprite;
        }
        if (health <= 0)
        {
            EndGame();
        }
    }
    public void EndGame()
    {
        Destroy(RandomGenerator.Instance.ParryHolder);
        Destroy(RandomGenerator.Instance);
        Movement.Instance.GameOverObject.SetActive(true);
        Movement.Instance.enabled = false;
        if (mode == 3)
        {
            PlayerPrefs.SetFloat("endlessscore", Movement.Instance.score);
        }
    }

    public void WinGame()
    {
        Movement.Instance.GameWinObject.SetActive(true);
        if (mode == 1)
        {
            PlayerPrefs.SetFloat("normalscore", Movement.Instance.score);
        }
        if (mode == 2)
        {
            PlayerPrefs.SetFloat("fragilescore", Movement.Instance.score);
        }
    }
}
