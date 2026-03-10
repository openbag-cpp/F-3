open System

let rec seqNumCount () = 
    printfn "Введите кол-во элементов последовательности"
    let numCount = Console.ReadLine()
    match System.Int32.TryParse(numCount) with 
    | (true, n)  when n > 0 -> n 
    | _ -> 
        printfn "Ошибка ввода. Повторите операцию"
        seqNumCount()

let isChar (inputString:string) = 
    match inputString.Length with
    | 1 -> true
    | _ -> false

let makeCharSeq seqLen = 
    seq{
        for i in 1 .. seqLen do 
            printf "%i)Введите символ " i
            let charInput = Console.ReadLine()
            match isChar charInput with
            | true -> yield char(charInput)
            | false -> 
                printfn "Ошибка ввода"
    }

[<EntryPoint>]
let main args = 
    let num = seqNumCount()
    
    let temp = makeCharSeq num
    
    let tempString =
        temp 
        |> Seq.fold(fun acc x -> acc + x.ToString()) ""
    printfn "Итоговая строка %s" tempString
    0