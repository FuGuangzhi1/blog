import { NgModule } from '@angular/core';
import { TestComponent } from './test.component';
import { TestRoutes } from './test.routing';
@NgModule({
  imports: [TestRoutes],
  declarations: [TestComponent]
})
export class TestModule { }
