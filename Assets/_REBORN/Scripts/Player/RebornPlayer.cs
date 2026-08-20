using UnityEngine;
using UnityEngine.UI;

namespace Reborn
{
    [RequireComponent(typeof(CharacterController))]
    public class RebornPlayer : MonoBehaviour
    {
        public Camera PlayerCamera { get; private set; }

        public int MaxHealth { get; private set; }
        public int Health { get; private set; }
        public bool IsAlive { get; private set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int CurrentStreak { get; set; }

        public float WalkSpeed = 6f;
        public float RunSpeed = 11f;
        public float AimSpeed = 2.8f;
        public float JumpSpeed = 7.5f;
        public float MouseSensitivity = 2f;
        public bool IsSprinting { get; private set; }

        private CharacterController controller;
        public Vector3 Velocity { get { return controller != null ? controller.velocity : Vector3.zero; } }
        private float yaw;
        private float pitch;
        private float verticalVelocity;
        private float recoilPitch;
        private float recoilYaw;
        private float invulnerableTimer;
        private Image healthBarFill;

        public void Setup(Vector3 spawnPos, float health, Camera cam)
        {
            controller = GetComponent<CharacterController>();
            PlayerCamera = cam;
            transform.position = spawnPos;
            MaxHealth = (int)health;
            BuildHealthBar();
            Respawn(spawnPos);
            yaw = transform.eulerAngles.y;
            pitch = 0f;
        }

        public void ApplyMovementSettings(RebornSettings settings)
        {
            if (settings == null) return;
            WalkSpeed = Mathf.Clamp(settings.walkSpeed, 1f, 20f);
            RunSpeed = Mathf.Clamp(settings.runSpeed, WalkSpeed, 30f);
            AimSpeed = Mathf.Clamp(settings.aimSpeed, 0.5f, 15f);
            JumpSpeed = Mathf.Clamp(settings.jumpSpeed, 1f, 20f);
            MouseSensitivity = Mathf.Clamp(settings.mouseSensitivity, 0.1f, 15f);
        }

        private void BuildHealthBar()
        {
            GameObject canvasGo = new GameObject("PlayerHealthBar", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 20;
            canvasGo.transform.localPosition = new Vector3(0f, 2.55f, 0f);
            canvasGo.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

            RectTransform bg = new GameObject("HealthBG", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            bg.SetParent(canvasGo.transform, false);
            bg.anchorMin = new Vector2(0.5f, 0.5f);
            bg.anchorMax = new Vector2(0.5f, 0.5f);
            bg.pivot = new Vector2(0.5f, 0.5f);
            bg.sizeDelta = new Vector2(150f, 18f);
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0.05f, 0.05f, 0.07f, 0.85f);

            RectTransform fill = new GameObject("HealthFill", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            fill.SetParent(bg, false);
            fill.anchorMin = new Vector2(0.02f, 0.15f);
            fill.anchorMax = new Vector2(0.98f, 0.85f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
            healthBarFill = fill.GetComponent<Image>();
            healthBarFill.type = Image.Type.Filled;
            healthBarFill.fillMethod = Image.FillMethod.Horizontal;
            healthBarFill.fillAmount = 1f;
            healthBarFill.color = new Color(0.2f, 0.9f, 0.35f, 1f);
        }

        private void UpdateHealthBar()
        {
            if (healthBarFill == null) return;
            healthBarFill.fillAmount = MaxHealth > 0 ? (float)Health / MaxHealth : 0f;
            healthBarFill.color = Color.Lerp(Color.red, new Color(0.2f, 0.9f, 0.35f, 1f), healthBarFill.fillAmount);
        }

        public void Respawn(Vector3 spawnPos)
        {
            transform.position = spawnPos;
            transform.rotation = Quaternion.identity;
            yaw = 0f;
            pitch = 0f;
            Health = MaxHealth;
            IsAlive = true;
            invulnerableTimer = 1f;
            verticalVelocity = 0f;
            UpdateHealthBar();
            if (PlayerCamera != null)
            {
                PlayerCamera.transform.localRotation = Quaternion.identity;
            }
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.Hud != null)
            {
                RebornGameManager.Instance.Hud.RefreshHealth(Health, MaxHealth);
            }
        }

        public void UpdatePlayer()
        {
            if (controller == null) return;
            if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;

            if (!IsAlive)
            {
                verticalVelocity += Physics.gravity.y * Time.deltaTime;
                controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
                return;
            }

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            bool aiming = Input.GetMouseButton(1);
            IsSprinting = !aiming && v > 0.1f && Input.GetKey(KeyCode.LeftShift) && controller.isGrounded;
            float speed = IsSprinting ? RunSpeed : (aiming ? AimSpeed : WalkSpeed);
            Vector3 move = transform.right * h + transform.forward * v;
            if (move.sqrMagnitude > 1f) move.Normalize();

            if (controller.isGrounded)
            {
                verticalVelocity = -2f;
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    verticalVelocity = JumpSpeed;
                }
            }
            else
            {
                verticalVelocity += Physics.gravity.y * Time.deltaTime;
            }

            controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            float mx = Input.GetAxis("Mouse X") * MouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * MouseSensitivity;
            yaw += mx + recoilYaw;
            pitch -= my - recoilPitch;
            pitch = Mathf.Clamp(pitch, -89f, 89f);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            PlayerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            recoilPitch = Mathf.Lerp(recoilPitch, 0f, Time.deltaTime * 8f);
            recoilYaw = Mathf.Lerp(recoilYaw, 0f, Time.deltaTime * 8f);

            if (transform.position.y < -20f)
            {
                Respawn(RebornGameManager.Instance != null ? RebornGameManager.Instance.CurrentSpawn : transform.position);
            }
        }

        public bool IsMoving()
        {
            return Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
        }

        public bool IsMovingFast()
        {
            return IsSprinting;
        }

        public void ApplyRecoil(float pitchKick, float yawKick)
        {
            recoilPitch += pitchKick;
            recoilYaw += yawKick;
        }

        public bool TakeDamage(int amount)
        {
            if (!IsAlive || invulnerableTimer > 0f || amount <= 0) return false;
            Health -= amount;
            UpdateHealthBar();
            if (RebornGameManager.Instance != null)
            {
                RebornGameManager.Instance.Hud.RefreshHealth(Health, MaxHealth);
            }
            if (Health <= 0)
            {
                Die();
            }
            return true;
        }

        public void Die()
        {
            if (!IsAlive) return;
            IsAlive = false;
            Deaths++;
            CurrentStreak = 0;
            if (RebornGameManager.Instance != null)
            {
                RebornGameManager.Instance.OnPlayerDied();
            }
        }

        public void Heal(int amount)
        {
            Health = Mathf.Min(MaxHealth, Health + amount);
            UpdateHealthBar();
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.Hud != null)
            {
                RebornGameManager.Instance.Hud.RefreshHealth(Health, MaxHealth);
            }
        }
    }
}
