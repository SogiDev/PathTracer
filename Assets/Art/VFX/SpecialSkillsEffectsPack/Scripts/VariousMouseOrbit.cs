using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using DS;

public class VariousMouseOrbit : MonoBehaviour
{

    Transform Target;
    public Transform[] Targets;
    int i = 0;
    public float distance;

    public float xSpeed = 250.0f;
    public float ySpeed = 120.0f;

    public float yMinLimit = -20.0f;
    public float yMaxLimit = 80.0f;

    private float x = 0.0f;
    private float y = 0.0f;
    public float CameraDist = 10;

    // Input System pointer delta is in pixels; the legacy "Mouse X/Y" axes scaled it by 0.1
    const float LookScale = 0.1f;

    PlayerInputManager inputManager;
    bool hasInputRequest;
    bool orbiting;

    // Use this for initialization
    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        x = angles.x+50;
        y = angles.y;
        distance = 30;
        Target = Targets[0];
        if (this.GetComponent<Rigidbody>() == true)
            GetComponent<Rigidbody>().freezeRotation = true;

        inputManager = PlayerInputManager.Instance;
        if (inputManager == null)
        {
            Debug.LogWarning("VariousMouseOrbit: no PlayerInputManager found. Add the 'Player Input Manager' prefab to the scene to control the camera.", this);
            return;
        }

        // This scene has no PlayerManager, so ask the input manager to keep its controls enabled
        inputManager.RequestInput();
        hasInputRequest = true;
        inputManager.dashInput = false;
        inputManager.attackPressed = false;
    }

    void OnDestroy()
    {
        if (hasInputRequest && inputManager != null)
            inputManager.ReleaseInput();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (inputManager == null)
            return;

        // Dash (Q): cycle the camera target
        if (inputManager.dashInput)
        {
            inputManager.dashInput = false;
            if (i < Targets.Length-1)
                i++;
            else if (i >= Targets.Length-1)
                i = 0;
            Target = Targets[i];
        }

        // Attack (left mouse) held: orbit, unless the press started on the UI
        if (inputManager.attackPressed)
        {
            inputManager.attackPressed = false;
            orbiting = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        }
        if (!inputManager.attackInput)
            orbiting = false;

            if (orbiting)
             {
                if (Target)
                {
                    Vector2 look = inputManager.cameraInput * LookScale;
                    x += look.x * xSpeed * 0.02f;
                    y += look.y * ySpeed * 0.05f;

                    y = ClampAngle(y, yMinLimit, yMaxLimit);

                    Quaternion rotation = Quaternion.Euler(y, x, 0);
                    Vector3 position = rotation * new Vector3(0, 0, -distance) + Target.position;

                    transform.rotation = rotation;
                    transform.position = position;
                    distance = CameraDist;

                    // Move forward/back (W/S): zoom in/out
                    float zoom = inputManager.movementInput.y;
                    if (zoom != 0f)
                    {
                        CameraDist -= zoom * Time.deltaTime * 20f;
                        CameraDist = Mathf.Clamp(CameraDist, 2, 80);
                    }
              }
        }
    }

    float ClampAngle(float ag, float min, float max)
    {
        if (ag < -360)
            ag += 360;
        if (ag > 360)
            ag -= 360;
        return Mathf.Clamp(ag, min, max);
    }
}
