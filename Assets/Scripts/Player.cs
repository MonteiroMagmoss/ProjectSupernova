using System;
using System.Collections;
using StarterAssets;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] int starterHealth = 100;
    [SerializeField] float damageTime = .5f;
    [SerializeField] float runSpeed = 6f;
    [SerializeField] Slider lifeSlider;
    [SerializeField] Slider staminaSlider;
    [SerializeField] GameObject damageScreen;

    float startMoveSpeed;
    float staminaMaxValue = 100f;
    float staminaCurrentValue = 100f;
    float currenHealth;

    const string ENEMY_TAG = "Enemy";

    StarterAssetsInputs starterAssetsInputs;
    FirstPersonController firstPersonController;

    void Awake()
    {
        lifeSlider.value = starterHealth;
        staminaSlider.value = staminaCurrentValue;
        currenHealth = starterHealth;
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
        firstPersonController = GetComponent<FirstPersonController>();
    }

    void Start()
    {
        startMoveSpeed = firstPersonController.MoveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        staminaSlider.value = staminaCurrentValue;

        if(currenHealth <= 0)
        {
            Destroy(this.gameObject);
        }
        
        ControleCorrida();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(ENEMY_TAG))
        {
            TakeDamage();
        }
    }
    IEnumerator DisableScreenDamage(float time)
    {
        yield return new WaitForSeconds(time);
        damageScreen.SetActive(false);
    }
    void ControleCorrida()
    {
        if(staminaCurrentValue <= staminaMaxValue && !starterAssetsInputs.sprint)
        {
            staminaCurrentValue += .25f;
        }
        
        if(staminaCurrentValue > 0)
        {   
            if(starterAssetsInputs.sprint)
            {
                firstPersonController.ChangeSprintSpeed(runSpeed);
                staminaCurrentValue -= .25f;
            } 
        } 
        else
        {
            firstPersonController.ChangeSprintSpeed(startMoveSpeed);
        }
    }
    
    public void TakeDamage()
    {
        currenHealth -= 10;
        lifeSlider.value = currenHealth;
        Debug.Log(currenHealth);
        damageScreen.SetActive(true);
        StartCoroutine(DisableScreenDamage(damageTime));
    }
}
