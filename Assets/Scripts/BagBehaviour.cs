using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Unity.VisualScripting;
using UnityEngine;

public class BagBehaviour : MonoBehaviour
{
    private BagDispenserBehaviour bagDispenserScript;

    private bool isDragging = false;

    private bool onBagDispenser = false;

    private bool onItemCounter = false;
    private bool onCustomer = false;

    private GameObject itemCounter = null;

    private bool hasVinyl = false;

    private Vector3? lastLocation = null;

    private GameObject vinyl;

    private bool onSpawnArea = false;
    private bool onVinyl = false;

    private bool isBaggedVinylWanted = false;

    private Vector3 originalScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDragging)
        {
            transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }

    public void loadBagDispenserObject(GameObject bagDispenser)
    {
        bagDispenserScript = bagDispenser.GetComponent<BagDispenserBehaviour>();
    }

    private void OnMouseDown()
    {
        isDragging = !isDragging;
        if (!onBagDispenser && !onItemCounter && !onSpawnArea && !onCustomer && !onVinyl)
        {
            if(lastLocation != null)
            {
                transform.position = (Vector3)lastLocation;
            }
            else
            {
                bagDispenserScript.spawnNewBag();
                Destroy(gameObject);
            }
        }
        else if (onItemCounter || onVinyl)
        {
            if(hasVinyl == false)
            {
                bool canBag = itemCounter.GetComponent<ItemCounterBehaviour>().bagVinyl(gameObject);
                if (!canBag)
                {
                    destroyAndNewBag();
                }
                if (canBag)
                {
                    hasVinyl = true;
                    bagDispenserScript.spawnNewBag();
                }
            }
            else
            {
                lastLocation = transform.position;
            }
        }
        else if(onSpawnArea){
            if (hasVinyl)
            {
                vinyl.GetComponent<VinylBehaviour>().setVinylIntoVinylSlot();
                vinyl.GetComponent<VinylBehaviour>().unBagVinyl();
                hasVinyl = false;
                Destroy(gameObject);
            }
            else
            {
                destroyAndNewBag();
            }
        }
        else if (onCustomer)
        {
            if (hasVinyl && isBaggedVinylWanted)
            {
                isBaggedVinylWanted = false;
                Destroy(gameObject);
                AutoloadUnity.shelf.GetComponent<VinylShelfBehaviour>().placeVinylInEmptySlot();
                AutoloadUnity.shelf.GetComponent<VinylShelfBehaviour>().removeVinylFromList(vinyl);
                AutoloadUnity.customer.GetComponent<CustomerBehaviour>().customerMoveToSpawn();
                AutoloadUnity.gameMaster.GetComponent<GameMasterBehaviour>().updateCash(+10);
                AutoloadUnity.cash += 10;
                AutoloadUnity.customer.GetComponent<CustomerBehaviour>().disableSpeechBubble();
            }
            else if(hasVinyl && !isBaggedVinylWanted)
            {
                Destroy(gameObject);
                AutoloadUnity.shelf.GetComponent<VinylShelfBehaviour>().placeVinylInEmptySlot();
                AutoloadUnity.shelf.GetComponent<VinylShelfBehaviour>().removeVinylFromList(vinyl);
                AutoloadUnity.customer.GetComponent<CustomerBehaviour>().customerMoveToSpawn();
                transform.position = (Vector3)lastLocation;
                AutoloadUnity.gameMaster.GetComponent<GameMasterBehaviour>().updateCash(-10);
                if(AutoloadUnity.gameMaster.GetComponent<GameMasterBehaviour>().getEarnedCash() < 0) AutoloadUnity.gameMaster.GetComponent<GameMasterBehaviour>().setCash(0);
                AutoloadUnity.cash -= 10;
                if(AutoloadUnity.cash < 0) AutoloadUnity.cash = 0;
                AutoloadUnity.customer.GetComponent<CustomerBehaviour>().disableSpeechBubble();
            }
            else
            {
                transform.position = (Vector3)lastLocation;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("bagDispenser"))
        {
            onBagDispenser = true;
        }

        if (other.CompareTag("itemCounter"))
        {
            itemCounter = other.gameObject;
            onItemCounter = true;
        }

        if (other.CompareTag("spawnArea"))
        {
            onSpawnArea = true;
        }

        if (other.CompareTag("customer"))
        {
            onCustomer = true;
            CustomerBehaviour customerScript = other.GetComponent<CustomerBehaviour>();
            isBaggedVinylWanted = customerScript.isBaggedVinylWantedVinyl(vinyl);
        }

        if (other.CompareTag("vinyl"))
        {
            onVinyl = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("bagDispenser"))
        {
            onBagDispenser = false;
        }

        if (other.CompareTag("itemCounter"))
        {
            onItemCounter = false;
        }

        if (other.CompareTag("spawnArea"))
        {
            onSpawnArea = false;
        }

        if (other.CompareTag("customer"))
        {
            onCustomer = false;
            isBaggedVinylWanted = false;
        }

        if (other.CompareTag("vinyl"))
        {
            onVinyl = false;
        }
    }

    public void setVinyl(GameObject vinylparam)
    {
        vinyl = vinylparam;
    }

    private void destroyAndNewBag()
    {
        Destroy(gameObject);
        bagDispenserScript.spawnNewBag();
    }

    private void OnMouseEnter()
    {
        transform.localScale = transform.localScale * 1.2f;
    }

    private void OnMouseExit()
    {
        transform.localScale = originalScale;
    }
}
