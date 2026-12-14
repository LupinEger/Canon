using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform basePivot;      // Base (Yaw)
    public Transform pitchPivot;     // PitchPivot (X)
    public Transform muzzle;         // дуло
    public LineRenderer trajectoryLine;
    public GameObject projectilePrefab;
    public Transform cameraRig;      // камера-следопыт

    [Header("Движение")]
    public float moveSpeed = 8f;
    public float yawSpeed = 90f;
    public float pitchSpeed = 60f;
    public float minPitch = -10f;
    public float maxPitch = 35f;

    [Header("Стрельба")]
    public float projectileSpeed = 35f;
    public float minMass = 2f, maxMass = 6f;
    public float minRadius = 0.1f, maxRadius = 0.2f;

    private float currentMass;
    private float currentRadius;
    private float pitchAngle = 0f;
    private bool isThirdPerson = true;

    void Start()
    {
        GenerateNewShotParams();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleAiming();
        HandleShooting();
        UpdateCameraRig();
        DrawTrajectory();
    }

    void HandleMovement()
    {
        float v = Input.GetAxis("Vertical");     // W = +1, S = -1
        float h = Input.GetAxis("Horizontal");   // D = +1, A = -1

        // Движение вперёд/назад по локальной оси Z пушки
        Vector3 move = -transform.forward * v + -transform.right * h;
        move.y = 0;
        transform.position += move.normalized * moveSpeed * Time.deltaTime;

        // Поворот базы: Q — влево, E — вправо
        float yaw = 0f;
        if (Input.GetKey(KeyCode.Q)) yaw = -1f;
        if (Input.GetKey(KeyCode.E)) yaw = 1f;

        if (basePivot != null)
            basePivot.Rotate(Vector3.up, yaw * yawSpeed * Time.deltaTime, Space.World);
    }

    void HandleAiming()
    {
        // Наклон ствола (pitch) — можно мышью или R/F (или стрелками)
        float pitchInput = 0f;
        if (Input.GetKey(KeyCode.R)) pitchInput = 1f;
        if (Input.GetKey(KeyCode.F)) pitchInput = -1f;
        // Опционально: мышь по вертикали
        pitchInput += Input.GetAxis("Mouse Y") * 0.5f;

        pitchAngle = Mathf.Clamp(pitchAngle - pitchInput * pitchSpeed * Time.deltaTime, minPitch, maxPitch);
        if (pitchPivot != null)
            pitchPivot.localRotation = Quaternion.Euler(pitchAngle, 0, 0);
    }

    void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Fire();
    }

    void Fire()
    {
        if (projectilePrefab == null || muzzle == null) return;

        GameObject projObj = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        Projectile proj = projObj.GetComponent<Projectile>();
        Vector3 velocity = muzzle.forward * projectileSpeed;

        if (proj != null)
            proj.Initialize(currentMass, currentRadius, velocity);

        GenerateNewShotParams();
    }

    void GenerateNewShotParams()
    {
        currentMass = Random.Range(minMass, maxMass);
        currentRadius = Random.Range(minRadius, maxRadius);
    }

    void UpdateCameraRig()
    {
        if (cameraRig == null) return;

        // Камера держится за пушкой на расстоянии (третье лицо)
        // Если камера — child у CameraRig и CameraRig — child у Cannon, то она следует автоматически.
        // Но если хотим плавный след:
        // cameraRig.position = Vector3.Lerp(cameraRig.position, transform.position + offset, Time.deltaTime * smooth);
        // cameraRig.rotation = Quaternion.Slerp(cameraRig.rotation, transform.rotation, Time.deltaTime * smooth);
    }

    void DrawTrajectory()
    {
        if (trajectoryLine == null || muzzle == null) return;

        int resolution = 40;
        trajectoryLine.positionCount = resolution;
        Vector3 startPos = muzzle.position;
        Vector3 startVel = muzzle.forward * projectileSpeed;
        float dt = 0.08f;

        for (int i = 0; i < resolution; i++)
        {
            float t = i * dt;
            Vector3 pos = startPos + startVel * t + 0.5f * Physics.gravity * t * t;
            trajectoryLine.SetPosition(i, pos);
        }
    }
}