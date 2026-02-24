open System

// Функция добавления нового элемента в список
let insert element index list = 
    [
        for i in 0..(List.length list - 1) do // Перебор всех элементов списка
            if index = i then
                yield element
                yield list[i]
            else
                yield list[i]

    ]

// Функция удаления элемента по индексу
let delete index list = 
    [
        for i in 0..(List.length list - 1) do // Перебор всех элементов списка
            if index <> i then
                yield list[i]
    ]

// Функция поиска элемента списка
let rec find element list start =
    if start >= List.length list then
        -1  // Индекс вышел за границы
    elif list[start] = element then
        start  // Нашли элемент
    else
        find element list (start + 1)  // Берём следующий элемент
                
// Функция сцепки двух списков
let merge list1 list2 = 
    [
        for i in 0..(List.length list1 - 1) do // Перебор 1-го списка списка
            yield list1[i]
        for i in 0..(List.length list2 - 1) do // Перебор 2-го списка списка
            yield list2[i]
    ]

// Функция получения элемента списка по номеру
let rec getElement defaultValue index list start =
    match list, start with
    | [], _ -> defaultValue  // Список пуст — элемент не найден
    | head::_, current when current = index -> head  // Нашли элемент
    | _::tail, current -> getElement defaultValue index tail (current + 1)  // Продолжаем поиск

[<EntryPoint>]
let main args =  
    let list1 = [12;15;19]
    let list2 = [13;423;0;5]
    printfn "Первый список"
    printfn "%A" list1
    printfn "Второй список"
    printfn "%A" list2
    let list3 = insert 105 1 list1
    printfn "Список после вставки"
    printfn "%A" list3
    let list4 = delete 1 list1
    printfn "Список после удаления"
    printfn "%A" list4
    let f = find 0 list2 0
    printfn "найденный индекс элемента"
    printfn "%A" f
    let list5 = merge list1 list2
    printfn "Списки после слияния"
    printfn "%A" list5
    let dd = getElement -1 0 list1 0
    printfn "Найденный элемент по номеру"
    printf "%A" dd
    0