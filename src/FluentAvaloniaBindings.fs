namespace meow_text.Bindings

open System.Collections
open Avalonia.FuncUI.Builder
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types
open FluentAvalonia.UI.Controls

// FuncUI bindings for FluentAvalonia 3.x.
// Ported from DanOpcode/FluentAvalonia.FuncUI.Bindings (0.0.4), which targets
// FluentAvalonia 2.x where the control was named `NavigationView`. FluentAvalonia
// 3.x renamed it to `FANavigationView`, so the published package can no longer
// be used with the current control set.

[<AutoOpen>]
module FANavigationView =

    let create (attrs: IAttr<FANavigationView> list) : IView<FANavigationView> =
        ViewBuilder.Create<FANavigationView>(attrs)

    type FANavigationView with
        static member menuItemsSource<'t when 't :> FANavigationView>(value: IEnumerable) : IAttr<'t> =
            AttrBuilder<'t>.CreateProperty<IEnumerable>(
                FANavigationView.MenuItemsSourceProperty,
                value,
                ValueNone
            )

        static member selectedItem<'t when 't :> FANavigationView>(item: obj) : IAttr<'t> =
            AttrBuilder<'t>.CreateProperty<obj>(
                FANavigationView.SelectedItemProperty,
                item,
                ValueNone
            )

        static member onSelectedItemChanged<'t when 't :> FANavigationView>
            (func: obj -> unit, ?subPatchOptions) : IAttr<'t> =
            AttrBuilder<'t>.CreateSubscription(
                FANavigationView.SelectedItemProperty,
                func,
                ?subPatchOptions = subPatchOptions
            )
