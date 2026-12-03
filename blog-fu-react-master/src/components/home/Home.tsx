import './home.scss'
import { ReactNode } from "react";
import { Header } from '../head/Header';
import { Foot } from '../foot/Foot';
import { Outlet } from 'react-router-dom';

export default function Home(): ReactNode {
  return (<div id="home" >
    <Header />
    <Outlet />
    <Foot />
  </div>)
}
