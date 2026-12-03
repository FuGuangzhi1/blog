import { GithubOutlined, QqOutlined, TwitterOutlined } from "@ant-design/icons";
import "./foot.scss";

export function Foot() {
  const currentDate = new Date().toLocaleDateString();

  return (
    <div id="foot">
      <div>
        <span className="date">©2022/6 - {currentDate}</span>
        <QqOutlined />: 31159950559
      </div>
      <div>E-mail:FuGuangzhi1@outlook.com</div>
      <div>
        <GithubOutlined /> <a href="https://github.com/FuGuangzhi1">小付同学</a>
        <TwitterOutlined />
        小付同学 :@Bec0meHero
      </div>
    </div>
  );
}