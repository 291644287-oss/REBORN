using UnityEngine;

namespace Reborn
{
    public class WeaponSystem : MonoBehaviour
    {
        public RebornPlayer Player { get; private set; }
        public Camera PlayerCamera { get; private set; }
        public RebornUI Hud { get; private set; }

        public WeaponDefinition[] Weapons { get; private set; }
        public int CurrentIndex { get; private set; }
        public int MagAmmo { get; private set; }
        public bool IsReloading { get; private set; }
        public bool IsScoped { get; private set; }
        public float ReloadProgress { get; private set; }
        public int ShotsFired { get; private set; }
        public int ShotsHit { get; private set; }

        private GameObject[] visuals;
        private int[] reserveAmmo;
        private Transform weaponAnchor;
        private Transform muzzle;
        private float cooldown;
        private float reloadTimer;
        private float spreadBloom;
        private float defaultFov;
        private bool wasFiring;
        private AudioSource audioSource;
        private GameObject tracer;
        private float fireKickTimer;
        private GameObject muzzleFlash;
        private float reloadHintTimer;
        private string reloadHint;

        public void Setup(WeaponDefinition[] defs, RebornPlayer player, Camera cam, RebornUI hud)
        {
            Player = player;
            PlayerCamera = cam;
            Hud = hud;
            Weapons = defs != null && defs.Length > 0 ? defs : LoadAssetDefinitions();
            RebornWeaponSave.Apply(Weapons);
            reserveAmmo = new int[Weapons.Length];
            for (int i = 0; i < Weapons.Length; i++)
            {
                reserveAmmo[i] = 999999;
            }
            if (weaponAnchor != null)
            {
                Destroy(weaponAnchor.gameObject);
                weaponAnchor = null;
            }
            defaultFov = cam.fieldOfView;
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;

            weaponAnchor = new GameObject("WeaponAnchor").transform;
            weaponAnchor.SetParent(cam.transform, false);
            weaponAnchor.localPosition = Vector3.zero;
            weaponAnchor.localRotation = Quaternion.identity;

            visuals = new GameObject[Weapons.Length];
            for (int i = 0; i < Weapons.Length; i++)
            {
                visuals[i] = GunModelBuilder.Build(Weapons[i], weaponAnchor);
                if (visuals[i] != null)
                {
                    visuals[i].SetActive(false);
                }
            }

            CurrentIndex = 0;
            SetWeaponActive(0, true);
        }

        public void UpdateWeapon()
        {
            if (Player == null || !Player.IsAlive)
            {
                return;
            }

            bool playing = RebornGameManager.Instance != null && RebornGameManager.Instance.State == RebornGameState.Playing;
            if (!playing)
            {
                return;
            }

            RebornBuilder builder = GetComponent<RebornBuilder>();
            if (builder != null && builder.BuildMode)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchWeapon(2);
            if (Input.GetKeyDown(KeyCode.R)) StartReload();

            bool aimHeld = Input.GetMouseButton(1);
            if (CurrentWeapon() != null && CurrentWeapon().canScope)
            {
                IsScoped = aimHeld && !IsReloading && !Player.IsMovingFast();
            }
            else
            {
                IsScoped = false;
            }

            float baseFov = defaultFov + (Player.IsSprinting ? 8f : 0f);
            float targetFov = IsScoped ? CurrentWeapon().scopeFov : baseFov;
            PlayerCamera.fieldOfView = Mathf.Lerp(PlayerCamera.fieldOfView, targetFov, Time.deltaTime * 12f);

            HandleReload();
            HandleFire();
            if (fireKickTimer > 0f) fireKickTimer -= Time.deltaTime;
            UpdateWeaponPose();
            UpdateSpread();

            if (MagAmmo <= 0 && ReserveAmmo > 0 && !IsReloading)
            {
                StartReload();
            }

            if (Hud != null)
            {
                Hud.SetCrosshair(Weapons != null && Weapons.Length > 0 ? Weapons[0].crosshairColor : Color.green, 0f);
                Hud.SetScopeActive(IsScoped);
                Hud.UpdateAmmo(MagAmmo, CurrentWeapon().magazineSize, IsReloading, ReloadProgress, ReserveAmmo);
                Hud.UpdateWeaponName(CurrentWeapon().weaponName);
            }
            if (reloadHintTimer > 0f)
            {
                reloadHintTimer -= Time.deltaTime;
                if (reloadHintTimer <= 0f) reloadHint = "";
                if (Hud != null) Hud.UpdateReloadHint(reloadHint);
            }
        }

