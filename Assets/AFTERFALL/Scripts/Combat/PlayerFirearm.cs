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

    [Tooltip("Seconds before an empty gun can click again.")]
    [SerializeField] private float emptyClickDelay = 0.8f;

    public event Action Fired;                             // for animation and sound
    public event Action DryFired;                          // trigger pulled on an empty gun
    public event Action ReloadStarted;
    public event Action<bool> TargetHit;                   // true = it killed
    public event Action HeadHit;                           // a stronger marker
    public event Action<Vector3, bool> Impacted;           // where a bullet landed, true = flesh

    // The gun in hand, or null.
    private FirearmData Gun => equipment.Firearm;
    public bool HasGun => Gun != null;

    // Loaded rounds are stored in the slot, so every gun remembers its own.
    public int RoundsInMagazine => HasGun ? equipment.EquippedSlot.LoadedRounds : 0;
    public int ReserveRounds => HasGun ? inventory.Count(Gun.Ammo) : 0;
    public bool IsReloading { get; private set; }

    // How far the reload is: 0 = just started, 1 = finished.
    // The sounds use it to stay in step with the reload.
    public float ReloadProgress =>
        HasGun && Gun.ReloadTime > 0f ? reloadTimer / Gun.ReloadTime : 1f;

    // "enabled" is false after death, which also ends aiming.
    public bool IsAiming => enabled && HasGun && input.IsAimHeld && !melee.IsAttacking && !IsUsingItem;

    // Eating, drinking or bandaging.
    private bool IsUsingItem => itemUse != null && itemUse.IsUsing;
    private PlayerItemUse itemUse;
    public bool IsBusy => IsAiming || IsReloading;

    // Size of the cone a shot can land in, in degrees. The crosshair draws it.
    public float Spread { get; private set; }

    private PlayerStamina stamina;
    private PlayerCrouch crouch;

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
        stamina = GetComponent<PlayerStamina>();
        crouch = GetComponent<PlayerCrouch>();

        // Plays the gun sounds. Added here, so there is nothing to set up.
        if (!TryGetComponent(out PlayerFirearmAudio _))
        {
            gameObject.AddComponent<PlayerFirearmAudio>();
        }

        CreateFlash();
    }

    // Start, because PlayerInventory adds PlayerItemUse in its Awake.
    private void Start() => itemUse = GetComponent<PlayerItemUse>();

    private void Update()
    {
        cooldown -= Time.deltaTime;
        UpdateFlash();

        if (!HasGun) return;

        UpdateAccuracy();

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
            if (RoundsInMagazine > 0)
            {
                Shoot();
            }
            else
            {
                // An empty gun clicks, then reloads if there is spare ammo.
                DryFired?.Invoke();

                // Uses the same timer as shooting, so presses during
                // the delay are ignored and the click cannot be spammed.
                cooldown = emptyClickDelay;
                StartReload();
            }
        }
    }

    // Aim steadies while you stand still and falls apart when you move.
    private void UpdateAccuracy()
    {
        // Every new aim starts wide.
        if (!IsAiming)
        {
            Spread = Gun.MaxSpread;
            return;
        }

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        float moving = Mathf.Clamp01(velocity.magnitude / 1.3f);      // 0 still, 1 walking

        // The best spread possible in the current situation.
        float best = Gun.MinSpread + Gun.MoveSpread * moving;
        if (crouch.IsCrouching) best *= 0.7f;
        if (stamina.IsExhausted) best += 1.5f;

        // It opens quickly and steadies slowly.
        float speed = (Gun.MaxSpread - Gun.MinSpread) / Mathf.Max(0.1f, Gun.SettleTime);
        if (best > Spread) speed *= 4f;

        Spread = Mathf.MoveTowards(Spread, best, speed * Time.deltaTime);

        // Sway: the view drifts on its own and you have to correct it.
        // Perlin noise gives smooth random values from 0 to 1.
        float unsteady = Mathf.InverseLerp(Gun.MinSpread, Gun.MaxSpread, Spread);
        float amount = Gun.Sway * Mathf.Lerp(0.5f, 1.5f, unsteady);
        if (stamina.IsExhausted) amount *= 2f;

        float yaw = Mathf.PerlinNoise(Time.time * 0.7f, 0.2f) - 0.5f;
        float pitch = Mathf.PerlinNoise(0.8f, Time.time * 0.9f) - 0.5f;
        look.Nudge(yaw * 2f * amount * Time.deltaTime, pitch * 2f * amount * Time.deltaTime);
    }

    // Switch things off cleanly when the player dies.
    private void OnDisable()
    {
        IsReloading = false;
        if (flash != null) flash.enabled = false;
    }

    // Being hit throws the aim off completely.
    public void Disrupt()
    {
        if (HasGun) Spread = Gun.MaxSpread;
    }

    // Called when the player switches weapons.
    public void CancelReload() => IsReloading = false;

    private void Shoot()
    {
        equipment.EquippedSlot.LoadedRounds--;
        cooldown = Gun.TimeBetweenShots;

        // Trace first, then kick the camera, so this shot goes where we aimed.
        TraceShot();

        float side = UnityEngine.Random.Range(-0.5f, 0.5f) * Gun.RecoilDegrees;
        look.AddRecoil(Gun.RecoilDegrees, side);
        Spread = Mathf.Min(Gun.MaxSpread, Spread + Gun.ShotSpread);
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
        // A random direction inside the spread cone.
        Vector2 offset = UnityEngine.Random.insideUnitCircle * Mathf.Tan(Spread * Mathf.Deg2Rad);
        Vector3 aim = (view.forward + view.right * offset.x + view.up * offset.y).normalized;

        Vector3 start = view.position + aim * skip;

        Vector3 aimPoint = start + aim * Gun.Range;

        float seenDistance = Gun.Range;
        Health seenTarget = null;

        if (Physics.Raycast(start, aim, out RaycastHit seen, Gun.Range, mask,
                QueryTriggerInteraction.Ignore))
        {
            aimPoint = seen.point;
            seenDistance = seen.distance;
            seenTarget = seen.collider.GetComponentInParent<Health>();
        }

        // Is the crosshair on a head, and can the character reach it?
        HeadHitbox head = FindHead(new Ray(start, aim), seenDistance, seenTarget);

        if (head != null && HasClearShot(chest, head, mask))
        {
            HitHead(head, chest);
            return;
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

        // Anything with Health is a body (dead ones too); the rest is hard.
        Impacted?.Invoke(hit.point, target != null);

        if (target != null && !target.IsDead)
        {
            target.TakeDamage(Gun.Damage, hit.point, direction * Gun.HitPush);
            TargetHit?.Invoke(target.IsDead);
        }
    }

    // The nearest head on the crosshair that nothing else covers.
    private HeadHitbox FindHead(Ray ray, float seenDistance, Health seenTarget)
    {
        HeadHitbox best = null;
        float bestDistance = float.MaxValue;

        foreach (HeadHitbox head in HeadHitbox.All)
        {
            if (!head.IsHitBy(ray, out float distance)) continue;

            // The head sits inside the body capsule, a little behind its surface,
            // so allow one extra metre for the zombie the ray touched.
            float limit = head.Health == seenTarget ? seenDistance + 1f : seenDistance;

            if (distance <= Mathf.Min(limit, Gun.Range) && distance < bestDistance)
            {
                best = head;
                bestDistance = distance;
            }
        }

        return best;
    }

    private bool HasClearShot(Vector3 from, HeadHitbox head, int mask)
    {
        if (!Physics.Linecast(from, head.Center, out RaycastHit hit, mask,
                QueryTriggerInteraction.Ignore))
        {
            return true;
        }

        // Hitting the zombie's own body capsule does not count as cover.
        return hit.collider.GetComponentInParent<Health>() == head.Health;
    }

    private void HitHead(HeadHitbox head, Vector3 from)
    {
        ZombieType type = head.TryGetComponent(out ZombieAI zombie) ? zombie.Type : null;

        float damage = Gun.Damage * 2f;                 // if there is no type

        if (type != null)
        {
            // Maximum health as damage always kills.
            damage = type.HeadshotKills
                ? head.Health.MaxHealth
                : Gun.Damage * type.HeadDamageMultiplier;
        }

        Vector3 direction = (head.Center - from).normalized;
        head.Health.TakeDamage(damage, head.Center, direction * Gun.HitPush);

        TargetHit?.Invoke(head.Health.IsDead);
        HeadHit?.Invoke();
        Impacted?.Invoke(head.Center, true);
    }

    private void StartReload()
    {
        // Nothing to do with a full magazine or no spare ammo.
        if (RoundsInMagazine >= Gun.MagazineSize || ReserveRounds <= 0 || melee.IsAttacking || IsUsingItem) return;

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