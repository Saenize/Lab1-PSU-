open System

// Функция проверки ввода
let isValidInput (input: string) : bool =
    match Int32.TryParse(input) with
    | (true, number) when number > 0 -> true
    | _ -> false

// Функция ввода 
let rec getValidInput () =
    printf "Введите натуральное число: "
    let input = Console.ReadLine()
    if isValidInput input then
        Int32.Parse(input)  // Возвращаем число
    else
        printfn "Неверный ввод. Введите заново"
        getValidInput()  // Рекурсивный вызов

// Функция поиска максимальной цифры в числе 
let rec findMax n max =
    if n <= 0 then // Возвращаем ответ
        max
    else // Рекурсивный вызов
        if (n % 10) > max then 
            findMax (n / 10) (n % 10)
        else
            findMax (n / 10) max 

[<EntryPoint>]
let main args = 
    let n = getValidInput()
    printf "Максимальная цифра в данном числе = %i" (findMax n 0)
    0