        public WeaponDefinition CurrentWeapon()
        {
            if (Weapons == null || CurrentIndex < 0 || CurrentIndex >= Weapons.Length) return null;
            return Weapons[CurrentIndex];
        }

        public int ReserveAmmo
        {
            get
            {
                if (reserveAmmo == null || CurrentIndex < 0 || CurrentIndex >= reserveAmmo.Length) return 0;
                return reserveAmmo[CurrentIndex];
            }
        }

        public void ForceReloadCancel()
        {
            IsReloading = false;
            reloadTimer = 0f;
        }

        public void ResetStats()
        {
            ShotsFired = 0;
            ShotsHit = 0;
            spreadBloom = 0f;
        }

        private void HandleFire()
        {
            if (cooldown > 0f)
            {
                cooldown -= Time.deltaTime;
            }

            bool fireDown = Input.GetMouseButton(0);
            bool canAuto = CurrentWeapon() != null && CurrentWeapon().autoFire;
            bool trigger = canAuto ? fireDown : (fireDown && !wasFiring);
            wasFiring = fireDown;

            if (!trigger || IsReloading || cooldown > 0f || MagAmmo <= 0 || RebornGameManager.Instance == null)
            {
                if (fireDown && MagAmmo <= 0 && !IsReloading)
                {
                    StartReload();
                }
                return;
            }

            Shoot();
        }

        private void Shoot()
        {
            WeaponDefinition def = CurrentWeapon();
            if (def == null) return;

            cooldown = def.fireInterval;
            ShotsFired++;

            Vector3 dir = PlayerCamera.transform.forward;
            Ray ray = new Ray(PlayerCamera.transform.position, dir);
            RaycastHit hit;
            bool hitSomething = Physics.Raycast(ray, out hit, def.weaponRange, ~0, QueryTriggerInteraction.Ignore);

            if (hitSomething)
            {
                BotPart part = hit.collider.GetComponentInParent<BotPart>();
                if (part != null)
                {
                    int damage = part.Part == RebornHitPart.Head ? def.damageHead : (part.Part == RebornHitPart.Leg ? def.damageLeg : def.damageBody);
                    part.ApplyDamage(damage);
                    ShotsHit++;
                    // 命中白色X特效已按要求移除
                }
            }

            SpawnTracer(hitSomething ? hit.point : ray.origin + ray.direction * def.weaponRange);

            NotifyBotsOfGunfire();

            if (audioSource != null)
            {
                int variant = GunSoundConfig.Current;
                AudioClip clip = GunSoundPack.GetClip(variant);
                if (clip != null)
                {
                    audioSource.pitch = GunSoundPack.GetPitch(variant);
                    float vol = def.modelKey == "Sniper" ? 1f : 0.95f;
                    audioSource.PlayOneShot(clip, vol);
                }
            }
        }

        private void NotifyBotsOfGunfire()
        {
            if (RebornGameManager.Instance == null) return;
            Vector3 pos = PlayerCamera != null ? PlayerCamera.transform.position : transform.position;
            foreach (RebornBotController bot in RebornGameManager.Instance.GetAllBots())
            {
                if (bot != null) bot.NotifyGunfire(pos, 70f);
            }
        }

        private void SpawnMuzzleFlash()
        {
            if (muzzle == null) return;
            if (muzzleFlash != null) Destroy(muzzleFlash);
            muzzleFlash = new GameObject("MuzzleFlash");
            muzzleFlash.transform.SetParent(muzzle, false);
            muzzleFlash.transform.localPosition = Vector3.zero;

            Light light = muzzleFlash.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 4f;
            light.intensity = 6f;
            light.color = new Color(1f, 0.85f, 0.4f);

            GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.transform.SetParent(muzzleFlash.transform, false);
            flash.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
            Renderer flashRenderer = flash.GetComponent<Renderer>();
            if (flashRenderer != null)
            {
                flashRenderer.sharedMaterial = GunModelBuilder.CreateMaterial(new Color(1f, 0.9f, 0.5f));
            }
            Destroy(muzzleFlash, 0.06f);
        }

