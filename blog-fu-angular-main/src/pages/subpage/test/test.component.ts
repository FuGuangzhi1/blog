import { getAuthToken } from 'src/shared/uilts/auth';
import { Component, inject, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { SignalrService } from 'src/shared/services/signalr.service';
import { SignalROptions } from 'src/shared/uilts/entities';
@Component({
  standalone: false,
  selector: 'app-test',
  templateUrl: './test.component.html',
  styleUrls: ['./test.component.scss'],
})
export class TestComponent implements OnInit {
  private signalrService: SignalrService = inject(SignalrService)
  protected testArray: any[] = []
  // constructor(private signalrService: SignalrService) { }
  ngOnInit() {
    console.log(this.signalrService)
    const option: SignalROptions = {
      url: environment.baseURL + "hub",
      httpConnectionOptions: {
        headers: { AccessToken: getAuthToken() }
      }
    }
    this.signalrService.init(option)
    this.signalrService.on("ReceiveMessageJSON", (result) => {
      // this.testArray = [...this.testArray, JSON.parse(result)]
      this.testArray.push(JSON.parse(result))
      console.log(result)
    })
  }

  onSend() {
    this.signalrService.invoke("SendMessage", JSON.stringify({ name: "测试" }))

  }
}
