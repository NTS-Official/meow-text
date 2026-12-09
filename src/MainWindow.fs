namespace meow_text

open Avalonia.Controls
open Avalonia.FuncUI.Hosts

type MainWindow() =
    inherit HostWindow()

    do
        base.Title <- "meow-text"
        base.Width <- 900.0
        base.Height <- 600.0
        base.Content <- Views.view
