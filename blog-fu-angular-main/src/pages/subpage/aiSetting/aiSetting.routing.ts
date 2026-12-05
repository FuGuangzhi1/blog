import { Routes, RouterModule } from '@angular/router';
import { AiSettingComponent } from './aiSetting.component';

const routes: Routes = [{ path: '', component: AiSettingComponent }];

export const AiSettingRoutes = RouterModule.forChild(routes);
