open System
open System.IO
let printSeq inputSeq = 
    for x in inputSeq do
    printfn "\t%s" x

let makeFileSeq dir = 
    Directory.EnumerateFiles(dir)
    
let rec checkIsEmpty () = 
    printf "Введите каталог(Пустой Enter - выход) "
    let dir = Console.ReadLine()

    if dir = "" then 
        printfn "Выход"
    else
        match Directory.Exists(dir) with 
        | true -> 
            let fileSeq = makeFileSeq dir 
            match fileSeq |> Seq.isEmpty with
            | false -> 
                printfn "Выбранный каталог не пуст"
                printfn "Содержимое каталога : "
                printSeq fileSeq
            | true -> 
                printfn "Выбранный каталог пуст"
        | _ -> 
            printfn "Ошибка. Такого каталога не существует. Повторите операцию"
            checkIsEmpty()

[<EntryPoint>]
let main args = 
    let checkDir = checkIsEmpty()
    0

