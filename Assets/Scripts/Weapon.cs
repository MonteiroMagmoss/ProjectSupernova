using UnityEngine;
using StarterAssets;
using TMPro;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] int damage = 10;
    [SerializeField] int ammoMagazine = 30;
    [SerializeField] int primaryAmmoMagazine = 30;
    [SerializeField] int secondaryAmmoMagazine = 30;
    [SerializeField] float fireRate = .5f;
    [SerializeField] float primaryFireRate = .5f;
    [SerializeField] float secondaryFireRate = .5f;
    [SerializeField] GameObject primaryWeapon;
    [SerializeField] GameObject secondaryWeapon;
    [SerializeField] GameObject primaryWeaponUI;
    [SerializeField] GameObject secondaryWeaponUI;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] TMP_Text currentAmmoText;
    [SerializeField] GameObject flashHitEffect;
    [SerializeField] ParticleSystem primaryFireFlashEffect;
    [SerializeField] ParticleSystem secondaryFireFlashEffect;

    int currentAmmo;
    float tempoUltimoDisparo = 0;

    StarterAssetsInputs starterAssetsInputs;

    void Awake()
    {
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
    }
    void Start()
    {
        currentAmmo = ammoMagazine;
        fireRate = secondaryFireRate;
    }

    // Update is called once per frame
    void Update()
    {
        currentAmmoText.text = currentAmmo.ToString();
        ammoText.text = ammoMagazine.ToString();

        tempoUltimoDisparo += Time.deltaTime;

        ControleDisparo();
        
        ControleRecarga();

        SwitchWeapon();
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
                ammoMagazine = secondaryAmmoMagazine;
                currentAmmo = secondaryAmmoMagazine;
                fireRate = secondaryFireRate;
            }
            else
            {
                primaryWeapon.SetActive(true);
                secondaryWeapon.SetActive(false);
                primaryWeaponUI.SetActive(true);
                secondaryWeaponUI.SetActive(false);
                ammoMagazine = primaryAmmoMagazine;
                currentAmmo = primaryAmmoMagazine;
                fireRate = primaryFireRate;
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
            tempoUltimoDisparo = 0f;
        }
    }
}
