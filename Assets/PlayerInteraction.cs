using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("交互设置")]
    public float interactionRange = 3f;
    public Transform holdPosition;        // 拾取物体的位置
    public LayerMask interactionLayers = -1;
    public Camera overrideCamera; // 手动指定摄像机
    
    [Header("UI显示")]
    public Text interactionText;          // 显示交互提示的UI文本
    public KeyCode interactKey = KeyCode.E;
    public KeyCode dropKey = KeyCode.Q;
    
    private Camera playerCamera;
    private InteractableObject currentInteractable;
    private InteractableObject heldObject;
    private CanvasGroup interactionCanvasGroup; // 新增：控制UI显隐的CanvasGroup

    void Start()
    {
        // 优先使用手动指定的摄像机
        if (overrideCamera != null)
        {
            playerCamera = overrideCamera;
        }
        else
        {
            // 更智能的摄像机查找
            playerCamera = Camera.main;
            if (playerCamera == null)
                playerCamera = FindObjectOfType<Camera>();
            
            // 如果是添加到父级对象，尝试从子级查找
            if (playerCamera == null)
                playerCamera = GetComponentInChildren<Camera>();
        }
        
        // 调试：检查摄像机是否找到
        if (playerCamera == null)
            Debug.LogError("PlayerInteraction: 未找到摄像机！");
        else
            Debug.Log($"PlayerInteraction: 摄像机已找到 - {playerCamera.name}");
            
        // 如果没有指定holdPosition，创建一个
        if (holdPosition == null)
        {
            GameObject holdPoint = new GameObject("HoldPosition");
            holdPoint.transform.SetParent(playerCamera.transform);
            holdPoint.transform.localPosition = new Vector3(0.5f, -0.3f, 1f);
            holdPosition = holdPoint.transform;
        }
        
        // 创建或验证 UI 文本
        if (interactionText == null)
        {
            CreateInteractionUI();
        }
        else
        {
            // 如果通过 Inspector 指定了 interactionText，确保它在一个 Canvas 下并激活
            EnsureInteractionTextHasCanvas(interactionText);
        }
    }

    // 新增：确保给定 Text 在 Canvas 下，否则创建一个 Canvas 并将其挂上
    void EnsureInteractionTextHasCanvas(Text txt)
    {
        if (txt == null) return;

        // 如果 Text 在场景中但被禁用，先启用以便检测父级
        bool wasActive = txt.gameObject.activeSelf;
        if (!wasActive) txt.gameObject.SetActive(true);

        Canvas parentCanvas = txt.GetComponentInParent<Canvas>();
        if (parentCanvas == null)
        {
            // 创建 Canvas 并把 text 挂上
            GameObject canvas = new GameObject("InteractionCanvas_Auto");
            Canvas canvasComp = canvas.AddComponent<Canvas>();
            canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasComp.sortingOrder = 1000;
            CanvasScaler cs = canvas.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            canvas.AddComponent<GraphicRaycaster>();

            // 父级到 Canvas（置于根）
            canvas.transform.SetParent(null, false);
            txt.transform.SetParent(canvas.transform, false);

            // 添加 CanvasGroup 并默认隐藏
            interactionCanvasGroup = canvas.GetComponent<CanvasGroup>();
            if (interactionCanvasGroup == null) interactionCanvasGroup = canvas.AddComponent<CanvasGroup>();
            interactionCanvasGroup.alpha = 0f;
            interactionCanvasGroup.interactable = false;
            interactionCanvasGroup.blocksRaycasts = false;

            Debug.Log("PlayerInteraction: 为 Inspector 指定的 Text 创建了 Canvas 并重新挂载");
        }
        else
        {
            // 确保 Canvas 激活并获取/创建 CanvasGroup
            parentCanvas.gameObject.SetActive(true);
            interactionCanvasGroup = parentCanvas.GetComponent<CanvasGroup>();
            if (interactionCanvasGroup == null) interactionCanvasGroup = parentCanvas.gameObject.AddComponent<CanvasGroup>();
            interactionCanvasGroup.alpha = 0f;
            interactionCanvasGroup.interactable = false;
            interactionCanvasGroup.blocksRaycasts = false;
        }

        // 给文本加个描边增强可见性（如果没的话）
        Outline ol = txt.GetComponent<Outline>();
        if (ol == null) txt.gameObject.AddComponent<Outline>();

        // 恢复之前的激活状态（UI 隐藏由 CanvasGroup 控制）
        if (!wasActive) txt.gameObject.SetActive(false);
    }

    void Update()
    {
        CheckForInteractable();
        HandleInput();
        UpdateUI();
    }

    void CheckForInteractable()
    {
        // 从相机中心发射射线
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionRange, interactionLayers))
        {
            Debug.Log($"射线击中: {hit.collider.name}");
            
            InteractableObject interactable = hit.collider.GetComponent<InteractableObject>();
            
            if (interactable != null && interactable != heldObject)
            {
                currentInteractable = interactable;
                Debug.Log($"找到可交互物体: {interactable.objectName}");
            }
            else
            {
                currentInteractable = null;
                Debug.Log($"物体 {hit.collider.name} 没有 InteractableObject 组件");
            }
        }
        else
        {
            currentInteractable = null;
        }

        // 绘制射线（仅在Scene视图中可见）
        Debug.DrawRay(ray.origin, ray.direction * interactionRange, Color.red);
    }

    void HandleInput()
    {
        // 拾取/交互
        if (Input.GetKeyDown(interactKey))
        {
            Debug.Log($"按下 {interactKey} 键");
            Debug.Log($"heldObject: {(heldObject == null ? "无" : heldObject.objectName)}");
            Debug.Log($"currentInteractable: {(currentInteractable == null ? "无" : currentInteractable.objectName)}");
            
            if (heldObject == null && currentInteractable != null)
            {
                // 拾取物体
                PickupObject(currentInteractable);
            }
        }
        
        // 丢弃物体
        if (Input.GetKeyDown(dropKey) && heldObject != null)
        {
            DropObject();
        }
    }

    void PickupObject(InteractableObject obj)
    {
        Debug.Log($"正在拾取: {obj.objectName}");
        heldObject = obj;
        obj.PickUp(holdPosition);
        currentInteractable = null;
        Debug.Log("拾取完成");
    }

    void DropObject()
    {
        if (heldObject != null)
        {
            heldObject.Drop();
            heldObject = null;
        }
    }

    void UpdateUI()
    {
        if (interactionText != null)
        {
            // 仅在准星对准可交互物体时显示该物体的名称
            if (currentInteractable != null && heldObject == null)
            {
                interactionText.text = currentInteractable.objectName;

                // 使用 CanvasGroup 控制显隐（更可靠）
                if (interactionCanvasGroup != null)
                {
                    interactionCanvasGroup.alpha = 1f;
                    interactionCanvasGroup.interactable = false;
                    interactionCanvasGroup.blocksRaycasts = false;
                }
                else
                {
                    // 兜底：直接启用 GameObject（若 CanvasGroup 未初始化）
                    if (!interactionText.gameObject.activeSelf) interactionText.gameObject.SetActive(true);
                    interactionText.enabled = true;
                }

                Debug.Log($"PlayerInteraction: 显示名称 UI -> {currentInteractable.objectName}");
            }
            else
            {
                interactionText.text = "";

                if (interactionCanvasGroup != null)
                {
                    interactionCanvasGroup.alpha = 0f;
                    interactionCanvasGroup.interactable = false;
                    interactionCanvasGroup.blocksRaycasts = false;
                }
                else
                {
                    if (interactionText.enabled) interactionText.enabled = false;
                    if (interactionText.gameObject.activeSelf) interactionText.gameObject.SetActive(false);
                }

                Debug.Log("PlayerInteraction: 隐藏名称 UI");
            }
        }
        else
        {
            Debug.LogWarning("PlayerInteraction: interactionText 为空，无法显示 UI");
        }
    }

    void CreateInteractionUI()
    {
        // 创建简单的Canvas和Text
        GameObject canvas = new GameObject("InteractionCanvas");
        Canvas canvasComp = canvas.AddComponent<Canvas>();
        canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasComp.sortingOrder = 1000;
        CanvasScaler cs = canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // 放到场景根，避免被父对象禁用影响
        canvas.transform.SetParent(null, false);

        GameObject textObj = new GameObject("InteractionText");
        textObj.transform.SetParent(canvas.transform, false);

        interactionText = textObj.AddComponent<Text>();
        interactionText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        interactionText.fontSize = 18;               // 更醒目的字号
        interactionText.color = Color.white;
        interactionText.alignment = TextAnchor.MiddleCenter;
        interactionText.raycastTarget = false;       // 不阻挡射线事件

        // 给文本加描边，增强在各种背景下的可见性
        textObj.AddComponent<Outline>().effectColor = Color.black;

        // 将文本放在屏幕中心上方（靠近准星）
        RectTransform rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.52f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.52f);
        rectTransform.sizeDelta = new Vector2(400, 30);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero;

        // 添加 CanvasGroup 用于显隐控制
        interactionCanvasGroup = canvas.GetComponent<CanvasGroup>();
        if (interactionCanvasGroup == null) interactionCanvasGroup = canvas.AddComponent<CanvasGroup>();
        interactionCanvasGroup.alpha = 0f;
        interactionCanvasGroup.interactable = false;
        interactionCanvasGroup.blocksRaycasts = false;

        // 初始隐藏（由 CanvasGroup 控制）
        interactionText.enabled = true;
    }

    // 在Scene视图中显示交互范围
    void OnDrawGizmosSelected()
    {
        if (playerCamera != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 forward = playerCamera.transform.forward;
            Gizmos.DrawRay(playerCamera.transform.position, forward * interactionRange);
            Gizmos.DrawWireSphere(playerCamera.transform.position + forward * interactionRange, 0.1f);
        }
    }
}