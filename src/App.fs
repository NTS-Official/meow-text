namespace meow_text

open Avalonia
open Avalonia.Controls.ApplicationLifetimes
open FluentAvalonia.Styling

type App() =
    inherit Application()

    override this.Initialize() =
        this.Styles.Add(FluentAvaloniaTheme())

    override this.OnFrameworkInitializationCompleted() =
        match this.ApplicationLifetime with
        | :? IClassicDesktopStyleApplicationLifetime as desktop ->
            desktop.MainWindow <- MainWindow()
        | _ -> ()

        base.OnFrameworkInitializationCompleted()
