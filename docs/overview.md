# 技术栈与运行

- .NET 11 / F#
- Avalonia 12.2.1
- FluentAvaloniaUI 3.1.0（Fluent/WinUI 风格主题与控件）
- Avalonia.FuncUI 2.0.0（声明式 MVU，取代此前的 XAML 代码后置）

## 运行

```bash
dotnet run
```

# FuncUI 绑定

NuGet 上的 `FluentAvalonia.FuncUI.Bindings` -1.0.4 只适配 FluentAvalonia 2.x 的 `NavigationView`。FluentAvalonia 3.x 已将其重命名为 `FANavigationView`，因此本项目在仓库内维护一份移植后的绑定模块 `FluentAvaloniaBindings.fs`，提供 `FANavigationView.create`、`menuItemsSource`、`selectedItem`、`onSelectedItemChanged`。
