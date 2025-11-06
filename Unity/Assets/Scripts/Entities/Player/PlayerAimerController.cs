using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerObject;

public class PlayerAimerController : MonoBehaviour
{
    PlayerObject playerObject;
    CameraController myCameraController;

    float rotationSpeed = 5.0f;
    public void Init(PlayerObject player)
    {
        playerObject = player;
        myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (playerObject != null)
        {
            RotatePlayerAimer();
        }
        else
            gameObject.SetActive(false);
    }
    void RotatePlayerAimer()
    {
        transform.position = playerObject.transform.position;
        ControllerType controllerType = playerObject.controllerType;

        if (controllerType == ControllerType.KeyboardMouse)
        {
            Ray ray = myCameraController.MyCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            int layerMask = LayerMask.GetMask("Ground");
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerMask))
            {
                Vector3 goalRotateDir = hit.point - transform.position;

                if (goalRotateDir != Vector3.zero)
                {
                    goalRotateDir.y = 0.0f;
                    transform.forward = Vector3.Slerp(transform.forward, goalRotateDir.normalized, Time.deltaTime * rotationSpeed);
                    Vector3 newRotateDir = MathUtils.SlerpTo(rotationSpeed, transform.forward, goalRotateDir, Time.fixedDeltaTime);
                    Debug.Log(newRotateDir);
                    transform.rotation = Quaternion.LookRotation(newRotateDir);
                }
            }
        }
        else if (controllerType == ControllerType.Controller)
        {
            //if (controllerAim != Vector3.zero)
            //{
            //    //Get the controllers right stick value
            //    goalRotateDir = new Vector3(controllerAim.x, 0, controllerAim.y);
            //    goalRotateDir = CalcMoveAccel(goalRotateDir);

            //    LerpRotation(goalRotateDir);
            //}
        }
    }

}
