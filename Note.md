# Basic Movement
1. WSAD, Jump, & acceleration: defined in PlayerMovement.cs
2. Enable jump:
   - **创建地面检测点：**
     - 在 Hierarchy 中右键点击你的 "Player" 物体 -> **Create Empty**。这将创建一个空物体。
     - 重命名这个空物体为 "GroundCheck"。
     - 将这个空物体拖拽成为 "Player" 的**子物体**。
     - 调整 "GroundCheck" 的位置，将其放在玩家胶囊体的**底部**（例如 Position 为 (0, -0.9, 0)）。
   - **设置脚本参数：**
     - 选中 "Player" 物体。
     - 在 `PlayerMovement` 脚本组件中，你会看到新出现的公共变量。
     - 将 "Ground Check" 变量：从 Hierarchy 中**拖拽 "GroundCheck" 空物体**到这个插槽里。
     - 确保 "Ground Distance" 大约为 0.2。
     - **设置 "Ground Mask"：** 这是最关键的一步！点击下拉菜单，选择你的地面和障碍物所在的层。如果你的地面和障碍物在 "Default" 层，就选择 "Default"。这样可以确保角色只会从这些物体上跳跃。
3. **Camera Follow**
   - 创建一个CameraFollow.cs，定义相机相对于游戏人物的位置Offset
   - 相机抖动问题可能来源：
     - 游戏人物位置和相机位置更新的频率不同 --> 把相机从LateUpdate换成FixedUpdate
     - 过高的平滑度 --> 相机的移动速度 < 人物的移动速度 --> 降低相机的平滑度 (smoothTime)