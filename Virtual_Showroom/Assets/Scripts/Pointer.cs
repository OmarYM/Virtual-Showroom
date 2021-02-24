using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
using UnityEngine.EventSystems;
using Valve.VR.InteractionSystem;

[RequireComponent(typeof(SteamVR_Behaviour_Pose))]
public class Pointer : BaseInputModule
{
    public Camera m_Camera;
    public SteamVR_Input_Sources m_TargetSource;
    public SteamVR_Action_Boolean m_ClickAction;
    //public GameObject leftHand;
    //public GameObject rightHand;

    public PointerEventData Data { get; private set; } = null;

    public LayerMask raycastMask;
    public float rayDistance = Mathf.Infinity;
    private RaycastHit m_RaycastHit;

    private float length;

    private Transform canvas;

    private SteamVR_Behaviour_Pose m_SteamVR_Behaviour_Pose;
    //private Coroutine hintCoroutine = null;

    //private Player player = null;

    public RectTransform cursor;
    protected override void Awake()
    {
        Debug.Log("Started");
        m_SteamVR_Behaviour_Pose = transform.GetComponent(typeof(SteamVR_Behaviour_Pose)) as SteamVR_Behaviour_Pose;
        Data = new PointerEventData(eventSystem)
        {
            position = new Vector2(m_Camera.pixelWidth / 2, m_Camera.pixelHeight / 2)
        };

        canvas = GameObject.Find("Canvas").transform;
        transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;

        //player = Player.instance;
    }

    public override void Process()
    {

        
        cursor.gameObject.SetActive(false);

        // Switch pointer to the device that pressed the trigger
        if (m_ClickAction.activeDevice != m_TargetSource)
        {
            m_TargetSource = m_ClickAction.activeDevice;
            m_SteamVR_Behaviour_Pose.inputSource = m_ClickAction.activeDevice;
            //Debug.Log("A different controller was clicked!" + m_ClickAction.activeDevice);
        }

        // Handle UI raycast       
        eventSystem.RaycastAll(Data, m_RaycastResultCache);
        Data.pointerCurrentRaycast = FindFirstRaycast(m_RaycastResultCache);

        

        HandlePointerExitAndEnter(Data, Data.pointerCurrentRaycast.gameObject);
        ExecuteEvents.Execute(Data.pointerDrag, Data, ExecuteEvents.dragHandler);

        if (m_ClickAction.GetStateUp(m_TargetSource))
        {
            transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
            Release();
        }


        

        // Check if raycast hit 
        if (m_RaycastResultCache.Count != 0)
        {
            //Debug.Log("hit");
            // Find canvas and position cursor on it
            cursor.gameObject.SetActive(true);
            cursor.position = Data.pointerCurrentRaycast.worldPosition + new Vector3((float)0.01, 0, 0);

            //cursor.rotation = canvas.rotation;

            cursor.SetParent(canvas);
            //Debug.Log(Data.pointerCurrentRaycast.gameObject.transform.root.gameObject.name);
            //Debug.Log(Data.pointerCurrentRaycast.worldPosition);

            // FIND BETTER WAY FOR THIS
            length = Data.pointerCurrentRaycast.distance == 0 ? 5 : Data.pointerCurrentRaycast.distance;
            transform.localScale = new Vector3(1, 1, length/2);

            if (m_ClickAction.GetStateDown(m_TargetSource))
            {
                transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
                Press();
            }
                
        }

        // Handle if 3D collider raycast
        else
        {
            bool isHit = Physics.Raycast(transform.position,
                transform.forward,
                out m_RaycastHit,
                rayDistance,
                raycastMask,
                QueryTriggerInteraction.UseGlobal);

            if (isHit)
            {

                if (m_ClickAction.GetStateDown(m_TargetSource))
                {
                    transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
                    //Debug.Log("Test1: " + m_RaycastHit.transform.gameObject.name);
                    (m_RaycastHit.transform.gameObject.GetComponent(typeof(BaseInteract)) as BaseInteract).InteractPress();
                }

                if (m_ClickAction.GetState(m_TargetSource))
                {
                    //Debug.Log("Test2: " + m_RaycastHit.transform.gameObject.name);
                    (m_RaycastHit.transform.gameObject.GetComponent(typeof(BaseInteract)) as BaseInteract).Interact();
                }

                if (m_ClickAction.GetStateUp(m_TargetSource))
                {
                    transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
                    //Debug.Log("Test3: " + m_RaycastHit.transform.gameObject.name);
                    (m_RaycastHit.transform.gameObject.GetComponent(typeof(BaseInteract)) as BaseInteract).InteractRelease();
                }

                // FIND BETTER WAY FOR THIS 
                length = m_RaycastHit.distance == 0 ? 5 : m_RaycastHit.distance;
                transform.localScale = new Vector3(1, 1, length/2);
            }
        }

    }

