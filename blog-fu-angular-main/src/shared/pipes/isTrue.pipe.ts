import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'isTruePipe'
})
export class IsTruePipe implements PipeTransform {

  transform(value: any, args?: any): any {
    // console.log(value)
    return value === 'id' || value === 'isDeleted' ? false : true;
  }

}
