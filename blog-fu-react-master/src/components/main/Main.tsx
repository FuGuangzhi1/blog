import { UserOutlined } from "@ant-design/icons";
import { Avatar, Card, Descriptions, Pagination, Tag } from "antd";
import { useState } from "react";
import "./main.scss";
import kKImgUrl from "../../static/images/kk.jpg";

const CardContent = ({ title, date, author, content, readMoreLabel }: { title: any, date: any, author: any, content: any, readMoreLabel: any }) => {
  return (
    <div className="card">
      <div className="card-image">
        <img src={kKImgUrl} alt="Card Image" />
      </div>
      <div className="card-content">
        <h3 className="card-title">{title}</h3>
        <div className="card-meta">
          <span className="card-date">{date}</span>
          <span className="card-author">{author}</span>
          <span className="card-views">999 views</span>
          <span className="card-comments">88 comments</span>
        </div>
        <div className="card-text">
          <p>{content}</p>
        </div>
        <div className="card-actions">
          <a href="#" className="card-read-more">{readMoreLabel}</a>
        </div>
      </div>
    </div>

  );
};

// 修改人：fgz
// 修改时间：2026-12-03 20:50
// 修改内容：这是公开博客的作者信息卡，原来挂着假的“登录/登出”（只往 localStorage 写字符串），
//           既不符合真实鉴权又会误导使用者；去掉假登录，始终展示作者信息。
const UserInfo = () => {
  return (
    <Card
      style={{ marginTop: "1rem" }}
    >
      <Avatar
        style={{ marginLeft: ".5rem" }}
        shape="square"
        size={64}
        icon={<UserOutlined />}
      />
      <div className="main-right-info-userInfo">
        <Descriptions bordered>
          <Descriptions.Item label="姓名">Fu GuangZhi</Descriptions.Item>
        </Descriptions>
        <Descriptions bordered>
          <Descriptions.Item label="性别">男</Descriptions.Item>
          <Descriptions.Item label="年龄">18</Descriptions.Item>
        </Descriptions>
        <Descriptions bordered>
          <Descriptions.Item label="邮箱">
            FuGuangzhi1@outlook.com
          </Descriptions.Item>
        </Descriptions>
        <Descriptions bordered>
          <Descriptions.Item label="账号">181818481818</Descriptions.Item>
        </Descriptions>
        <Descriptions bordered>
          <Descriptions.Item label="Github">小付同学</Descriptions.Item>
        </Descriptions>
        <Descriptions bordered>
          <Descriptions.Item label="兴趣">
            唱、跳、rap、篮球,music
          </Descriptions.Item>
        </Descriptions>
      </div>
    </Card>
  );
};

const TagsSection = () => {
  return (
    <Card className="main-right-info">
      <div style={{ padding: "1rem", height: "13rem", textAlign: "left" }}>
        <Tag color="success">success</Tag>
        <Tag color="processing">processing</Tag>
        <Tag color="error">error</Tag>
        <Tag color="warning">warning</Tag>
        <Tag color="default">default</Tag>
        <Tag color="default">default</Tag>
      </div>
      <div style={{ textAlign: "right" }}></div>
    </Card>
  );
};

export default function Main() {
  const [cardContent] = useState([
    {
      title: "Asp.Net Core路由源码解读",
      date: "2017年5月11日",
      author: "帅哥",
      content: "ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，",
      readMoreLabel: "阅读详细",
    },
    {
      title: "Asp.Net Core路由源码解读",
      date: "2017年5月11日",
      author: "帅哥",
      content: "ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，",
      readMoreLabel: "阅读详细",
    },
    {
      title: "Asp.Net Core路由源码解读",
      date: "2017年5月11日",
      author: "帅哥",
      content: "ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，",
      readMoreLabel: "阅读详细",
    },
    {
      title: "Asp.Net Core路由源码解读",
      date: "2017年5月11日",
      author: "帅哥",
      content: "ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，",
      readMoreLabel: "阅读详细",
    },
    {
      title: "Asp.Net Core路由源码解读",
      date: "2017年5月11日",
      author: "帅哥",
      content: "ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，ASP.NET Core Routing 主要分为两个项目， 分别是，",
      readMoreLabel: "阅读详细",
    },
  ]);

  return (
    <div id="main">
      <div className="main-left">
        {cardContent.map((card, index) => (
          <CardContent
            key={index}
            title={card.title}
            date={card.date}
            author={card.author}
            content={card.content}
            readMoreLabel={card.readMoreLabel}
          />
        ))}
        <div
          className="pag"
        >
          <Pagination defaultCurrent={1} total={50} />
        </div>
      </div>
      <div className="main-right">
        <UserInfo />
        <TagsSection />
      </div>
    </div>
  );
}