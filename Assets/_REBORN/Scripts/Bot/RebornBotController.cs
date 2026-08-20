using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

namespace Reborn
{
    public enum BotState
    {
        Patrol = 0,
        Chase = 1,
        Search = 2,
        Attack = 3,
        Dead = 4
    }

    public class RebornBotController : MonoBehaviour
    {
        public RebornBotMode Mode { get; private set; }
        public bool IsHeavy { get; private set; }
        public bool IsDead { get; private set; }
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public BotState State { get; private set; }

        private NavMeshAgent agent;
        private RebornPlayer target;
        private MapData map;
        private List<Vector3> waypoints = new List<Vector3>();
        private int waypointIndex;
        private Vector3 lastSeenPosition;
        private float searchTimer;
        private float attackTimer;
        private float strafeTimer;
        private int strafeDir = 1;
        private List<Renderer> bodyRenderers = new List<Renderer>();
        private List<Color> bodyColors = new List<Color>();
        private List<BotPart> parts = new List<BotPart>();
        private float flashTimer;
        private bool flashed;
        private float sinkTimer;
        private Transform gunPivot;
        private Vector3 gunRestPos;
        private float attackAnimTimer;
        private GameObject muzzleFlash;
        private Image botHealthFill;
        private Canvas botHealthCanvas;
        private Animator animator;
        private int botVariant;
        private float repositionTimer;
        private int flankDir = 1;
        private float standTimer;
        private int burstShots;
        private int burstLimit;
        private float burstPauseTimer;
        private float coverTimer;
        private Vector3 combatAnchor;
        private bool combatAnchorSet;
        private float fireBias = 1f;
        private float lastHitTime = -10f;
        private float alertTimer;
        private Vector3 alertPoint;
        private float peekTimer;
        private float peekCooldown;
        private float retreatTimer;
        private bool retreating;
        private float visibilityLogTimer;
        private float attackLogTimer;

        public void Setup(MapData mapData, Vector3 spawnPos, RebornBotMode mode, bool heavy, RebornPlayer player)
        {
            Mode = mode;
            IsHeavy = heavy;
            map = mapData;
            target = player;

            transform.position = spawnPos;
            botVariant = Random.Range(0, 3);
            flankDir = Random.value < 0.5f ? -1 : 1;
            MaxHealth = heavy ? 180f : 100f;
            Health = MaxHealth;
            State = BotState.Patrol;
            burstLimit = Random.Range(2, 4);
            burstShots = 0;
            burstPauseTimer = Random.Range(0.25f, 0.6f);
            fireBias = Random.Range(0.9f, 1.15f);
            peekCooldown = Random.Range(2f, 4f);
            waypoints = new List<Vector3>(mapData.PatrolWaypoints);

            BuildBody();
            BuildHealthBar();

            agent = gameObject.AddComponent<NavMeshAgent>();
            agent.radius = heavy ? 0.55f : 0.35f;
            agent.height = heavy ? 2.4f : 1.8f;
            agent.speed = heavy ? 3.2f :
                Mode == RebornBotMode.Strafe ? 4.4f :
                Mode == RebornBotMode.Track ? 5.6f :
                Mode == RebornBotMode.Crouch ? 3.2f : 4.8f;
            agent.angularSpeed = 480f;
            agent.stoppingDistance = 1.2f;
            agent.acceleration = 12f;
            Vector3 resolvedSpawn = spawnPos;
            NavMeshHit navHit;
            if (NavMesh.SamplePosition(spawnPos, out navHit, 30f, NavMesh.AllAreas))
            {
                resolvedSpawn = navHit.position;
            }
            else if (mapData != null && NavMesh.SamplePosition(mapData.PlayerSpawn, out navHit, 40f, NavMesh.AllAreas))
            {
                resolvedSpawn = navHit.position;
            }
            transform.position = resolvedSpawn;
            agent.Warp(resolvedSpawn);
            Debug.Log("REBORN_BOT_SETUP " + name + " spawn=" + spawnPos + " resolved=" + resolvedSpawn + " onNav=" + agent.isOnNavMesh);

            if (waypoints.Count > 0)
            {
                waypointIndex = Random.Range(0, waypoints.Count);
                MoveTo(waypoints[waypointIndex]);
            }
        }

