// PlayerFirearm.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// Hitscan firearms: a shot is an instant ray, not a flying bullet.
// Hold aim, press attack to shoot, press reload to refill the magazine.

using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerLook))]
[RequireComponent(typeof(PlayerMelee))]
[RequireComponent(typeof(PlayerNoise))]
[RequireComponent(typeof(PlayerInventory))]
[RequireComponent(typeof(PlayerEquipment))]
[RequireComponent(typeof(CharacterController))]
public class PlayerFirearm : MonoBehaviour
{
    // Damage, ammo and timing now live in each gun's FirearmData asset.
    [SerializeField] private Camera viewCamera;            // the Main Camera
    [SerializeField] private LayerMask hitLayers = ~0;     // the player layer is removed in code

    public event Action Fired;                             // for animation and sound later
    public event Action ReloadStarted;
    public event Action TargetHit;                         // used by the HUD hit marker

    // The gun in hand, or null.
    private FirearmData Gun => equipment.Firearm;
    public bool HasGun => Gun != null;

    // Loaded rounds are stored in the slot, so every gun remembers its own.
    public int RoundsInMagazine => HasGun ? equipment.EquippedSlot.LoadedRounds : 0;
    public int ReserveRounds => HasGun ? inventory.Count(Gun.Ammo) : 0;
    public bool IsReloading { get; private set; }

    // "enabled" is false after death, which also ends aiming.
    public bool IsAiming => enabled && HasGun && input.IsAimHeld && !melee.IsAttacking;
    public bool IsBusy => IsAiming || IsReloading;

    private PlayerInputReader input;
    private PlayerLook look;
    private PlayerMelee melee;
    private PlayerNoise noise;
    private PlayerInventory inventory;
    private PlayerEquipment equipment;
    private CharacterController controller;

    private Light flash;
    private float flashTimer;
    private float cooldown;
    private float reloadTimer;

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        look = GetComponent<PlayerLook>();
        melee = GetComponent<PlayerMelee>();
        noise = GetComponent<PlayerNoise>();
        inventory = GetComponent<PlayerInventory>();
        controller = GetComponent<CharacterController>();
        equipment = GetComponent<PlayerEquipment>();

        CreateFlash();
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;
        UpdateFlash();

        if (!HasGun) return;

        if (IsReloading)
        {
            UpdateReload();
            return;                          // no shooting while reloading
        }

        if (input.ReloadPressed)
        {
            StartReload();
        }
        else if (IsAiming && input.AttackPressed && cooldown <= 0f)
        {
            // With an empty magazine, the trigger starts a reload instead.
            if (RoundsInMagazine > 0) Shoot();
            else StartReload();
        }
    }

    // Switch things off cleanly when the player dies.
    private void OnDisable()
    {
        IsReloading = false;
        if (flash != null) flash.enabled = false;
    }

    // Called when the player switches weapons.
    public void CancelReload() => IsReloading = false;

    private void Shoot()
    {
        equipment.EquippedSlot.LoadedRounds--;
        cooldown = Gun.TimeBetweenShots;

        // Trace first, then kick the camera, so this shot goes where we aimed.
        TraceShot();

        look.AddRecoil(Gun.RecoilDegrees);
        noise.MakeNoise(Gun.NoiseRadius, Gun.NoiseDuration);

        flash.enabled = true;
        flashTimer = 0.05f;

        Fired?.Invoke();
    }

    private void TraceShot()
    {
        // Everything except the player's own layer.
        int mask = hitLayers & ~(1 << gameObject.layer);

        // Roughly shoulder height, lower while crouching.
        Vector3 chest = transform.position + Vector3.up * (controller.height * 0.8f);

        // 1) What is under the crosshair? The ray starts level with the player,
        //    so things between the camera and the player are ignored.
        Transform view = viewCamera.transform;
        float skip = Mathf.Max(0f, Vector3.Dot(chest - view.position, view.forward));
        Vector3 start = view.position + view.forward * skip;

        Vector3 aimPoint = start + view.forward * Gun.Range;

        if (Physics.Raycast(start, view.forward, out RaycastHit seen, Gun.Range, mask,
                QueryTriggerInteraction.Ignore))
        {
            aimPoint = seen.point;
        }

        // 2) Fire from the character, so nobody can shoot through a wall
        //    that only the camera can see past.
        Vector3 direction = (aimPoint - chest).normalized;
        float distance = Vector3.Distance(chest, aimPoint) + 0.1f;

        if (!Physics.Raycast(chest, direction, out RaycastHit hit, distance, mask,
                QueryTriggerInteraction.Ignore))
        {
            return;                          // missed
        }

        Health target = hit.collider.GetComponentInParent<Health>();

        if (target != null && !target.IsDead)
        {
            target.TakeDamage(Gun.Damage, hit.point, direction * Gun.HitPush);
            TargetHit?.Invoke();
        }
    }

    private void StartReload()
    {
        // Nothing to do with a full magazine or no spare ammo.
        if (RoundsInMagazine >= Gun.MagazineSize || ReserveRounds <= 0 || melee.IsAttacking) return;

        IsReloading = true;
        reloadTimer = 0f;
        ReloadStarted?.Invoke();
    }

    private void UpdateReload()
    {
        reloadTimer += Time.deltaTime;
        if (reloadTimer < Gun.ReloadTime) return;

        // Ammo leaves the inventory only when the reload finishes.
        equipment.EquippedSlot.LoadedRounds +=
            inventory.Remove(Gun.Ammo, Gun.MagazineSize - RoundsInMagazine);
        IsReloading = false;
    }

    // A small light made in code, so no effect assets are needed yet.
    private void CreateFlash()
    {
        var flashObject = new GameObject("Muzzle Flash");
        flashObject.transform.SetParent(transform, false);
        flashObject.transform.localPosition = new Vector3(0.2f, 1.4f, 0.6f);

        flash = flashObject.AddComponent<Light>();
        flash.type = LightType.Point;
        flash.color = new Color(1f, 0.75f, 0.4f);
        flash.intensity = 4f;
        flash.range = 6f;
        flash.enabled = false;
    }

    private void UpdateFlash()
    {
        if (!flash.enabled) return;

        flashTimer -= Time.deltaTime;
        if (flashTimer <= 0f) flash.enabled = false;
    }
}
