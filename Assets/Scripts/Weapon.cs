using UnityEngine;
using TMPro;

public class Weapon : MonoBehaviour
{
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
