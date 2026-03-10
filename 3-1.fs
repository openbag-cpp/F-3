open System

let findLastDigit (inputData:float ) =
    inputData
    |> fun x -> Math.Round(x, 10)
    |> string
    |> fun s -> s.[s.Length - 1]
    |> float 
    |> fun x ->  x - 48.
    

let rec readFloat () =
    let temp = Console.ReadLine()
    match System.Double.TryParse(temp) with
    | (true, convVal ) -> convVal
    | _ -> 
        printfn "Ошибка ввода. Повторите операцию"
        readFloat ()

let isValidRange startRange endRange step =
    match (startRange < endRange, step > 0. ) with
    |(true,true) -> true
    |(false,false) -> true
    | _ -> false

let rec makeStep () = 
    printfn "Введите начальное значение(число должно быть вещественным)"
    let resStart = readFloat()

    printfn "Введите конечное значение(число должно быть вещественным)"
    let resEnd = readFloat()

    printfn "Введите шаг значение"
    let resStep= readFloat()

    match isValidRange resStart resEnd resStep with
    | true -> (resStart, resEnd, resStep)
    | _ -> 
        printfn "Ошибка. Диапазон и шаг введены некорректно"
        makeStep()


let printSeq inputSeq = 
    for x in inputSeq do
    printfn "%f" x

[<EntryPoint>]
let main _ = 
    printfn "Ввод диапазона значений"
    let start, endn, step = makeStep()
    let tempSeq = seq{start .. step .. endn}
    printfn "Итоговая последовательность"
    printSeq tempSeq
    
    let resSeq = 
        tempSeq
        |> Seq.map(findLastDigit)
    printfn "-----------------------------"
    printSeq resSeq
    0