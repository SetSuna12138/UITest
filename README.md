# 星湖行囊 · Unity UGUI 背包

像素风背包界面练习，展示从 Photoshop 分层切图到 UGUI 预制体的制作流程。

## 运行演示

1. 使用 Git LFS 克隆仓库，在项目根目录运行 `git lfs pull`。
2. 用 Unity **6000.6.7f1** 打开项目，待依赖导入完毕。
3. 在 Project 窗口打开 [Backpack.unity](Assets/PivotPractice/Backpack.unity)，进入 Play Mode。初始的 SampleScene 不是背包演示场景。

切换分类页签，点选非空道具格，再点击右上角关闭。可在 Game View 切换 1920 × 1080、2560 × 1080、1440 × 1080，观察窗口定位和布局。

## 主要资源

- [背包主面板](Assets/UI/Prefabs/Backpack/BackpackPanel.prefab) 与 [通用组件](Assets/UI/Prefabs/Common) 分开维护。演示场景中配置了示例道具。
- [分类文字状态](Assets/UI/Scripts/UIToggleTextColor.cs) 响应 Toggle 的选中变化。
- 背包窗口使用九宫格底板，道具详情使用 ScrollRect。项目聚焦界面还原与交互演示，不含完整的物品系统。

[设计对照图](Assets/UI/Reference/StarLake_Reference.png) 供比对布局。思源黑体许可见 [SIL Open Font License](SourceHanSans-LICENSE.txt)。
