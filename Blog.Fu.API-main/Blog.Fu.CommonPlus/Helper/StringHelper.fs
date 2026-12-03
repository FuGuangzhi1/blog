namespace Blog.Fu.CommonPlus

module public StringHelper =
  let ReplaceString (originalString: string) (target: string) (replacement: string) =
       originalString.Replace(target, replacement)

  let ReplaceString2 (originalString: string) (target: string) (replacement: string) =
       originalString.Replace(target, replacement)

  let ReplaceString3 (originalString: string) (target: string) (replacement: string) =
    originalString.Replace(target, replacement)

  let divide x y : int option =
    if y = 0 then None
    else Some (x / y)
