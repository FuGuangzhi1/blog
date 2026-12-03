from typing import Union

from fastapi import FastAPI
import uvicorn

# 当前路径加入系统变量 ------------------------------------
import os
import sys
root_path = os.getcwd()
# print(root_path)
sys.path.append(root_path)
# -----------------------------------------------------

app = FastAPI()

#env\Scripts\activate --����
#uvicorn main:app --reload --port 1003 --���� python main.py 
# 1 pyinstaller -D main.py   打包
# 2.pyinstaller -F main.spec    pyinstaller  main.spec 报错去掉-f
@app.get("/")
async def read_root():
    return {"Hello": "World"}


@app.get("/items/{item_id}")
async def read_item(item_id: int, q: Union[str, None] = None):
    a=0
    b=1
    return {"item_id": item_id, "q": q,"c":a+b}

#发布reload改为False host 0.0.0.0
if __name__ == '__main__':
 uvicorn.run(app='main:app', host="0.0.0.0", port=1003, reload=False)