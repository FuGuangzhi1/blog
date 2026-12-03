module MyExtensions 

//扩展方法
 type System.String with
   member public this.Reverse() =
     this.ToCharArray() |> Array.rev
 //普通方法
 let Reverse (s:string) =
    s.Reverse()

 let ToString (s:char[]) =
    new string(s)
 //方法组合
 let ReverseAndToString = Reverse >> ToString

 let myString = new string("小帅")

 let myString1 = myString.Reverse()

 let myString2 = Reverse myString

 let myString3 = Reverse(myString)

 let myString4 = Reverse myString |> ToString |>  ReverseAndToString 