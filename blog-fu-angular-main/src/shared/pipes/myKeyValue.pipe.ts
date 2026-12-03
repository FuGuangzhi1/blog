import { Pipe, PipeTransform } from '@angular/core';

/**
 * Convert Object to array of keys.
 */
@Pipe({
  name: 'myKeyValue'
})
export class MyKeyValuePipe implements PipeTransform {
  transform(value: any): KeyValues[] {
    let obj: KeyValues[] = []
    if (!value) {
      return [];
    } else {
      for (const key in value) {
        obj.push({
          key: key,
          value: value[key]
        })
      }

    }
    return obj;
  }
}
interface KeyValues {
  key: string,
  value: string
}