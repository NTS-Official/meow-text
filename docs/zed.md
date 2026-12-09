# Zed 配置

## 任务

`.zed/tasks.json` 提供 `dotnet build` / `dotnet build (Release)` / `dotnet run` / `dotnet clean` / `dotnet restore`。用 `task: spawn` 选择执行，`task: rerun` 重新运行上一个。

## 调试

`.zed/debug.json` 使用 `netcoredbg` 调试适配器。Zed 不内置 .NET 调试器，需要先在扩展面板安装提供该适配器的扩展（例如 NetCoreDbg / C# 扩展）。首次使用时适配器会自动下载 `netcoredbg` 二进制；若需手动指定，在 Zed settings 中配置：

```json
{
  "dap": {
    "netcoredbg": {
      "binary": "" // 这里放你的 netcoredbg 可执行文件的路径
    }
  }
}
```

配置中 `program` 指向 `bin/Debug/net11.0/meow-text.dll`，启动前会自动执行 `build`。另附一个按进程 ID 附加的配置（`$ZED_PICK_PID`）。
