namespace meow_text

open Avalonia.Controls
open Avalonia.FuncUI
open Avalonia.FuncUI.DSL
open Avalonia.Media
open FluentAvalonia.UI.Controls
open meow_text.Bindings

module Views =

    let private pages =
        [ "欢迎", "占位1"
          "控件", "占位2"
          "关于", "占位3" ]

    let private items =
        pages |> List.map (fun (title, _) -> FANavigationViewItem(Content = title))

    let view =
        Component(fun ctx ->
            let selected = ctx.useState items.Head

            let currentPage =
                pages
                |> List.tryPick (fun (title, body) ->
                    if obj.ReferenceEquals(selected.Current.Content, title) then
                        Some body
                    else
                        None)
                |> Option.defaultValue ""

            FANavigationView.create
                [ FANavigationView.menuItemsSource items
                  FANavigationView.selectedItem selected.Current
                  FANavigationView.onSelectedItemChanged (fun value ->
                      match value with
                      | :? FANavigationViewItem as item -> selected.Set item
                      | _ -> ())
                  ContentControl.content (
                      StackPanel.create
                          [ StackPanel.margin 32.0
                            StackPanel.spacing 12.0
                            StackPanel.children
                                [ TextBlock.create
                                      [ TextBlock.fontSize 28.0
                                        TextBlock.text (string selected.Current.Content) ]
                                  TextBlock.create
                                      [ TextBlock.textWrapping TextWrapping.Wrap
                                        TextBlock.text currentPage ] ] ]
                  ) ])
