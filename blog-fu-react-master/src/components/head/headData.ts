// 修改人：fgz 修改时间：2026-12-04 02:06
// 修改内容：菜单名称改为 i18n key，Header 中通过 useI18n 翻译。
import {
  BulbOutlined,
  CopyOutlined,
  FireOutlined,
  HomeOutlined,
  InfoCircleOutlined,
  LinkOutlined,
  MessageOutlined,
  PictureOutlined,
  ReadOutlined,
} from '@ant-design/icons';

export const menuData = [
  {
    key: 'nav.main',
    icon: HomeOutlined,
    url: 'main',
  },
  {
    key: 'nav.blog',
    icon: CopyOutlined,
    url: 'blog',
  },
  {
    key: 'nav.chat',
    icon: MessageOutlined,
    url: 'chat',
  },
  {
    key: 'nav.diary',
    icon: ReadOutlined,
    url: 'diary',
  },
  {
    key: 'nav.gallery',
    icon: PictureOutlined,
    url: 'gallery',
  },
  {
    key: 'nav.about',
    icon: InfoCircleOutlined,
    url: 'about',
  },
  {
    key: 'nav.links',
    icon: LinkOutlined,
    url: 'links',
  },
  {
    key: 'nav.creation',
    icon: BulbOutlined,
    url: 'creation',
  },
  {
    key: 'nav.eggs',
    icon: FireOutlined,
    url: 'eggs',
  },
];
