# VR-Experience-LG
ARVR final project in the form of an Escape Room inside a morgue created with Unity.

# Collaborators
The colaborative team for this project is conformed by:
- Lale ASALIOGLU: lale.asalioglu@edu.devinci.fr
- Laura GUTIERREZ DE PABLO: laura.gutierrez_de_pablo@edu.devinci.fr
- Adam KLEINEISEL: adam.kleineisel@edu.devinci.fr
- Mario GONZÁLEZ GALINDO: mario.gonzalez@edu.devinci.fr
- Sergio TALEGÓN DE LA FUENTE: sergio.talegon_de_la_fuente@edu.devinci.fr

# Unity 项目 - GitHub 协作指南

快速准备（本机一次性操作）：
1. 在 Unity Editor：Edit → Project Settings → Editor
   - Version Control：Visible Meta Files
   - Asset Serialization：Force Text

2. 安装 Git 和 Git LFS（https://git-scm.com/ & https://git-lfs.github.com/）
   然后在终端运行：
   ```
   git lfs install
   ```

初始化与推送（在项目根）：
```
git init
git lfs install
# 可选：注册要走 LFS 的扩展（如果你没有 .gitattributes）
git lfs track "*.psd" "*.png" "*.fbx" "*.wav" "*.mp4"
git add .gitattributes
git add .gitignore
git add -A
git commit -m "Initial commit: Unity project"
# 在 GitHub 上创建仓库后
git remote add origin git@github.com:YOUR_USER/YOUR_REPO.git
git branch -M main
git push -u origin main
```

团队协作建议：
- 团队成员使用相同 Unity 版本（用 ProjectVersion.txt 锁定）。
- 每人使用独立 feature 分支，完成后发 Pull Request 到 main。
- 保护 main 分支，强制 PR 和代码审查。
- 对 scene/prefab 合并启用 UnityYAMLMerge（见下）。

UnityYAMLMerge（合并工具）：
- Unity 附带 UnityYAMLMerge.exe（位于 Unity 安装目录的 Editor/Data/Tools）。
- 在各开发者机器上配置 git 合并驱动，例如（请根据你的 Unity 安装路径调整）：
  ```
  git config --global merge.unityyamlmerge.name "UnityYAMLMerge"
  git config --global merge.unityyamlmerge.driver "'C:/Program Files/Unity/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %A %O %B %L %P"
  ```
- 该设置不会自动推送到仓库，团队成员需本地配置。

更多：请保持 .meta 文件与 ProjectSettings 提交，避免忽略 Packages/manifest.json。
