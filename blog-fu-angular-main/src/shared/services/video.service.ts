import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class VideoService {
  urlList: Array<FileData> = [];
  getBaerVideoStream() {
    this.http
      .get<AjaxResponse>('BaerVideo/GetBaerVideoUrl')
      .subscribe(({ data }) => {
        for (const key in data) {
          data[key].guidName = environment.imgUrl + data[key].guidName;
        }
        this.urlList = data;
        console.log(this.urlList);
      });
  }

  constructor(private http: HttpClient) {}
}
interface AjaxResponse {
  data: Array<FileData>;
}
interface FileData {
  fileName: string;
  guidName: string;
}
