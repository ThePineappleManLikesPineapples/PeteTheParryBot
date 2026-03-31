using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomGenerator : MonoBehaviour
{
    public List<GameObject> generateObject;
    public float cooldown;
    public int minY;
    public int minX;
    public int maxY;
    public int maxX;
    public float deliveryLength;
    public float currentDeliveryTime = 0;
    public bool xCanBeNegative;
    public bool yCanBeNegative;
    public GameObject center;
    public GameObject ParryHolder;
    public Image ProgressBar;
    public GameObject Infinity;

    public static RandomGenerator Instance;

    public void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        if (Package.Instance.mode == 3)
        {
            Infinity.SetActive(true);
        }
        StartCoroutine(Generate());
    }

    public IEnumerator Generate()
    {
        if (currentDeliveryTime >= deliveryLength && Package.Instance.mode != 3)
        {
            if (ParryHolder.transform.childCount == 0)
            {
                Package.Instance.WinGame();
                Destroy(ParryHolder);
                Destroy(Instance);
            }
            else
            {
                yield return new WaitForSeconds(cooldown);
                StartCoroutine(Generate());
                yield break;
            }
        }
        bool xIsNegative = false;
        bool yIsNegative = false;
        float posX = Random.Range(0, maxX);
        float posY = Random.Range(0, maxY);
        if (Random.Range(0, 2) == 0 && xCanBeNegative)
        {
            posX = -posX;
            xIsNegative = true;
        }
        if (Random.Range(0, 2) == 0 && yCanBeNegative)
        {
            posY = -posY;
            yIsNegative = true;
        }
        if (!xIsNegative)
        {
            if (!yIsNegative)
            {
                if (posX < minX && posY < minY)
                {
                    StartCoroutine(Generate());
                    yield break;
                }
            }
            else
            {
                if (posX < minX && posY > -minY)
                {
                    StartCoroutine(Generate());
                    yield break;
                }
            }
        }
        else
        {
            if (!yIsNegative)
            {
                if (posX > -minX && posY < minY)
                {
                    StartCoroutine(Generate());
                    yield break;
                }
            }
            else
            {
                if (posX > -minX && posY > -minY)
                {
                    StartCoroutine(Generate());
                    yield break;
                }
            }
        }
        if ((currentDeliveryTime == 30))
        {
            cooldown = 0.8f;
        }
        else if ((currentDeliveryTime == 60))
        {
            cooldown = 0.7f;
        }
        else if ((currentDeliveryTime == 80))
        {
            cooldown = 0.6f;
        }
        else if ((currentDeliveryTime == 200))
        {
            cooldown = 0.5f;
        }

        if ((currentDeliveryTime > 10))
        {
            int randomValue = Random.Range(0, generateObject.Count);
            if (generateObject[randomValue] != null)
            {
                Instantiate(generateObject[randomValue], new Vector2(posX, posY), Quaternion.Euler(Vector3.zero), ParryHolder.transform);
            }
        }
        else
        {
            Instantiate(generateObject[0], new Vector2(posX, posY), Quaternion.Euler(Vector3.zero), ParryHolder.transform);
        }
        yield return new WaitForSeconds(cooldown);
        currentDeliveryTime += 1;
        ProgressBar.fillAmount = currentDeliveryTime/deliveryLength;
        StartCoroutine(Generate());
    }

}