        public void UpdateBot()
        {
            if (IsDead)
            {
                HandleDeath();
                return;
            }

            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                if (flashTimer <= 0f && flashed)
                {
                    flashed = false;
                    for (int i = 0; i < bodyRenderers.Count && i < bodyColors.Count; i++)
                    {
                        if (bodyRenderers[i] != null) bodyRenderers[i].sharedMaterial.color = bodyColors[i];
                    }
                }
            }
            AnimateAttack();
            UpdateStance();

            if (target == null || !target.IsAlive || RebornGameManager.Instance == null || RebornGameManager.Instance.State != RebornGameState.Playing)
            {
                State = BotState.Patrol;
                Patrol();
                return;
            }

            if (alertTimer > 0f) alertTimer -= Time.deltaTime;

            bool visible = CanSeeTarget();
            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (Time.time >= visibilityLogTimer)
            {
                visibilityLogTimer = Time.time + 2.5f;
                Debug.Log("REBORN_BOT_STATE " + name + " state=" + State + " visible=" + visible + " dist=" + dist.ToString("F1"));
            }
            if (alertTimer > 0f && !visible)
            {
                State = BotState.Search;
                lastSeenPosition = alertPoint;
                searchTimer = Mathf.Max(searchTimer, 3f);
                if (agent != null && agent.enabled && agent.isOnNavMesh) MoveTo(lastSeenPosition);
            }

            switch (State)
            {
                case BotState.Patrol:
                    if (visible && dist < 90f) State = BotState.Chase;
                    else Patrol();
                    break;
                case BotState.Chase:
                    if (visible && dist < 60f) State = BotState.Attack;
                    else if (visible) MoveTo(target.transform.position);
                    else { State = BotState.Search; lastSeenPosition = target.transform.position; searchTimer = 6f; }
                    break;
                case BotState.Attack:
                    if (!visible)
                    {
                        State = BotState.Search;
                        lastSeenPosition = target.transform.position;
                        searchTimer = 6f;
                    }
                    else if (dist > 70f)
                    {
                        State = BotState.Chase;
                    }
                    else
                    {
                        Attack();
                    }
                    break;
                case BotState.Search:
                    if (visible && dist < 95f) { State = BotState.Chase; break; }
                    searchTimer -= Time.deltaTime;
                    if (searchTimer <= 0f) { State = BotState.Patrol; break; }
                    if (agent != null && agent.enabled && agent.isOnNavMesh)
                    {
                        agent.SetDestination(lastSeenPosition);
                        if (Vector3.Distance(transform.position, lastSeenPosition) < 2f) { State = BotState.Patrol; }
                    }
                    break;
            }
            UpdateAnimation();
        }

        public void NotifyGunfire(Vector3 from, float radius)
        {
            if (IsDead || target == null || State == BotState.Attack || State == BotState.Dead) return;
            if (Vector3.Distance(transform.position, from) > radius) return;
            alertTimer = 2.5f;
            alertPoint = from;
            if (State == BotState.Patrol || State == BotState.Search)
            {
                State = BotState.Search;
                lastSeenPosition = from;
                searchTimer = 4f;
                MoveTo(from);
            }
        }

        public void TakeDamage(float amount, RebornHitPart part)
        {
            if (IsDead) return;
            lastHitTime = Time.time;
            float multiplier = part == RebornHitPart.Head ? 2.2f : (part == RebornHitPart.Leg ? 0.65f : 1f);
            Health -= amount * multiplier;
            UpdateHealthBar();
            flashTimer = 0.12f;
            flashed = true;
            for (int i = 0; i < bodyRenderers.Count && i < bodyColors.Count; i++)
            {
                if (bodyRenderers[i] != null) bodyRenderers[i].sharedMaterial.color = Color.Lerp(bodyColors[i], Color.red, 0.65f);
            }
            if (Health <= 0f)
            {
                Die();
            }
        }

        private void Die()
        {
            if (IsDead) return;
            IsDead = true;
            State = BotState.Dead;
            if (agent != null) agent.enabled = false;
            foreach (BotPart p in parts)
            {
                Collider c = p.GetComponent<Collider>();
                if (c != null) c.enabled = false;
            }
            if (botHealthCanvas != null) botHealthCanvas.gameObject.SetActive(false);
            if (animator != null) animator.SetInteger("State", 4);
            sinkTimer = 0f;
            if (RebornGameManager.Instance != null)
            {
                RebornGameManager.Instance.OnBotKilled(this);
            }
        }

