open System
open Giraffe
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.DependencyInjection

let status =
    {|
        service = "fsharp-giraffe"
        databaseConfigured = not (String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATABASE_URL")))
    |}

let webApp =
    choose [
        GET >=> choose [
            route "/" >=> json status
            route "/healthz" >=> json status
        ]
    ]

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)
    builder.Services.AddGiraffe() |> ignore

    let app = builder.Build()
    app.UseGiraffe webApp
    app.Run()
    0
