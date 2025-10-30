using System;
using System.Collections;
using System.Collections.Generic;
using Game.Utilities;
using UnityEngine;

public class Blaster : MonoBehaviour
{
    [SerializeField]
    private OVRInput.RawButton shootingButton;

    [Header("Blaster Settings")]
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
                RenderImpactEffect(hit);
            }
        }
        else
        {
            endPoint = blasterMuzzle.position + blasterMuzzle.forward * blasterLineLength;
        }

        RenderTargetLine(endPoint);
        _audioSource.PlayOneShot(shootClip);
    }

    private void RenderImpactEffect(RaycastHit hit)
    {
        Quaternion impactRotation = Quaternion.LookRotation(-hit.normal);
        var impactEffect = ObjectPooler.Instance.Spawn("impactEffect", hit.point, impactRotation);
        ObjectPooler.Instance.ReleasePooledObject("impactEffect", impactEffect, 1.5f);
    }

    private void RenderTargetLine(Vector3 endPoint)
    {
        var line = ObjectPooler.Instance.Spawn("targetLine", Vector3.zero);
        if (line.TryGetComponent<LineRenderer>(out var lineRenderer))
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, blasterMuzzle.position);
            lineRenderer.SetPosition(1, endPoint);
            ObjectPooler.Instance.ReleasePooledObject("targetLine", line, blasterLineLifetime);
        }
    }
}
