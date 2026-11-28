using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.VFX;

public class GunScript : WeaponScript
{
    ///
    /// This Script acts as the base for all gun based weapons.
    /// all additional modification should be done through additional scripts through script composition
    ///
//TODO: connect hitmarker and blood particle to projectile instead of raycast
    private GameObject enemy;
    
    public GunData data;
    public Projectile projectileScript;
    public GameObject shootPoint;
    public GameObject hitMarkerUI;
    public AimPos aim;
    public ParticleSystem bloodParticles;
    
    private float range = 100f;
    
    public override void PrimaryAction()
    {
        Debug.Log("Primary Action");
        if (itemInstance.ammoCount > 0)
        {
            projectileScript.SpawnProjectile(shootPoint.transform, data.bulletSpeed);
            itemInstance.ammoCount--;
            //TODO: Raycast, if its an enemy activate hit marker and blood splatter
            Debug.Log("Ammo Count: " + itemInstance.ammoCount);
            OnEnemyHit();
        }
        else
        {
            ReloadGun();
        }
    }

    public override void SecondaryAction()
    {
        Debug.Log("Gun Secondary Action"); // TODO add scope-in Function
    }
   
    public void ReloadGun()
    {
        itemInstance.ammoCount = data.magCapacity; // TEMP in future check total ammo levels, remove ammo from inventory, etc...
    }

    void Start()
    {
        //aim = GetComponent<AimPos>();
        hitMarkerUI = GameObject.Find("HitMarkerUI");
        hitMarkerUI.SetActive(false);
    }
    private void OnEnemyHit()
    {
        //Vector3 rayOrigin = cam.ViewportToWorldPoint (new Vector3(0.5f, 0.5f, 0.0f));
        RaycastHit hit;
        if (Physics.Raycast(aim.aimPoint, transform.forward, out hit, range))
        {
            Debug.Log(hit);
            if (hit.collider.gameObject.tag == "Enemy")
            {
                Debug.Log("Hit Enemy");
                enemy = hit.collider.gameObject;
                
                bloodParticles = Instantiate(bloodParticles, enemy.transform.position, Quaternion.identity);
                bloodParticles.Play();
                float totalDuration = bloodParticles.main.duration + bloodParticles.main.startLifetime.constantMax;
                Destroy(bloodParticles.gameObject, totalDuration);
                
                StartCoroutine(ActivateHitMarker());
            }
        }
    }


    IEnumerator ActivateHitMarker()
    {
        hitMarkerUI.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        hitMarkerUI.SetActive(false);
        
    }
}
