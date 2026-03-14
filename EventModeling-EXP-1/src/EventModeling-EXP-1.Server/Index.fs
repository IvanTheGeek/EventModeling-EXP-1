module EventModeling_EXP_1.Server.Index

open Bolero
open Bolero.Html
open Bolero.Server.Html
open Microsoft.AspNetCore.Components.Web

type Page() =
    inherit Component()

    override this.Render() =
        doctypeHtml {
            head {
                meta { attr.``charset`` "UTF-8" }
                meta { attr.name "viewport"; attr.content "width=device-width, initial-scale=1.0" }
                title { "Bolero Application" }
                elt "base" { "href" => "/" }
                link { attr.rel "stylesheet"; attr.href "https://cdnjs.cloudflare.com/ajax/libs/bulma/0.7.4/css/bulma.min.css" }
                link { attr.rel "stylesheet"; attr.href "css/index.css" }
                link { attr.rel "stylesheet"; attr.href "EventModeling-EXP-1.Client.styles.css" }
            }
            body {
                nav {
                    attr.``class`` "navbar is-dark"
                    "role" => "navigation"
                    div {
                        attr.``class`` "navbar-brand"
                        a {
                            attr.``class`` "navbar-item has-text-weight-bold is-size-5"
                            attr.href "https://fsbolero.io"
                            img { attr.style "height:40px"; attr.src "https://github.com/fsbolero/website/raw/master/src/Website/img/wasm-fsharp.png" }
                            rawHtml "&nbsp;"
                            text "Bolero"
                        }
                    }
                }
                div { attr.id "main"; comp<EventModeling_EXP_1.Client.Main.MyApp> { attr.renderMode RenderMode.InteractiveWebAssembly } }
                boleroScript
            }
        }
