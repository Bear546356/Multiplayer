using System;
using PurrNet.Cheetah;
using UnityEngine;
using UnityEngine.UI;

public class Fighter : SimulatedIdentity
{
    [SerializeField] private Slider healthBar, cooldownBar;

    public int health = 100;
    public float cooldownLeft;
    public float hitDistance = 1;

    public Vector3 spawnPoint;

    [On<Events.EarlySpawned>]
    private void Begin()
    {
        spawnPoint = transform.position;
    }

    [Simulate]
    private void Attack()
    {
        cooldownLeft = Mathf.Max(0, cooldownLeft - Match.deltaTime);

        if (!Input.GetKeyDown(KeyCode.Space) || cooldownLeft > 0) return;
        cooldownLeft = 1;

        var chest = transform.position + Vector3.up * 0.65f;
        if (!Physics.Raycast(chest, transform.forward, out var hit, (hitDistance * 100))) return;

        if (hit.transform.TryGetComponent(out Fighter other))
            other.TakeHit();
    }   

    private void Update()
    {
        healthBar.value = health / 100f;
        cooldownBar.value = 1 - cooldownLeft;
    }

    private void TakeHit()
    {
        health -= 25;

        if (health > 0) return;
        health = 100;
        transform.position = spawnPoint;
        entity.Snap();
    }
}
