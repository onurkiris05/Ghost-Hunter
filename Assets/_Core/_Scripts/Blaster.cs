using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blaster : MonoBehaviour
{
    [SerializeField]
    private OVRInput.RawButton shootingButton;

    [SerializeField]
    private LineRenderer blasterLinePrefab;

    [SerializeField]
    private GameObject blasterImpactEffectPrefab;

    [SerializeField]
    private Transform blasterMuzzle;

    [SerializeField]
    private float blasterLineLifetime;

    [SerializeField]
    private float blasterLineLength;

    [SerializeField]
    private LayerMask layerMask;

    [SerializeField]
    AudioClip shootClip;

    private AudioSource _audioSource;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (OVRInput.GetDown(shootingButton))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        _audioSource.PlayOneShot(shootClip);

        Ray ray = new Ray(blasterMuzzle.position, blasterMuzzle.forward);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, blasterLineLength, layerMask);

        Vector3 endPoint = Vector3.zero;

        if (hasHit)
        {
            endPoint = hit.point;
            Ghost ghost = hit.transform.GetComponentInParent<Ghost>();

            if (ghost != null)
            {
                hit.collider.enabled = false;
                ghost.Kill();
            }
            else
            {
                Quaternion impactRotation = Quaternion.LookRotation(-hit.normal);
                GameObject impact = Instantiate(
                    blasterImpactEffectPrefab,
                    hit.point,
                    impactRotation
                );
                Destroy(impact, 1.5f);
            }
        }
        else
        {
            endPoint = blasterMuzzle.position + blasterMuzzle.forward * blasterLineLength;
        }

        LineRenderer line = Instantiate(blasterLinePrefab);

        line.positionCount = 2;
        line.SetPosition(0, blasterMuzzle.position);
        line.SetPosition(1, endPoint);

        Destroy(line.gameObject, blasterLineLifetime);
    }
}
