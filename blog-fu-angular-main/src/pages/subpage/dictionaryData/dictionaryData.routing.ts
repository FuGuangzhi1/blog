import { Routes, RouterModule } from '@angular/router';
import { DictionaryDataComponent } from './dictionaryData.component';
const routes: Routes = [
    { path: '', component: DictionaryDataComponent },
];

export const DictionaryDataRoutes = RouterModule.forChild(routes);
