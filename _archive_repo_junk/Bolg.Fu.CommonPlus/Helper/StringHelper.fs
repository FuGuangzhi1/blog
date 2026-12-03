namespace Bolg.Fu.CommonPlus

module StringHelper =
 let replaceString (originalString: string) (target: string) (replacement: string) =
    originalString.Replace(target, replacement)