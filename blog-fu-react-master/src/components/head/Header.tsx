
import { Link } from 'react-router-dom';
import { menuData } from './headData';
import './header.scss'

export function Header() {
  return (
    <div id="head">
      <div className="head-logo">
        <h1>博客</h1>
      </div>
      <div className='head-menu'>
        <ul>
          {menuData.map((item, index) => (
            <li key={index} className={`menu-item-${index}`}>
              <Link to={item.url}>
                {<item.icon />}{item.name}
              </Link>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
}