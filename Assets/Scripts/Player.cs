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
    [SerializeField] Slider lifeSlider;
    [SerializeField] GameObject damageScreen;

    [Header("Weapon Settings")]
    [SerializeField] int damage = 10;
    [SerializeField] int ammoMagazine = 30;
    [SerializeField] float fireRate = .5f;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] GameObject flashHitEffect;
    [SerializeField] ParticleSystem fireEffect;

    [SerializeField] int currentAmmo;
    float currenHealth;
    float tempoUltimoDisparo = 0;
    const string ENEMY_TAG = "Enemy";

    StarterAssetsInputs starterAssetsInputs;

    void Awake()
    {
        lifeSlider.value = starterHealth;
        currenHealth = starterHealth;
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
    }

    void Start()
    {
        currentAmmo = ammoMagazine;
    }

    // Update is called once per frame
    void Update()
    {
        ammoText.text = currentAmmo.ToString();

        tempoUltimoDisparo += Time.deltaTime;

        if(currenHealth <= 0)
        {
            Destroy(this.gameObject);
        }
        ControleDisparo();
        
        ControleRecarga();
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

            fireEffect.Play();

            RaycastHit hit;

            if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
            {
                Instantiate(flashHitEffect, hit.point, Quaternion.identity);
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