        private void SpawnTracer(Vector3 end)
        {
            if (muzzle == null)
            {
                Transform muzzleRoot = new GameObject("Muzzle").transform;
                muzzleRoot.SetParent(weaponAnchor, false);
                muzzleRoot.localPosition = new Vector3(0f, 0.08f, 0.15f);
                muzzle = muzzleRoot;
            }

            if (tracer != null) Destroy(tracer);
            tracer = new GameObject("Tracer");
            tracer.transform.SetParent(null, true);
            LineRenderer line = tracer.AddComponent<LineRenderer>();
            line.positionCount = 2;
            Vector3 start = PlayerCamera != null ? PlayerCamera.transform.position + PlayerCamera.transform.forward * 0.25f : muzzle.position;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = 0.015f;
            line.endWidth = 0.005f;
            line.startColor = CurrentWeapon().crosshairColor;
            line.endColor = CurrentWeapon().crosshairColor;
            line.material = new Material(Shader.Find("Sprites/Default"));
            Destroy(tracer, 0.05f);
        }

        private void HandleReload()
        {
            if (!IsReloading) return;
            reloadTimer += Time.deltaTime;
            ReloadProgress = Mathf.Clamp01(reloadTimer / CurrentWeapon().reloadTime);
            if (reloadTimer >= CurrentWeapon().reloadTime)
            {
                IsReloading = false;
                int need = CurrentWeapon().magazineSize - MagAmmo;
                int take = Mathf.Min(need, ReserveAmmo);
                MagAmmo += take;
                reserveAmmo[CurrentIndex] -= take;
                ReloadProgress = 1f;
            }
        }

        private void UpdateWeaponPose()
        {
            if (weaponAnchor == null || CurrentWeapon() == null) return;

            Vector3 targetPos = new Vector3(0.24f, -0.22f, 0.58f);
            Quaternion targetRot = Quaternion.identity;
            float moveAmount = Player.IsMovingFast() ? 0.04f : 0.015f;
            targetPos += new Vector3(Mathf.Sin(Time.time * 9f) * moveAmount, Mathf.Sin(Time.time * 11f) * moveAmount, 0f);

            if (IsScoped)
            {
                targetPos = new Vector3(0f, -0.08f, 0.42f);
                targetRot = Quaternion.Euler(0f, 0f, 0f);
            }
            else if (IsReloading)
            {
                float wave = Mathf.Sin(ReloadProgress * Mathf.PI);
                targetPos = new Vector3(0.08f, -0.34f - wave * 0.22f, 0.52f);
                targetRot = Quaternion.Euler(-16f * wave, 0f, 14f * Mathf.Sin(ReloadProgress * Mathf.PI * 2f));
            }
            else if (Input.GetMouseButton(1))
            {
                targetPos = new Vector3(0.14f, -0.2f, 0.5f);
            }


            if (Player.IsSprinting)
            {
                targetPos = Vector3.Lerp(targetPos, new Vector3(0.26f, -0.36f, 0.7f), 0.65f);
                targetRot = Quaternion.Slerp(targetRot, Quaternion.Euler(8f, 0f, 6f), 0.65f);
            }

            weaponAnchor.localPosition = Vector3.Lerp(weaponAnchor.localPosition, targetPos, Time.deltaTime * 14f);
            weaponAnchor.localRotation = Quaternion.Slerp(weaponAnchor.localRotation, targetRot, Time.deltaTime * 14f);
        }

        private void UpdateSpread()
        {
            CurrentSpreadValue = 0f;
        }

        public float CurrentSpreadValue { get; private set; }

        private float SpreadNormalized()
        {
            float max = 0.14f;
            return Mathf.Clamp01(CurrentSpreadValue / max);
        }

