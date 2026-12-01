import { Routes } from '@angular/router';
import { ConfigPage } from './pages/config/config-page';
import { PresentationPage } from './pages/presentation/presentation-page';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'config' },
  { path: 'config', component: ConfigPage, title: 'Configuração do agente' },
  { path: 'apresentacao', component: PresentationPage, title: 'Apresentação do workshop' },
  { path: '**', redirectTo: 'config' },
];
