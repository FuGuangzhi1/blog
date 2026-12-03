import './App.scss';
import { HashRouter } from 'react-router-dom';
import RouteConfig from './route/Route';


export default function App() {
  return <HashRouter>
    <RouteConfig />
  </HashRouter>
}
