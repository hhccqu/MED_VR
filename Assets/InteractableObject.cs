using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("交互设置")]
    public string objectName = "物体";
    public bool canPickup = true;
    public Transform holdPosition; // 被拾取时的位置
    
    [Header("物理设置")]
    public bool startAsKinematic = true; // 初始是否为静止状态
    
    private Rigidbody rb;
    private Collider col;
    private bool isPickedUp = false;
    private Transform originalParent;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        originalParent = transform.parent;
        originalScale = transform.localScale;
        
        // 确保物体有Rigidbody
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            Debug.Log($"{objectName}: 自动添加了 Rigidbody");
        }
        
        // 检查 Collider
        if (col == null)
        {
            Debug.LogError($"{objectName}: 缺少 Collider！请添加 Box/Sphere/Capsule Collider");
        }
        
        // 设置初始物理状态
        if (startAsKinematic)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            Debug.Log($"{objectName}: 设置为 Kinematic 模式");
        }
    }

    public void PickUp(Transform holdPoint)
    {
        Debug.Log($"{objectName}: PickUp 被调用, canPickup={canPickup}, isPickedUp={isPickedUp}");
        
        if (!canPickup || isPickedUp) return;
        
        isPickedUp = true;
        
        // 设置物理属性
        rb.isKinematic = true;
        rb.useGravity = false;
        
        // 设置父级和位置
        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        
        Debug.Log($"{objectName}: 已拾取到位置 {holdPoint.position}");
    }

    public void Drop()
    {
        if (!isPickedUp) return;
        
        isPickedUp = false;
        
        // 恢复物理属性
        rb.isKinematic = false;
        rb.useGravity = true;
        
        // 恢复父级
        transform.SetParent(originalParent);
        transform.localScale = originalScale;
        
        // 给一个小的向前推力
        rb.AddForce(transform.forward * 2f, ForceMode.Impulse);
    }

    public bool IsPickedUp()
    {
        return isPickedUp;
    }

    // 在场景视图中显示物体名称
    void OnDrawGizmos()
    {
        if (canPickup)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 0.1f);
        }
    }
}