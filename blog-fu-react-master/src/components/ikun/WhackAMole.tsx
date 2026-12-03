import { message } from "antd";
import { Button } from "antd/lib/radio";
import { useState } from "react";
import { debounceTime, fromEvent, interval, timer } from "rxjs";
import kKImgUrl from "../../static/images/kk.jpg";
import badKKImgUrl from "../../static/images/bad.jpg";
import { getRandom } from "../../utils";
import "./whackAMole.scss";

export default function WhackAMole() {
  const [gameState, setGameState] = useState<boolean>(false);
  const lis: Array<number> = [0, 1, 2, 3, 4, 5, 6, 7, 8];

  //清除所有样式
  const clearDivCss = (): void => {
    const kk = document.getElementsByClassName(
      "whackAMole-container-content-kk"
    );
    for (let index = 0; index < kk.length; index++) {
      const element = kk[index] as HTMLDivElement;
      element.style.cssText =
        "z-index: -1; transition: all 0.5s; margin-top: -15px; cursor: pointer;";
    }
  };

  // 要显示的个数
  const showKK = (): void => {
    const kk: HTMLCollectionOf<Element> = document.getElementsByClassName(
      "whackAMole-container-content-kk"
    );
    if (!kk || kk.length === 0) return;
    const showNumer = getRandom(0, 8);
    for (let i = 0; i < showNumer; i++) {
      const element = kk[getRandom(0, 8)] as HTMLDivElement;
      const isBad = getRandom(0, 1) === 0;
      element.style.display = "block";
      element.style.cssText =
        "z-index: 1; transition: all 0.5s; margin-top: -45px; cursor: pointer; background-image: url('" +
        (isBad ? badKKImgUrl : kKImgUrl) +
        "'); background-size: 100% 100%;";
      isBad
        ? element.setAttribute("bad", "1")
        : element.setAttribute("bad", "0");
    }
  };

  //游戏开始
  const gameStart = (): void => {
    message.info("亲有半分钟时间哦");
    const score = document.getElementById("score");

    //坤坤点击事件
    const kkClick = fromEvent(
      document.getElementsByClassName("whackAMole-container-content-kk"),
      "click"
    )
      .pipe(debounceTime(0.1 * 1000))
      .subscribe((el: Event) => {
        if (!score) return;
        const htmlElement = el.target as HTMLDialogElement;
        const badScore = htmlElement.getAttribute("bad");
        console.log(badScore);
        if (badScore === "1") {
          message.error("你干嘛，哎呀");
          score.innerHTML = (parseInt(score?.innerHTML ?? "0") - 1).toString();
        } else {
          score.innerHTML = (parseInt(score?.innerHTML ?? "0") + 1).toString();
        }
        htmlElement.style.cssText = "";
      });

    setGameState(true);
    if (score) score.innerHTML = "0";

    const game = interval(2 * 1000).subscribe((x) => {
      if (x === 0) message.success("开始");
      clearDivCss();
      timer(1 * 1000).subscribe(showKK);
    });

    timer(30 * 1000).subscribe(() => {
      const spanDom = document.getElementById("score");
      const endScroe = parseInt(spanDom?.innerHTML ?? "0");
      game.unsubscribe();
      kkClick.unsubscribe();
      message.success("游戏结束");
      if (endScroe > 10) {
        message.success("坤坤真爱粉");
      } else if (endScroe > 5) {
        message.success("坤坤粉丝");
      } else if (endScroe > 0) {
        message.warning("纯路人");
      } else {
        message.error("小黑子，我家哥哥下蛋你别吃");
      }
      setGameState(false);
    });
  };

  return (
    <div id="whackAMole">
      <div style={{ textAlign: "center" }}>
        <h1>坤坤打地鼠</h1>
      </div>
      <div style={{ textAlign: "center" }}>
        <h1>
          分数:<label id="score">0</label>
        </h1>
      </div>
      <div style={{ textAlign: "center" }}>
        <Button disabled={gameState} onClick={gameStart}>
          开始游戏
        </Button>
      </div>
      <div className="whackAMole-container">
        <div className="whackAMole-container-content">
          <ul>
            {lis.map((index) => {
              return (
                <li key={index}>
                  <div
                    className="whackAMole-container-content-kk"
                    key={index}
                  ></div>
                </li>
              );
            })}
          </ul>
        </div>
      </div>
    </div>
  );
}