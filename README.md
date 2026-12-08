# PCL CrystalNya Build

基于 [Plain Craft Launcher（PCL）](https://github.com/Meloong-Git/PCL) 的第三方修改版，面向 Windows 上的 Minecraft Java 版。

## 相比本项目采用的 PCL 基线

- **全局 Mod 预设**。从 Mod 详情页打开可搜索的预设选择器，把项目加入预设。安装到目标版本时，按 Minecraft 版本和 Mod 加载器查找最新兼容的 Release。
- **预设列表与批量操作**。可按名称搜索、按来源筛选，并批量选择或移除条目。可在版本 Mod 管理中把所选 Mod 一次加入预设。
- **账号管理**。在设置中查看、切换、导入和导出已保存的会话，也可编辑其他已保存微软账号的皮肤和披风。
- **列表操作栏**。版本 Mod 管理、Mod 预设和账号管理的操作栏弹出时保持列表视口高度，取消选择时恢复列表底部。
- **切页和交互**。空闲时预排布常用页面，保留 PCL 风格的切页和弹窗动画，修复了多次切页后文字透明、按钮失去响应和右栏空白的问题。
- **默认配色和功能入口**。使用 CrystalNya Build 的默认配色，并清理已停用功能的设置入口和旧帮助内容。

## 网络与本地数据

- 已移除启动器公告、匿名遥测、原版联机入口和旧反馈跳转。微软登录、Minecraft 文件下载、社区资源检索和 Mod 安装仍会在相应功能中联网。
- 发布包支持 Modrinth。使用 CurseForge 的 API 功能时，可在运行环境中设置自己的 `PCL_CURSEFORGE_API_KEY`。
- 启动器设置保存在程序旁的 `PCL/Setup.ini`。账号会话按玩家 UUID 写入 `PCL/Session/` 下的独立 INI 文件。下载和资源缓存可在设置中指定目录。
- 当前构建保留了按功能运行的 Windows 兼容路径。旧皮肤迁移、自定义皮肤和 Java 下载等路径仍可能使用 `AppData`，设备标识和显卡首选项仍可能写入注册表。

## 上游与许可

原版 PCL 由龙腾猫跃开发。原版项目的分发许可与存储库使用指南见上游 [LICENCE](https://github.com/Meloong-Git/PCL/blob/2.13.1.1/LICENCE)。