        private void HandleDeath()
        {
            sinkTimer += Time.deltaTime;
            if (sinkTimer > 2.5f)
            {
                Destroy(gameObject);
            }
        }

        private void Patrol()
        {
            if (waypoints.Count == 0) return;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                if (!agent.hasPath || agent.remainingDistance < 1.5f)
                {
                    waypointIndex = (waypointIndex + 1) % waypoints.Count;
                    MoveTo(waypoints[waypointIndex]);
                }
                return;
            }
            Vector3 wp = waypoints[waypointIndex];
            if (Vector3.Distance(transform.position, wp) < 1.5f)
            {
                waypointIndex = (waypointIndex + 1) % waypoints.Count;
                wp = waypoints[waypointIndex];
            }
            MoveDirect(wp);
        }

        private void Attack()
        {
            Vector3 dirToTarget = target.transform.position - transform.position;
            dirToTarget.y = 0f;
            float dist = dirToTarget.magnitude;
            if (dirToTarget.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToTarget), Time.deltaTime * 9f);
            }

            peekTimer -= Time.deltaTime;
            if (peekTimer <= 0f)
            {
                peekTimer = Random.Range(1.2f, 2.4f);
                if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
            }
            if (peekTimer > 1.8f || peekTimer < 0f)
            {
                peekTimer = Random.Range(0.5f, 1.2f);
            }

            float preferred = IsHeavy ? 15f : Mode == RebornBotMode.Strafe ? 22f : Mode == RebornBotMode.Track ? 18f : Mode == RebornBotMode.Crouch ? 13f : 19f;
            if (!combatAnchorSet || Vector3.Distance(combatAnchor, transform.position) > 16f)
            {
                combatAnchor = transform.position;
                combatAnchorSet = true;
            }

            repositionTimer -= Time.deltaTime;
            coverTimer -= Time.deltaTime;
            bool lowHealth = Health < MaxHealth * 0.35f && !IsHeavy;
            if (lowHealth && coverTimer <= 0f)
            {
                coverTimer = Random.Range(4f, 7f);
                MoveTo(PickCoverSpot());
            }
            if (retreatTimer > 0f) retreatTimer -= Time.deltaTime;
            if (retreating)
            {
                MoveTo(transform.position - dirToTarget.normalized * 6f);
                if (retreatTimer <= 0f) retreating = false;
            }
            else if (lastHitTime > 0f && Time.time - lastHitTime < 1.2f && dist < 12f && Random.value < Time.deltaTime * 1.5f)
            {
                retreating = true;
                retreatTimer = Random.Range(0.8f, 1.5f);
            }
            else if (dist > preferred + 7f)
            {
                MoveTo(target.transform.position);
            }
            else if (dist < preferred - 5f)
            {
                Vector3 back = transform.position - dirToTarget.normalized * 3f;
                MoveTo(back);
            }
            else if (repositionTimer <= 0f)
            {
                repositionTimer = Mode == RebornBotMode.Crouch ? Random.Range(1.6f, 2.8f) : Random.Range(0.5f, 1.1f);
                flankDir = Random.value < 0.5f ? -1 : 1;
                Vector3 side = Vector3.Cross(Vector3.up, dirToTarget.normalized) * flankDir;
                Vector3 goal = transform.position + side * Random.Range(2.5f, 5f);
                if (Mode == RebornBotMode.Track)
                {
                    goal = target.transform.position - Quaternion.Euler(0f, 55f * flankDir, 0f) * dirToTarget.normalized * 16f;
                }
                MoveTo(goal);
            }

            bool peekFiring = peekTimer > 0.4f && peekTimer < 1.2f && Random.value < 0.35f;
            if (peekFiring)
            {
                burstPauseTimer = 0f;
            }

            burstPauseTimer -= Time.deltaTime;
            attackTimer -= Time.deltaTime;
            float interval = IsHeavy ? 0.5f : 0.4f;
            if (Mode == RebornBotMode.Crouch) interval *= 1.35f;
            if (burstPauseTimer <= 0f && burstShots >= burstLimit)
            {
                burstShots = 0;
                burstLimit = IsHeavy ? Random.Range(3, 6) : Random.Range(2, 4);
                burstPauseTimer = Random.Range(0.45f, 0.9f);
                attackTimer = Mathf.Max(attackTimer, 0.15f);
            }
            if (attackTimer <= 0f && burstPauseTimer <= 0f && burstShots < burstLimit)
            {
                attackTimer = interval * Random.Range(0.85f, 1.15f) * (1f / Mathf.Max(0.6f, fireBias));
                burstShots++;
                attackAnimTimer = 0.22f;
                FireAtPlayer();
            }
        }

        private Vector3 PickCoverSpot()
        {
            Vector3 dir = transform.position - target.transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.back;
            dir.Normalize();
            for (int i = 0; i < 6; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 8f;
                Vector3 spot = transform.position + dir * 6f + new Vector3(offset.x, 0f, offset.y);
                if (Physics.Raycast(spot + Vector3.up * 0.4f, Vector3.up, 6f, ~0, QueryTriggerInteraction.Ignore)) continue;
                NavMeshHit navHit;
                if (NavMesh.SamplePosition(spot, out navHit, 12f, NavMesh.AllAreas))
                {
                    return navHit.position;
                }
            }
            return transform.position - dir * 5f;
        }

        private void UpdateStance()
        {
            float targetScale = (Mode == RebornBotMode.Crouch && State == BotState.Attack) ? 0.78f : 1f;
            if (Mathf.Abs(transform.localScale.y - targetScale) > 0.01f)
            {
                float y = Mathf.Lerp(transform.localScale.y, targetScale, Time.deltaTime * 5f);
                transform.localScale = new Vector3(1f, y, 1f);
            }
        }

        private void FireAtPlayer()
        {
            Vector3 origin = transform.position + Vector3.up * (IsHeavy ? 2f : 1.65f);
            Vector3 targetPos = target.transform.position + Vector3.up * 1.2f;
            Vector3 toTarget = targetPos - origin;
            float dist = toTarget.magnitude;

            Vector3 targetVel = target.Velocity;
            Vector3 lead = targetVel * Mathf.Clamp(dist / 40f, 0f, 0.35f);
            targetPos += lead;
            toTarget = targetPos - origin;

            bool moving = agent != null && agent.enabled && agent.velocity.sqrMagnitude > 0.4f;
            float accuracy = Mode == RebornBotMode.Crouch ? 0.84f :
                Mode == RebornBotMode.Strafe ? 0.6f :
                Mode == RebornBotMode.Track ? 0.74f : 0.68f;
            accuracy *= moving ? 0.7f : 1f;
            float hitChance = accuracy * (1f - dist / 140f);
            hitChance = Mathf.Clamp01(hitChance);
            if (Time.time >= attackLogTimer)
            {
                attackLogTimer = Time.time + 2f;
                Debug.Log("REBORN_BOT_ATTACK " + name + " hitChance=" + hitChance.ToString("F2") + " dist=" + dist.ToString("F1"));
            }

            Vector3 aimDir = toTarget.normalized + Random.insideUnitSphere * 0.02f;
            RaycastHit[] hits = Physics.RaycastAll(origin, aimDir, 120f, ~0, QueryTriggerInteraction.Ignore);
            RaycastHit best = new RaycastHit();
            float bestDist = float.MaxValue;
            for (int i = 0; i < hits.Length; i++)
            {
                if (IsSelfCollider(hits[i].collider)) continue;
                if (hits[i].distance < bestDist)
                {
                    bestDist = hits[i].distance;
                    best = hits[i];
                }
            }
            Vector3 tracerEnd = bestDist < float.MaxValue ? best.point : origin + aimDir * 120f;

            if (Random.value <= hitChance && bestDist < float.MaxValue)
            {
                RebornPlayer p = best.collider.GetComponentInParent<RebornPlayer>();
                if (p != null)
                {
                    p.TakeDamage(IsHeavy ? 18 : 10);
                }
            }
            SpawnMuzzleFlash(origin);
            SpawnTracer(origin, tracerEnd);
        }

        private void AnimateAttack()
        {
            if (gunPivot == null) return;
            if (attackAnimTimer > 0f)
            {
                attackAnimTimer -= Time.deltaTime;
                float p = Mathf.Clamp01(attackAnimTimer / 0.22f);
                gunPivot.localPosition = gunRestPos + new Vector3(0f, 0.05f * p, -0.3f * p);
                gunPivot.localRotation = Quaternion.Euler(-22f * p, 0f, 0f);
            }
            else
            {
                gunPivot.localPosition = gunRestPos;
                gunPivot.localRotation = Quaternion.identity;
            }
        }

        private void SpawnMuzzleFlash(Vector3 origin)
        {
            if (muzzleFlash != null) Destroy(muzzleFlash);
            muzzleFlash = new GameObject("BotMuzzleFlash");
            muzzleFlash.transform.position = origin + transform.forward * 0.45f;
            Light light = muzzleFlash.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 5f;
            light.intensity = 7f;
            light.color = new Color(1f, 0.85f, 0.4f);
            GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.transform.SetParent(muzzleFlash.transform, false);
            flash.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
            Renderer flashRenderer = flash.GetComponent<Renderer>();
            if (flashRenderer != null)
            {
                flashRenderer.sharedMaterial = GunModelBuilder.CreateMaterial(new Color(1f, 0.9f, 0.5f));
            }
            Destroy(flash, 0.06f);
            Destroy(muzzleFlash, 0.08f);
        }

        private void SpawnTracer(Vector3 start, Vector3 end)
        {
            GameObject tracer = new GameObject("BotTracer");
            LineRenderer line = tracer.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = 0.05f;
            line.endWidth = 0.016f;
            line.startColor = new Color(1f, 0.85f, 0.3f, 1f);
            line.endColor = new Color(1f, 0.5f, 0.2f, 1f);
            line.material = new Material(Shader.Find("Sprites/Default"));
            Destroy(tracer, 0.12f);
        }

        private void BuildHealthBar()
        {
            GameObject canvasGo = new GameObject("BotHealthBar", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            botHealthCanvas = canvasGo.GetComponent<Canvas>();
            botHealthCanvas.renderMode = RenderMode.WorldSpace;
            botHealthCanvas.sortingOrder = 5;
            canvasGo.transform.localPosition = new Vector3(0f, IsHeavy ? 2.8f : 2.2f, 0f);
            canvasGo.transform.localScale = new Vector3(0.008f, 0.008f, 0.008f);

            RectTransform bg = new GameObject("HealthBG", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            bg.SetParent(canvasGo.transform, false);
            bg.anchorMin = new Vector2(0.5f, 0.5f);
            bg.anchorMax = new Vector2(0.5f, 0.5f);
            bg.pivot = new Vector2(0.5f, 0.5f);
            bg.sizeDelta = new Vector2(120f, 14f);
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0.05f, 0.05f, 0.07f, 0.85f);

            RectTransform fill = new GameObject("HealthFill", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            fill.SetParent(bg, false);
            fill.anchorMin = new Vector2(0.02f, 0.15f);
            fill.anchorMax = new Vector2(0.98f, 0.85f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
            botHealthFill = fill.GetComponent<Image>();
            botHealthFill.type = Image.Type.Filled;
            botHealthFill.fillMethod = Image.FillMethod.Horizontal;
            botHealthFill.fillAmount = 1f;
            botHealthFill.color = new Color(0.9f, 0.2f, 0.2f, 1f);
        }

        private void UpdateHealthBar()
        {
            if (botHealthFill == null) return;
            botHealthFill.fillAmount = MaxHealth > 0 ? Health / MaxHealth : 0f;
            botHealthFill.color = Color.Lerp(Color.red, new Color(0.9f, 0.6f, 0.2f, 1f), botHealthFill.fillAmount);
        }

        private bool CanSeeTarget()
        {
            if (target == null) return false;
            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist > 100f) return false;
            Vector3 origin = transform.position + Vector3.up * (IsHeavy ? 2f : 1.65f);
            Vector3 end = target.transform.position + Vector3.up * 1.2f;
            Vector3 dir = end - origin;
            RaycastHit[] hits = Physics.RaycastAll(origin, dir.normalized, dist, ~0, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            bool closestIsPlayer = false;
            for (int i = 0; i < hits.Length; i++)
            {
                if (IsSelfCollider(hits[i].collider)) continue;
                if (hits[i].distance < closest)
                {
                    closest = hits[i].distance;
                    closestIsPlayer = hits[i].collider.GetComponentInParent<RebornPlayer>() != null;
                }
            }
            if (hits.Length == 0) return true;
            return closestIsPlayer;
        }

        private bool IsSelfCollider(Collider c)
        {
            RebornBotController owner = c.GetComponentInParent<RebornBotController>();
            return owner != null && owner == this;
        }

        private void MoveTo(Vector3 pos)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                if (agent.SetDestination(pos)) return;
                NavMeshHit navHit;
                if (NavMesh.SamplePosition(pos, out navHit, 30f, NavMesh.AllAreas) && agent.SetDestination(navHit.position))
                {
                    return;
                }
            }
            MoveDirect(pos);
        }

        private void MoveDirect(Vector3 pos)
        {
            Vector3 dir = pos - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.2f) return;

            float speed = agent != null ? agent.speed : 4f;
            Vector3 move = dir.normalized * (speed * Time.deltaTime);
            Vector3 origin = transform.position + Vector3.up * 0.5f;
            RaycastHit hit;
            if (Physics.SphereCast(origin, 0.32f, move.normalized, out hit, move.magnitude + 0.15f, ~0, QueryTriggerInteraction.Ignore))
            {
                RebornBotController owner = hit.collider.GetComponentInParent<RebornBotController>();
                if (owner != this) return;
            }
            transform.position += move;
            Vector3 look = dir.normalized;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 8f);
            }
        }

        private void BuildBody()
        {
            GameObject prefab = null;
            if (IsHeavy)
            {
                prefab = Resources.Load<GameObject>("RebornBotRobotY");
            }
            else if (botVariant == 0)
            {
                prefab = Resources.Load<GameObject>("RebornBotRobotX");
            }
            else if (botVariant == 1)
            {
                prefab = Resources.Load<GameObject>("RebornBotRobotY");
            }
            else
            {
                prefab = Resources.Load<GameObject>("RebornBotPolice");
            }
            if (prefab == null) prefab = Resources.Load<GameObject>("RebornBotPolice");
            if (prefab != null)
            {
                BuildHumanoidBody(prefab);
            }
            else
            {
                BuildProceduralBody();
            }
        }

        private void BuildProceduralBody()
        {
            Color main = IsHeavy ? new Color(0.72f, 0.18f, 0.12f) : new Color(0.9f, 0.3f, 0.22f);
            Color dark = new Color(0.15f, 0.16f, 0.2f);

            GameObject torso = Part("Torso", PrimitiveType.Capsule, new Vector3(0.75f, 0.95f, 0.4f), new Vector3(0f, 1.2f, 0f), main, RebornHitPart.Body);
            GameObject head = Part("Head", PrimitiveType.Sphere, new Vector3(0.5f, 0.55f, 0.5f), new Vector3(0f, 1.95f, 0f), new Color(0.95f, 0.8f, 0.65f), RebornHitPart.Head);
            GameObject legL = Part("LegL", PrimitiveType.Capsule, new Vector3(0.22f, 0.65f, 0.22f), new Vector3(-0.2f, 0.6f, 0f), dark, RebornHitPart.Leg);
            GameObject legR = Part("LegR", PrimitiveType.Capsule, new Vector3(0.22f, 0.65f, 0.22f), new Vector3(0.2f, 0.6f, 0f), dark, RebornHitPart.Leg);
            GameObject armL = Part("ArmL", PrimitiveType.Capsule, new Vector3(0.18f, 0.55f, 0.18f), new Vector3(-0.52f, 1.55f, 0f), dark, RebornHitPart.Body);
            GameObject armR = Part("ArmR", PrimitiveType.Capsule, new Vector3(0.18f, 0.55f, 0.18f), new Vector3(0.52f, 1.55f, 0f), dark, RebornHitPart.Body);

            gunPivot = new GameObject("GunPivot").transform;
            gunPivot.SetParent(transform, false);
            gunPivot.localPosition = new Vector3(0.45f, 1.6f, 0.2f);
            gunRestPos = gunPivot.localPosition;
            GameObject gun = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gun.name = "BotGun";
            gun.transform.SetParent(gunPivot, false);
            gun.transform.localScale = new Vector3(0.15f, 0.18f, 0.8f);
            gun.transform.localPosition = new Vector3(0.2f, 0f, 0.35f);
            Renderer gr = gun.GetComponent<Renderer>();
            if (gr != null) gr.sharedMaterial = GunModelBuilder.CreateMaterial(Color.black);
        }

        private void BuildHumanoidBody(GameObject prefab)
        {
            GameObject model = Instantiate(prefab, transform);
            model.name = "PoliceModel";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            Bounds bounds = new Bounds(model.transform.position, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null) continue;
                bounds.Encapsulate(r.bounds);
                Material[] mats = r.materials;
                for (int m = 0; m < mats.Length; m++)
                {
                    mats[m] = new Material(mats[m]);
                }
                r.materials = mats;
                bodyRenderers.Add(r);
                bodyColors.Add(mats.Length > 0 ? mats[0].color : Color.white);
            }

            float targetHeight = IsHeavy ? 2.1f : 1.8f;
            float currentHeight = bounds.size.y;
            if (currentHeight > 0.01f)
            {
                float scale = targetHeight / currentHeight;
                model.transform.localScale = new Vector3(scale, scale, scale);
            }
            float uniformScale = model.transform.localScale.x;
            if (uniformScale <= 0.001f) uniformScale = 1f;

            bounds = new Bounds(model.transform.position, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) bounds.Encapsulate(renderers[i].bounds);
            }
            model.transform.localPosition = new Vector3(0f, -(bounds.min.y - transform.position.y), 0f);

            CapsuleCollider body = model.GetComponent<CapsuleCollider>();
            if (body == null) body = model.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0f, 0.95f / uniformScale, 0f);
            body.height = 1.8f / uniformScale;
            body.radius = 0.35f / uniformScale;
            BotPart bodyPart = body.GetComponent<BotPart>();
            if (bodyPart == null) bodyPart = body.gameObject.AddComponent<BotPart>();
            bodyPart.Part = RebornHitPart.Body;
            bodyPart.Bot = this;
            parts.Add(bodyPart);

            Transform headT = FindDeepChild(model.transform, "HeadHit");
            if (headT == null)
            {
                GameObject head = new GameObject("HeadHit");
                head.transform.SetParent(model.transform, false);
                headT = head.transform;
            }
            headT.localPosition = new Vector3(0f, 1.72f / uniformScale, 0.05f / uniformScale);
            SphereCollider headCol = headT.GetComponent<SphereCollider>();
            if (headCol == null) headCol = headT.gameObject.AddComponent<SphereCollider>();
            headCol.radius = 0.22f / uniformScale;
            BotPart headPart = headT.GetComponent<BotPart>();
            if (headPart == null) headPart = headT.gameObject.AddComponent<BotPart>();
            headPart.Part = RebornHitPart.Head;
            headPart.Bot = this;
            parts.Add(headPart);

            animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();

            Transform hand = FindDeepChild(model.transform, "mixamorig:RightHand");
            if (hand == null) hand = model.transform;
            gunPivot = new GameObject("GunPivot").transform;
            gunPivot.SetParent(hand, false);
            gunPivot.localPosition = new Vector3(0f, 0.02f, 0.05f);
            gunRestPos = gunPivot.localPosition;
            GameObject gun = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gun.name = "BotGun";
            gun.transform.SetParent(gunPivot, false);
            gun.transform.localScale = new Vector3(0.12f, 0.16f, 0.7f);
            gun.transform.localPosition = new Vector3(0f, 0f, 0.25f);
            Renderer gr = gun.GetComponent<Renderer>();
            if (gr != null) gr.sharedMaterial = GunModelBuilder.CreateMaterial(new Color(0.12f, 0.13f, 0.15f));
        }

        private void UpdateAnimation()
        {
            if (animator == null) return;
            int state = 1;
            if (IsDead) state = 4;
            else if (State == BotState.Attack) state = 3;
            else if (State == BotState.Chase || State == BotState.Search) state = 2;
            else state = 1;
            animator.SetInteger("State", state);
        }

        private static Transform FindDeepChild(Transform root, string name)
        {
            if (root == null) return null;
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeepChild(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        private GameObject Part(string name, PrimitiveType type, Vector3 scale, Vector3 pos, Color color, RebornHitPart partType)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localScale = scale;
            go.transform.localPosition = pos;

            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = GunModelBuilder.CreateMaterial(color);
                bodyRenderers.Add(r);
                bodyColors.Add(color);
            }

            BotPart bp = go.AddComponent<BotPart>();
            bp.Part = partType;
            bp.Bot = this;
            parts.Add(bp);
            return go;
        }
    }
}