        private void SwitchWeapon(int index)
        {
            if (index < 0 || index >= Weapons.Length || index == CurrentIndex) return;
            ForceReloadCancel();
            SetWeaponActive(CurrentIndex, false);
            CurrentIndex = index;
            SetWeaponActive(CurrentIndex, true);
            MagAmmo = Weapons[index].magazineSize;
            spreadBloom = 0f;
            IsScoped = false;
        }

        private void SetWeaponActive(int index, bool active)
        {
            if (visuals == null || index < 0 || index >= visuals.Length) return;
            if (visuals[index] == null) return;
            visuals[index].SetActive(active);
        }

        private void StartReload()
        {
            WeaponDefinition def = CurrentWeapon();
            if (def == null || IsReloading) return;
            if (MagAmmo >= def.magazineSize)
            {
                ShowReloadHint("\u5f39\u5323\u5df2\u6ee1");
                return;
            }
            if (ReserveAmmo <= 0)
            {
                ShowReloadHint("\u65e0\u5907\u5f39");
                return;
            }
            IsReloading = true;
            reloadTimer = 0f;
            ReloadProgress = 0f;
        }

        private void ShowReloadHint(string message)
        {
            reloadHint = message;
            reloadHintTimer = 1.2f;
            if (Hud != null) Hud.UpdateReloadHint(message);
        }

        private static WeaponDefinition[] LoadAssetDefinitions()
        {
            WeaponDefinition rifle = Resources.Load<WeaponDefinition>("Weapons/Weapon_Rifle");
            WeaponDefinition pistol = Resources.Load<WeaponDefinition>("Weapons/Weapon_Pistol");
            WeaponDefinition sniper = Resources.Load<WeaponDefinition>("Weapons/Weapon_Sniper");
            if (rifle != null && pistol != null && sniper != null)
            {
                return new[] { rifle, pistol, sniper };
            }
            return CreateDefaultWeapons();
        }

        private static WeaponDefinition[] CreateDefaultWeapons()
        {
            WeaponDefinition rifle = ScriptableObject.CreateInstance<WeaponDefinition>();
            rifle.weaponName = "Rifle";
            rifle.modelKey = "Rifle";
            rifle.crosshairColor = Color.green;
            rifle.damageHead = 120; rifle.damageBody = 40; rifle.damageLeg = 28;
            rifle.magazineSize = 30; rifle.fireInterval = 0.11f; rifle.reloadTime = 2.2f;
            rifle.baseSpread = 0.018f; rifle.moveSpread = 0.07f; rifle.recoilPitch = 0.6f; rifle.recoilYaw = 0.3f;
            rifle.canScope = false;

            WeaponDefinition pistol = ScriptableObject.CreateInstance<WeaponDefinition>();
            pistol.weaponName = "Pistol";
            pistol.modelKey = "Pistol";
            pistol.crosshairColor = Color.yellow;
            pistol.damageHead = 180; pistol.damageBody = 28; pistol.damageLeg = 20;
            pistol.magazineSize = 15; pistol.fireInterval = 0.18f; pistol.reloadTime = 1.4f;
            pistol.baseSpread = 0.02f; pistol.moveSpread = 0.08f; pistol.recoilPitch = 0.45f; pistol.recoilYaw = 0.2f;
            pistol.autoFire = false; pistol.canScope = false;

            WeaponDefinition sniper = ScriptableObject.CreateInstance<WeaponDefinition>();
            sniper.weaponName = "Sniper";
            sniper.modelKey = "Sniper";
            sniper.crosshairColor = Color.red;
            sniper.damageHead = 400; sniper.damageBody = 150; sniper.damageLeg = 90;
            sniper.magazineSize = 5; sniper.fireInterval = 1.1f; sniper.reloadTime = 3.2f;
            sniper.baseSpread = 0.006f; sniper.moveSpread = 0.09f; sniper.recoilPitch = 1.6f; sniper.recoilYaw = 0.9f;
            sniper.autoFire = false; sniper.canScope = true; sniper.scopeFov = 35f;

            return new[] { rifle, pistol, sniper };
        }
    }
}
