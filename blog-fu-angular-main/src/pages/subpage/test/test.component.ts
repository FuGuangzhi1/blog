import { getAuthToken } from 'src/shared/uilts/auth';
import { Component, inject, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { SignalrService } from 'src/shared/services/signalr.service';
import { SignalROptions } from 'src/shared/uilts/entities';
// 新增人：fgz
// 新增时间：2026-12-05 17:51
// 新增内容：SignalR 测试消息结构，替代 any[] 后模板里的 item.name 仍有明确类型。
interface TestMessage {
  name?: string;
}
@Component({
  standalone: false,
  selector: 'app-test',
  templateUrl: './test.component.html',
  styleUrls: ['./test.component.scss'],
})
export class TestComponent implements OnInit {
  private signalrService: SignalrService = inject(SignalrService)
  // 修改人：fgz 修改时间：2026-12-05 17:51
  // 修改内容：测试数组改为明确的 TestMessage[]，并移除调试用 console.log。
  protected testArray: TestMessage[] = []
  // constructor(private signalrService: SignalrService) { }
  ngOnInit() {
    const option: SignalROptions = {
      url: environment.baseURL + "hub",
      httpConnectionOptions: {
        headers: { AccessToken: getAuthToken() }
      }
    }
    this.signalrService.init(option)
    this.signalrService.on("ReceiveMessageJSON", (result: unknown) => {
      // this.testArray = [...this.testArray, JSON.parse(result)]
      if (typeof result !== 'string') return;
      this.testArray.push(JSON.parse(result) as TestMessage)
    })
  }

  onSend() {
    this.signalrService.invoke("SendMessage", JSON.stringify({ name: "测试" }))

  }
}
