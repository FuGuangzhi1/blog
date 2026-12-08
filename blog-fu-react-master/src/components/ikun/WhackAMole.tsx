import { Button } from "antd";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useI18n, type Translate } from "../../i18n/I18nContext";
import kKImgUrl from "../../static/images/kk.jpg";
import badKKImgUrl from "../../static/images/bad.jpg";
import "./whackAMole.scss";

// 修改人：fgz
// 修改时间：2026-12-05 11:30
// 修改内容：重做坤坤打地鼠。原实现直接操作 DOM、用 innerHTML 计分且计时器未清理；
//           现改为 React 状态驱动，补上倒计时、命中反馈、结算面板和完整清理逻辑，
//           同时重做草地/地洞视觉。

const GAME_SECONDS = 30;
const HOLE_COUNT = 9;

interface Mole {
  id: number;
  bad: boolean;
}

interface HitFeedback {
  index: number;
  delta: number;
  key: number;
}

// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：游戏标题、HUD、按钮、无障碍标签与结算称号全部接入 i18n。
function rankFor(score: number, t: Translate): string {
  if (score >= 15) return t("game.rank1");
  if (score >= 8) return t("game.rank2");
  if (score >= 3) return t("game.rank3");
  if (score > 0) return t("game.rank4");
  return t("game.rank5");
}

export default function WhackAMole() {
  const { t } = useI18n();
  const holes = useMemo(
    () => Array.from({ length: HOLE_COUNT }, (_, index) => index),
    []
  );
  const [running, setRunning] = useState(false);
  const [score, setScore] = useState(0);
  const [timeLeft, setTimeLeft] = useState(GAME_SECONDS);
  const [moles, setMoles] = useState<Record<number, Mole>>({});
  const [feedback, setFeedback] = useState<HitFeedback | null>(null);
  const [result, setResult] = useState<number | null>(null);

  const scoreRef = useRef(0);
  const moleSeq = useRef(0);
  const spawnTimer = useRef<number | null>(null);
  const clockTimer = useRef<number | null>(null);
  const feedbackTimer = useRef<number | null>(null);

  const clearTimers = useCallback((): void => {
    if (spawnTimer.current !== null) {
      window.clearInterval(spawnTimer.current);
      spawnTimer.current = null;
    }
    if (clockTimer.current !== null) {
      window.clearInterval(clockTimer.current);
      clockTimer.current = null;
    }
    if (feedbackTimer.current !== null) {
      window.clearTimeout(feedbackTimer.current);
      feedbackTimer.current = null;
    }
  }, []);

  const spawnMoles = useCallback((): void => {
    const count = 1 + Math.floor(Math.random() * 3);
    const used = new Set<number>();
    const next: Record<number, Mole> = {};
    while (used.size < count) {
      const index = Math.floor(Math.random() * HOLE_COUNT);
      if (used.has(index)) {
        continue;
      }
      used.add(index);
      moleSeq.current += 1;
      next[index] = {
        id: moleSeq.current,
        bad: Math.random() < 0.3,
      };
    }
    setMoles(next);
  }, []);

  const startGame = useCallback((): void => {
    clearTimers();
    scoreRef.current = 0;
    setScore(0);
    setTimeLeft(GAME_SECONDS);
    setMoles({});
    setFeedback(null);
    setResult(null);
    setRunning(true);
  }, [clearTimers]);

  const hit = (index: number): void => {
    if (!running) {
      return;
    }
    const mole = moles[index];
    if (!mole) {
      return;
    }

    const delta = mole.bad ? -1 : 1;
    const nextScore = Math.max(0, scoreRef.current + delta);
    scoreRef.current = nextScore;
    setScore(nextScore);
    setMoles((current) => {
      const copy = { ...current };
      delete copy[index];
      return copy;
    });
    setFeedback({ index, delta, key: Date.now() });
    if (feedbackTimer.current !== null) {
      window.clearTimeout(feedbackTimer.current);
    }
    feedbackTimer.current = window.setTimeout(() => setFeedback(null), 520);
  };

  useEffect(() => {
    if (!running) {
      return;
    }
    spawnMoles();
    clockTimer.current = window.setInterval(() => {
      setTimeLeft((current) => Math.max(0, current - 1));
    }, 1000);
    spawnTimer.current = window.setInterval(spawnMoles, 900);

    return () => {
      if (clockTimer.current !== null) {
        window.clearInterval(clockTimer.current);
        clockTimer.current = null;
      }
      if (spawnTimer.current !== null) {
        window.clearInterval(spawnTimer.current);
        spawnTimer.current = null;
      }
    };
  }, [running, spawnMoles]);

  useEffect(() => {
    if (running && timeLeft <= 0) {
      setRunning(false);
      setMoles({});
      setResult(scoreRef.current);
    }
  }, [running, timeLeft]);

  useEffect(() => clearTimers, [clearTimers]);

  const timePercent = (timeLeft / GAME_SECONDS) * 100;

  return (
    <div id="whackAMole" className="whack-page">
      <div className="whack-layout">
        <aside className="whack-side">
          <header className="whack-hero">
            <span className="whack-kicker">MINI GAME · 30 SECONDS</span>
            <h1>{t("game.title")}</h1>
            <p>{t("game.subtitle")}</p>
          </header>

          <div className="whack-hud">
            <div className="hud-card score-card">
              <span>{t("game.score")}</span>
              <strong>{score}</strong>
            </div>
            <div className="hud-card time-card">
              <span>{t("game.timeLeft")}</span>
              <strong>{timeLeft}s</strong>
            </div>
            <div className="hud-progress">
              <span>{t("game.timeProgress")}</span>
              <div className="hud-track">
                <i style={{ width: `${timePercent}%` }} />
              </div>
            </div>
          </div>

          <div className="whack-actions">
            <Button type="primary" size="large" onClick={startGame} disabled={running}>
              {running ? t("game.running") : result !== null ? t("game.restart") : t("game.start")}
            </Button>
            <span className="whack-tip">{t("game.tip")}</span>
          </div>
        </aside>

        <div className="whack-stage">
          <div className="whack-board" aria-label={t("game.boardLabel")}>
            {holes.map((index) => {
              const mole = moles[index];
              const hitFeedback = feedback?.index === index ? feedback : null;
              return (
                <button
                  type="button"
                  key={index}
                  className={`whack-hole ${mole ? "is-up" : ""} ${mole?.bad ? "is-bad" : ""}`}
                  onClick={() => hit(index)}
                  disabled={!running}
                  aria-label={mole ? (mole.bad ? t("game.badTarget") : t("game.mole")) : t("game.emptyHole")}
                >
                  <span className="hole-rim" />
                  <span className="mole">
                    <img
                      src={mole?.bad ? badKKImgUrl : kKImgUrl}
                      alt={mole?.bad ? t("game.badTarget") : t("game.mole")}
                      draggable={false}
                    />
                  </span>
                  <span className="hole-shadow" />
                  {hitFeedback ? (
                    <span
                      key={hitFeedback.key}
                      className={`hit-float ${hitFeedback.delta > 0 ? "is-plus" : "is-minus"}`}
                    >
                      {hitFeedback.delta > 0 ? "+1" : "-1"}
                    </span>
                  ) : null}
                </button>
              );
            })}
          </div>

          {result !== null ? (
            <div className="whack-result">
              <span>GAME OVER</span>
              <strong>{result}</strong>
              <p>{rankFor(result, t)}</p>
              <Button type="primary" size="large" onClick={startGame}>
                {t("game.playAgain")}
              </Button>
            </div>
          ) : null}
        </div>
      </div>
    </div>
  );
}
