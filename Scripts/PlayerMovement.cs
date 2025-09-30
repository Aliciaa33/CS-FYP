using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // 移动速度
    public float moveSpeed = 5f;
    // 旋转速度，使转向更平滑
    public float rotationSpeed = 500f;

    // 引用刚体组件，用于物理移动
    private Rigidbody rb;
    // 存储玩家输入
    private Vector3 movement;

    // 在游戏开始时调用
    void Start()
    {
        // 获取附加在同一个GameObject上的Rigidbody组件
        rb = GetComponent<Rigidbody>();
        // 如果忘记添加，则报错提醒
        if (rb == null)
        {
            Debug.LogError("Rigidbody not found on " + gameObject.name);
        }
    }

    // 每一帧调用一次，用于获取输入
    void Update()
    {
        // 获取原始输入（-1到1）
        float moveHorizontal = Input.GetAxisRaw("Horizontal"); // A/D 或 左右箭头
        float moveVertical = Input.GetAxisRaw("Vertical");     // W/S 或 上下箭头

        // 创建一个基于世界方向的移动向量
        // 注意：这里没有将输入与相机方向关联，是简单的世界坐标移动
        movement = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;
    }

    // 固定时间步长调用，用于物理计算
    void FixedUpdate()
    {
        // 调用移动函数
        MoveCharacter(movement);

        // 如果玩家有输入，则旋转角色面向移动方向
        if (movement != Vector3.zero)
        {
            RotateCharacter(movement);
        }
    }

    // 移动角色
    void MoveCharacter(Vector3 direction)
    {
        // 使用刚体的MovePosition进行物理移动，避免穿透
        // 计算目标位置：当前位置 + 方向 * 速度 * 固定时间
        Vector3 targetPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }

    // 旋转角色面向移动方向
    void RotateCharacter(Vector3 direction)
    {
        // 计算目标旋转，使角色面向移动方向
        // Quaternion.LookRotation 创建一个旋转，使其前向轴（Z轴）指向给定的方向
        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);

        // 使用球形插值平滑地旋转到目标方向
        rb.rotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }
}