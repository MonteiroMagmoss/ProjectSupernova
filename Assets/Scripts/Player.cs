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

    [Header("Weapon Settings")]
    [SerializeField] int damage = 10;
    [SerializeField] int ammoMagazine = 30;
    [SerializeField] float fireRate = .5f;
    [SerializeField] GameObject primaryWeapon;
    [SerializeField] GameObject secondaryWeapon;
    [SerializeField] GameObject primaryWeaponUI;
    [SerializeField] GameObject secondaryWeaponUI;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] TMP_Text currentAmmoText;
    [SerializeField] GameObject flashHitEffect;
    [SerializeField] ParticleSystem primaryFireFlashEffect;
    [SerializeField] ParticleSystem secondaryFireFlashEffect;

    float startMoveSpeed;
    float staminaMaxValue = 100f;
    float staminaCurrentValue = 100f;
    int currentAmmo;
    float currenHealth;
    float tempoUltimoDisparo = 0;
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
        currentAmmo = ammoMagazine;
    }

    // Update is called once per frame
    void Update()
    {
        currentAmmoText.text = currentAmmo.ToString();
        ammoText.text = ammoMagazine.ToString();

        staminaSlider.value = staminaCurrentValue;

        tempoUltimoDisparo += Time.deltaTime;

        if(currenHealth <= 0)
        {
            Destroy(this.gameObject);
        }
        ControleDisparo();
        
        ControleRecarga();

        ControleCorrida();

        SwitchWeapon();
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
    void SwitchWeapon()
    {
        if(starterAssetsInputs.changeWeapon)
        {
            //Destroy(this.gameObject);
            if(primaryWeapon.activeSelf)
            {
                primaryWeapon.SetActive(false);
                secondaryWeapon.SetActive(true);
                primaryWeaponUI.SetActive(false);
                secondaryWeaponUI.SetActive(true);
            }
            else
            {
                primaryWeapon.SetActive(true);
                secondaryWeapon.SetActive(false);
                primaryWeaponUI.SetActive(true);
                secondaryWeaponUI.SetActive(false);
            }
            starterAssetsInputs.changeWeapon = false;
        }
    }
    void ControleRecarga()
    {
        if(!starterAssetsInputs.reload) return;

        currentAmmo += ammoMagazine;

        if(currentAmmo > ammoMagazine)
        {
            currentAmmo = ammoMagazine;
        }
    }
    void ControleDisparo()
    {
        if(!starterAssetsInputs.shoot) return;

        if(currentAmmo <= 0) return;

        if (tempoUltimoDisparo >= fireRate)
        {
            currentAmmo--;

            primaryFireFlashEffect.Play();
            secondaryFireFlashEffect.Play();

            RaycastHit hit;

            if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
            {
                Instantiate(flashHitEffect, hit.point, Quaternion.identity);

                //Collider colisao = hit.collider.GetComponentInParent<Collider>();

                //Destroy(colisao.gameObject); 
            }

            Debug.Log("Botão pressionado!");
            tempoUltimoDisparo = 0f;
        }
    }
    public void TakeDamage()
    {
        currenHealth -= damage;
        lifeSlider.value = currenHealth;
        Debug.Log(currenHealth);
        damageScreen.SetActive(true);
        StartCoroutine(DisableScreenDamage(damageTime));
    }
}