   /* public void ShowTeleportHint()
    {
        CancelTeleportHint();

        hintCoroutine = StartCoroutine(TeleportHintCoroutine());
    }


    //-------------------------------------------------
    public void CancelTeleportHint()
    {
        if (hintCoroutine != null)
        {
            ControllerButtonHints.HideTextHint(player.leftHand, m_ClickAction);
            ControllerButtonHints.HideTextHint(player.rightHand, m_ClickAction);

            StopCoroutine(hintCoroutine);
            hintCoroutine = null;
        }

        CancelInvoke("ShowTeleportHint");
    }


    //-------------------------------------------------
    private IEnumerator TeleportHintCoroutine()
    {
        float prevBreakTime = Time.time;
        float prevHapticPulseTime = Time.time;

        while (true)
        {
            bool pulsed = false;

            //Show the hint on each eligible hand
            foreach (Hand hand in player.hands)
            {
                bool showHint = true;
                bool isShowingHint = !string.IsNullOrEmpty(ControllerButtonHints.GetActiveHintText(hand, m_ClickAction));
                if (showHint)
                {
                    if (!isShowingHint)
                    {
                        ControllerButtonHints.ShowTextHint(hand, m_ClickAction, "Change Tile");
                        prevBreakTime = Time.time;
                        prevHapticPulseTime = Time.time;
                    }

                    if (Time.time > prevHapticPulseTime + 0.05f)
                    {
                        //Haptic pulse for a few seconds
                        pulsed = true;

                        hand.TriggerHapticPulse(500);
                    }
                }
                else if (!showHint && isShowingHint)
                {
                    ControllerButtonHints.HideTextHint(hand, m_ClickAction);
                }
            }

            if (Time.time > prevBreakTime + 3.0f)
            {
                //Take a break for a few seconds
                yield return new WaitForSeconds(3.0f);

                prevBreakTime = Time.time;
            }

            if (pulsed)
            {
                prevHapticPulseTime = Time.time;
            }

            yield return null;
        }
    }
   */


    public void Press()
    {
        
        Data.pointerPressRaycast = Data.pointerCurrentRaycast;

        Data.pointerPress = ExecuteEvents.GetEventHandler<IPointerClickHandler>(Data.pointerPressRaycast.gameObject);
        Data.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(Data.pointerPressRaycast.gameObject);

        ExecuteEvents.Execute(Data.pointerPress, Data, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(Data.pointerDrag, Data, ExecuteEvents.beginDragHandler);
    }

    public void Release()
    {

        GameObject pointerRelease = ExecuteEvents.GetEventHandler<IPointerClickHandler>(Data.pointerCurrentRaycast.gameObject);

        if (Data.pointerPress == pointerRelease)
            ExecuteEvents.Execute(Data.pointerPress, Data, ExecuteEvents.pointerClickHandler);

        ExecuteEvents.Execute(Data.pointerPress, Data, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(Data.pointerDrag, Data, ExecuteEvents.endDragHandler);

        Data.pointerPress = null;
        Data.pointerDrag = null;

        Data.pointerCurrentRaycast.Clear();
    }

}
   
