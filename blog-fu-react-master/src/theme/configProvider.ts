import { ConfigProvider } from 'antd';

export const trigger = (type: any) => {
    ConfigProvider.config({
        theme: { primaryColor: type, },
    });
}
